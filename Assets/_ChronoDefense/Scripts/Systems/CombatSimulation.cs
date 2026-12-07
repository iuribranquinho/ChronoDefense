// GDD §4.2 — simulação de combate em tick fixo de 30 Hz. Dono de todo o estado mutável da partida.
// Load() é o único ponto que aloca; Step() e os comandos do jogador são zero-GC.
using System;
using ChronoDefense.Core;
using ChronoDefense.Data;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace ChronoDefense.Systems
{
    public enum SimPhase : byte { Loading, Building, WaveActive, Intermission, Won, Lost }

    public sealed class CombatSimulation : IDisposable
    {
        public const float TickRate = 30f;
        public const float Dt = 1f / TickRate;
        public const int HardCreepCap = 150;           // GDD §3.4
        public const int ProjectileCapacity = 1024;    // GDD §3.4
        public const int MaxUnits = 32;                // torres + heróis
        public const int MaxZones = 4;
        public const float LeakRadius = 1.0f;
        public const float LaneOffsetMax = 0.6f;       // GDD §4.3
        public const float FirstWaveDelay = 30f;       // PROV: tempo de preparação antes da onda 1
        public const float IntermissionTime = 12f;     // PROV: contagem entre ondas
        public const float TorchTelegraph = 1.5f;      // GDD §9.2
        public const float CrowdBonusCap = 1.5f;       // GDD §6.2 (Krog: máx. +150%)

        // Posicionamento livre (26/11, no estilo do BTD6): sem pedestais; a unidade vai em qualquer chão fora do
        // caminho. Internamente cada unidade ocupa um "ponto" (o antigo pedestal), criado onde o jogador tocou.
        public const int MaxSpots = MaxUnits;
        /// <summary>Raio da base de uma unidade no chão (m): afasta do caminho e das outras unidades.</summary>
        public const float FootprintRadius = 1.3f;
        /// <summary>Folga em volta do covil e do Núcleo onde não se constrói (m).</summary>
        public const float LandmarkClearance = 4f;

        // Soldados do Guardião (26/11, rebalanceado às 23h45). Cada soldado segura UM inimigo (não voador, nunca o
        // chefe); quem segura apanha (12 + 0,35 × massa) dano/s × a mesma escala de vida do inimigo naquela fase/onda
        // (lobo 15,5 · tigre 22,5 · rinoceronte 40 · Mamute 82 na base). Soldado (150 de vida) aguenta ~10 s um lobo,
        // ~7 s um tigre e ~4 s um rinoceronte; morto, volta em 10 s; parado, recupera 3 de vida/s.
        public const int SoldiersPerGuard = 3;
        public const float SoldierRespawn = 10f;
        public const float SoldierSpeed = 3.5f;          // m/s
        // Alcance dos soldados = alcance do Guardião: saem do posto atrás de qualquer inimigo no raio do quartel.
        public const float SoldierLeash = 1f;            // folga além do alcance antes de largar o inimigo
        public const float SoldierReach = 1.4f;          // distância de golpe
        public const float SoldierSpacing = 1.4f;        // entre postos, ao longo do caminho
        public const float SoldierRegen = 3f;            // vida/s parado
        public const float CreepMeleeBase = 12f, CreepMeleePerMass = 0.35f;

        // ---- estado de simulação (Burst)
        public StructPool<CreepState> Creeps;
        public StructPool<ProjectileState> Projectiles;
        public NativeArray<TowerState> Units;
        public NativeArray<SkillZone> Zones;
        public FlowField Flow;
        public SpatialHashGrid Grid;
        NativeArray<int> _hashScratch, _queryScratch;
        NativeArray<float4> _impacts;      // impactos do tick para o visual (FireAndResolveJob)
        NativeArray<int> _impactCount;

        public readonly GameEventBuffer Events = new GameEventBuffer(512);

        // ---- partida
        public LevelDataSO Level { get; private set; }
        public int GlobalLevel { get; private set; }
        public int Era { get; private set; }
        public float EraPower { get; private set; }
        public int MaxTier { get; private set; }
        public SimPhase Phase { get; private set; }
        public float PhaseTimer { get; private set; }
        public int Gold, Lives, StartLives, LivesLost;
        public int WaveNumber { get; private set; }     // 1-based; 0 = antes da primeira
        public int WaveCount { get; private set; }
        public int TickCount { get; private set; }
        public int Stars { get; private set; }
        public float Alpha = BalanceFormulas.AlphaNormal;
        public bool InfiniteLives;                      // testes de estresse
        /// <summary>Dificuldade e modo (estilo BTD6). Definir ANTES do Load; o padrão é Médio · Padrão (= GDD puro).</summary>
        public MatchRules Rules = MatchRules.Default;
        /// <summary>Saber Ancestral da conta (melhorias permanentes, estilo BTD6). Definir ANTES do Load.</summary>
        public KnowledgeBonuses Knowledge = KnowledgeBonuses.None;
        /// <summary>Modo Livre: depois da vitória, as ondas continuam em ciclo e cada vez mais fortes.</summary>
        public bool FreePlay { get; private set; }
        /// <summary>Quantas vezes o jogador continuou depois de perder nesta partida.</summary>
        public int Continues { get; private set; }
        bool _bossLeaked;
        float _powerCooldown;
        float[] _bossPhaseTimer;                       // ações periódicas do chefe (Regen, StunTowers)
        public const float BossStunRadius = 7f;        // carga do Rinoceronte-Lanudo: campeões neste raio

        /// <summary>Tempo de jogo da partida em segundos (não muda com a aceleração): recorde por fase.</summary>
        public float ElapsedSeconds => TickCount * Dt;

        // Camadas (BTD6): filho, quantidade e vidas totais por tipo de inimigo (pré-calculados no Load)
        int[] _childType, _childCount, _leakTotal;
        int[] _pickScratch = new int[MaxPickedTargets];   // alvos escolhidos por SkillEffect.MaxTargets (sem alocar no combate)
        const int MaxPickedTargets = 32;

        /// <summary>Nível (1..20) e XP de cada herói do loadout nesta partida (estilo BTD6).</summary>
        public int[] HeroLevel { get; private set; }
        /// <summary>Tambores da Tribo (Krog nível 15+ em campo, numa fase da era dele): campeões atacam 30% mais rápido.</summary>
        public bool EraHaste { get; private set; }
        // Auras de nível 15 dos heróis (HeroMilestones): multiplicadores para os campeões, só da era da fase
        float _auraHaste = 1f, _auraDamage = 1f, _auraRange = 1f;
        public int[] HeroXp { get; private set; }

        // Foto do começo da onda atual, para a partida salva (preenchida sem alocar em StartNextWave)
        TowerState[] _snapUnits;
        UpgradeState[] _snapUpgrades;
        int[] _snapSpent, _snapHeroXp;
        int _snapGold, _snapLives, _snapLivesLost, _snapWave, _snapContinues;
        bool _snapValid, _snapFreePlay;
        int _snapTicks;
        public bool AutoStartWaves = true;

        // ---- catálogos (somente leitura)
        public EnemyDataSO[] EnemyTypes { get; private set; }
        public TowerDataSO[] TowerDefs { get; private set; }
        public HeroDataSO[] Loadout { get; private set; }

        // ---- pontos de construção (ex-pedestais) e unidades
        /// <summary>Posições dos pontos; só os primeiros <see cref="SpotCount"/> existem.</summary>
        public Vector3[] Pedestals { get; private set; }
        public int[] PedestalUnit { get; private set; }    // índice em Units ou -1
        public int SpotCount { get; private set; }
        public SoldierState[] Soldiers { get; private set; }
        Vector3[] _path;
        float _pathHalfWidth;
        Rect _playArea;
        public UpgradeState[] Upgrades { get; private set; }
        public int[] Spent { get; private set; }
        public float[] HeroCooldown { get; private set; }
        public int[] HeroUnit { get; private set; }        // índice em Units ou -1

        // ---- ondas
        struct SpawnEvent { public float Time; public int Type; }
        SpawnEvent[] _spawns;
        int[] _waveFirst, _waveEnd;
        int[] _waveUnits;        // inimigos da onda (com filhotes e convocações): divide o XP de abate
        float[] _heroXpCarry;    // XP fracionado de abates ainda não entregue
        int _cursor;
        float _waveTime;

        // ---- chefe
        BossDataSO _boss;
        int _bossType = -1, _bossSlot = -1, _bossSerial;
        bool[] _bossPhaseFired;
        float _torchTimer, _torchTelegraph;
        int _torchPedestal = -1;
        public bool BossActive => _bossSlot >= 0;
        public float BossHpFraction { get; private set; }

        Unity.Mathematics.Random _rng;
        int _serial;
        float2 _lairPos, _corePos;
        public float2 LairPos => _lairPos;
        public float2 CorePos => _corePos;

        // =====================================================================================
        // Carregamento (aloca)
        // =====================================================================================
        public void Load(LevelDataSO level, TowerDataSO[] towerDefs, HeroDataSO[] loadout, int creepCapacityOverride = 0, uint seed = 12345)
        {
            Dispose();
            Level = level;
            GlobalLevel = level.GlobalIndex;
            Era = BalanceFormulas.EraOf(GlobalLevel);
            EraHaste = false;
            _auraHaste = _auraDamage = _auraRange = 1f;
            EraPower = BalanceFormulas.EraPower(Era);
            MaxTier = BalanceFormulas.MaxTierForLevel(GlobalLevel);
            TowerDefs = towerDefs;
            Loadout = loadout ?? Array.Empty<HeroDataSO>();
            _rng = new Unity.Mathematics.Random(seed == 0 ? 1u : seed);

            LevelLayoutSO layout = level.Layout;
            _lairPos = new float2(layout.LairPosition.x, layout.LairPosition.z);
            _corePos = new float2(layout.CorePosition.x, layout.CorePosition.z);

            // Flow field (bake no carregamento)
            Flow = new FlowField();
            Flow.Bake(layout.PathPolyline, layout.PathWidth, FlowField.DefaultOrigin);

            // Catálogo de inimigos: ids de pool atribuídos aqui (GDD §3.4)
            BuildEnemyCatalog(level);
            BuildWaveTimeline(level, out int peak);

            int creepCap = creepCapacityOverride > 0 ? creepCapacityOverride
                         : math.clamp(PoolManifest.SizeFor(peak), 16, HardCreepCap);
            Creeps = new StructPool<CreepState>(creepCap);
            Projectiles = new StructPool<ProjectileState>(ProjectileCapacity);
            Units = new NativeArray<TowerState>(MaxUnits, Allocator.Persistent);
            Zones = new NativeArray<SkillZone>(MaxZones, Allocator.Persistent);
            Grid = new SpatialHashGrid(creepCap, FlowField.DefaultOrigin);
            _hashScratch = new NativeArray<int>(SpatialHashGrid.CellCount, Allocator.Persistent);
            _queryScratch = new NativeArray<int>(256, Allocator.Persistent);
            _impacts = new NativeArray<float4>(32, Allocator.Persistent);
            _impactCount = new NativeArray<int>(1, Allocator.Persistent);

            // Pontos: capacidade fixa (zero-GC ao construir). Os pontos sugeridos do layout entram como pontos
            // vazios (invisíveis), reaproveitados quando o jogador constrói em outro lugar.
            Pedestals = new Vector3[MaxSpots];
            PedestalUnit = new int[MaxSpots];
            for (int i = 0; i < PedestalUnit.Length; i++) PedestalUnit[i] = -1;
            SpotCount = 0;
            if (layout.Pedestals != null)
                for (int i = 0; i < layout.Pedestals.Length && SpotCount < MaxSpots; i++) Pedestals[SpotCount++] = layout.Pedestals[i];
            _path = layout.PathPolyline;
            _pathHalfWidth = layout.PathWidth * 0.5f;
            Bounds cb = layout.CameraBounds;
            _playArea = Rect.MinMaxRect(cb.min.x + FootprintRadius, cb.min.z + FootprintRadius,
                                        cb.max.x - FootprintRadius, cb.max.z - FootprintRadius);
            Upgrades = new UpgradeState[MaxUnits];
            Soldiers = new SoldierState[MaxUnits * SoldiersPerGuard];
            Spent = new int[MaxUnits];
            HeroCooldown = new float[Loadout.Length];
            HeroLevel = new int[Loadout.Length];
            HeroXp = new int[Loadout.Length];
            _heroXpCarry = new float[Loadout.Length];
            for (int i = 0; i < HeroLevel.Length; i++)
            {
                HeroXp[i] = HeroLeveling.CumulativeXp(1 + math.max(0, Knowledge.HeroStartLevels));   // Lenda Viva
                HeroLevel[i] = HeroLeveling.LevelForXp(HeroXp[i]);
            }
            _snapUnits = new TowerState[MaxUnits];
            _snapUpgrades = new UpgradeState[MaxUnits];
            _snapSpent = new int[MaxUnits];
            _snapHeroXp = new int[Loadout.Length];
            _snapValid = false;
            HeroUnit = new int[Loadout.Length];
            for (int i = 0; i < HeroUnit.Length; i++) HeroUnit[i] = -1;

            _boss = level.Boss;
            _bossSlot = -1;
            _bossPhaseFired = new bool[_boss != null && _boss.Phases != null ? _boss.Phases.Length : 0];
            _bossPhaseTimer = new float[_bossPhaseFired.Length];
            for (int i = 0; i < _bossPhaseTimer.Length; i++) _bossPhaseTimer[i] = _boss.Phases[i].Interval;
            _torchPedestal = -1;

            Alpha = Rules.Alpha;
            Gold = (Rules.StartGoldFixed > 0 ? Rules.StartGoldFixed : Rules.StartGold(level.StartGold)) + Knowledge.StartGold;
            StartLives = Lives = Rules.StartLivesFixed > 0 ? Rules.StartLivesFixed
                               : Rules.Lives(level.Lives) + (Rules.OneLife ? 0 : Knowledge.ExtraLives);
            LivesLost = 0;
            FreePlay = false;
            Continues = 0;
            _bossLeaked = false;
            _powerCooldown = 0f;
            WaveNumber = 0;
            TickCount = 0;
            Stars = 0;
            Phase = SimPhase.Building;
            PhaseTimer = FirstWaveDelay;
            Events.Clear();
        }

        void BuildEnemyCatalog(LevelDataSO level)
        {
            // Mesma ordem do LevelRenderer (EnemyCatalog), com os filhos das camadas
            EnemyTypes = EnemyCatalog.Collect(level);
            for (int i = 0; i < EnemyTypes.Length; i++) EnemyTypes[i].PoolId = i;
            _bossType = level.Boss != null ? level.Boss.PoolId : -1;
            _childType = new int[EnemyTypes.Length];
            _childCount = new int[EnemyTypes.Length];
            _leakTotal = new int[EnemyTypes.Length];
            for (int i = 0; i < EnemyTypes.Length; i++)
            {
                EnemyDataSO e = EnemyTypes[i];
                bool layered = e.Child != null && e.ChildCount > 0 && i != _bossType && !EnemyCatalog.HasLayerCycle(e);
                _childType[i] = layered ? e.Child.PoolId : -1;
                _childCount[i] = layered ? e.ChildCount : 0;
                if (e.Child != null && e.ChildCount > 0 && !layered && i != _bossType)
                    Debug.LogWarning($"[Sim] Camadas de {e.name} formam um ciclo; os filhos foram desligados.");
                _leakTotal[i] = EnemyCatalog.LeakWeightTotal(e);
            }
        }

        void BuildWaveTimeline(LevelDataSO level, out int peak)
        {
            var spawns = new System.Collections.Generic.List<SpawnEvent>();
            WaveCount = level.Waves != null ? level.Waves.Length : 0;
            _waveFirst = new int[WaveCount];
            _waveEnd = new int[WaveCount];
            _waveUnits = new int[WaveCount];
            peak = 1;
            int summons = 0;
            if (level.Boss != null && level.Boss.Phases != null)
                foreach (var p in level.Boss.Phases) summons += p.SummonCount;

            for (int w = 0; w < WaveCount; w++)
            {
                _waveFirst[w] = spawns.Count;
                int start = spawns.Count, units = 0;
                WaveDataSO wave = level.Waves[w];
                if (wave != null && wave.Groups != null)
                {
                    foreach (var g in wave.Groups)
                    {
                        if (g.Enemy == null) continue;
                        for (int k = 0; k < g.Count; k++)
                            spawns.Add(new SpawnEvent { Time = g.StartDelay + k * g.Interval, Type = g.Enemy.PoolId });
                        units += g.Count * EnemyCatalog.UnitsPerSpawn(g.Enemy);
                        if (g.Enemy is BossDataSO) units += summons;
                    }
                }
                spawns.Sort(start, spawns.Count - start, SpawnComparer.Instance);
                _waveEnd[w] = spawns.Count;
                _waveUnits[w] = units;
                peak = Math.Max(peak, units);   // limite superior da concorrência (GDD §3.4)
            }
            _spawns = spawns.ToArray();
        }

        sealed class SpawnComparer : System.Collections.Generic.IComparer<SpawnEvent>
        {
            public static readonly SpawnComparer Instance = new SpawnComparer();
            public int Compare(SpawnEvent a, SpawnEvent b) => a.Time.CompareTo(b.Time);
        }

        // =====================================================================================
        // Tick (zero-GC)
        // =====================================================================================
        public void Step()
        {
            if (Phase == SimPhase.Won || Phase == SimPhase.Lost || Phase == SimPhase.Loading) return;
            TickCount++;
            RefreshEraAuras();

            // 1. Fase e spawn
            if (Phase == SimPhase.Building || Phase == SimPhase.Intermission)
            {
                if (AutoStartWaves)
                {
                    PhaseTimer -= Dt;
                    if (PhaseTimer <= 0f) StartNextWave(false);
                }
            }
            if (Phase == SimPhase.WaveActive) SpawnDue();

            for (int h = 0; h < HeroCooldown.Length; h++)
                if (HeroCooldown[h] > 0f) HeroCooldown[h] = math.max(0f, HeroCooldown[h] - Dt);
            if (_powerCooldown > 0f) _powerCooldown -= Dt;

            UpdateBoss();

            // 2–8. Jobs
            JobHandle handle = new StatusMoveJob
            {
                Creeps = Creeps.Items, Active = Creeps.Active, Flow = Flow.View,
                CorePos = _corePos, Dt = Dt, LeakRadius = LeakRadius,
            }.Schedule(Creeps.Capacity, 32);
            handle = Grid.ScheduleBuild(Creeps.Items, Creeps.Active, _hashScratch, handle);
            handle = new TargetingJob
            {
                Towers = Units, Creeps = Creeps.Items,
                CellStart = Grid.CellStart, CellCount = Grid.CellCount_, Entities = Grid.Entities, Origin = Grid.Origin,
            }.Schedule(MaxUnits, 4, handle);
            _impactCount[0] = 0;
            handle = new FireAndResolveJob
            {
                Impacts = _impacts, ImpactCount = _impactCount,
                Towers = Units, Creeps = Creeps.Items, Zones = Zones, Projectiles = Projectiles,
                CellStart = Grid.CellStart, CellCount = Grid.CellCount_, Entities = Grid.Entities,
                Scratch = _queryScratch, Origin = Grid.Origin, Dt = Dt, Seed = (uint)(TickCount * 2654435761u) | 1u,
            }.Schedule(handle);
            handle.Complete();
            for (int k = 0, n = _impactCount[0]; k < n; k++)
            {
                float4 im = _impacts[k];
                Events.Push(GameEventType.ProjectileImpact, (int)im.w, 0, im.xy, im.z);
            }

            // 8b. Soldados do Guardião: seguram, batem e apanham (antes do Commit contar as mortes)
            UpdateSoldiers();

            // 9. Commit
            Commit();

            if (Phase == SimPhase.WaveActive && _cursor >= _waveEnd[WaveIndex(WaveNumber)] && Creeps.ActiveCount == 0)
                OnWaveCleared();
        }

        void SpawnDue()
        {
            _waveTime += Dt;
            int end = _waveEnd[WaveIndex(WaveNumber)];
            while (_cursor < end && _spawns[_cursor].Time <= _waveTime)
            {
                // Pool esgotado: o spawn espera um slot (atrasa no máximo alguns ticks, GDD §3.4)
                if (Spawn(_spawns[_cursor].Type, _lairPos) < 0) break;
                _cursor++;
            }
        }

        /// <summary>Aluga um slot de creep. Retorna o índice ou -1 se o pool estiver cheio.</summary>
        public int Spawn(int type, float2 at) => Spawn(type, at, 0u);

        /// <summary>Spawn com traços extras (camuflado/regenera herdados do pai, como no BTD6).</summary>
        public int Spawn(int type, float2 at, uint extraTraits)
        {
            int idx = Creeps.Rent();
            if (idx < 0) return -1;
            EnemyDataSO def = EnemyTypes[type];
            bool boss = type == _bossType;
            float hp = (boss ? BalanceFormulas.BossHp(((BossDataSO)def).HpBase, GlobalLevel)
                             : BalanceFormulas.CreepHp(def.BaseHp, GlobalLevel, math.max(1, WaveNumber), Alpha)) * Rules.HpFactor;
            if (((uint)def.Traits & (uint)EnemyTraits.Fortified) != 0) hp *= 2f;   // reforçado (BTD6)
            if (boss && FreePlay) hp *= math.pow(1f + Alpha, math.max(0, WaveNumber - WaveCount));   // chefe também cresce no Modo Livre
            float2 dir = Flow.View.SampleDirection(at);   // voadores seguem a pista (CombatJobs.StatusMoveJob)
            float lane = boss ? 0f : _rng.NextFloat(-LaneOffsetMax, LaneOffsetMax);
            float2 pos = at + new float2(-dir.y, dir.x) * lane;

            Creeps.Items[idx] = new CreepState
            {
                BasePos = at, Pos = pos, PrevPos = pos, Dir = dir, LaneOffset = lane,
                Progress = Flow.View.SampleIntegration(at),
                Hp = hp, MaxHp = hp, Shield = (def.Traits & EnemyTraits.Shield) != 0 ? hp * 0.5f : 0f,
                Armor = def.Armor, MagicResist = def.MagicResist, Speed = def.Speed * Rules.SpeedFactor, Mass = def.Mass,
                Traits = (uint)def.Traits | extraTraits, TypeIndex = type, Serial = ++_serial,
                LeakWeight = boss ? def.LeakWeight : _leakTotal[type], Gold = Rules.KillGold(def.KillGold),
                Flags = CreepFlags.Alive, IsBoss = (byte)(boss ? 1 : 0),
            };
            if (boss)
            {
                _bossSlot = idx;
                _bossSerial = _serial;
                _torchTimer = BossTorchInterval();
                BossHpFraction = 1f;
                // Modo Livre repete o chefe: as fases dele (invocar, escudo, ações periódicas) recomeçam (QA 03/12)
                for (int i = 0; i < _bossPhaseFired.Length; i++)
                {
                    _bossPhaseFired[i] = false;
                    _bossPhaseTimer[i] = _boss.Phases[i].Interval;
                }
                Events.Push(GameEventType.BossSpawned, idx, type, at, hp);
            }
            return idx;
        }

        void Commit()
        {
            for (int i = 0; i < Creeps.Capacity; i++)
            {
                if (Creeps.Active[i] == 0) continue;
                CreepState c = Creeps.Items[i];
                if ((c.Flags & CreepFlags.Dead) != 0)
                {
                    Gold += c.Gold;
                    Events.Push(GameEventType.Kill, i, c.TypeIndex, c.Pos, c.Gold);
                    if (c.HeroHits != 0) GiveKillXp(c);
                    if (c.IsBoss != 0) OnBossDefeated(c);
                    Creeps.Return(i);
                    SpawnChildren(c);
                }
                else if ((c.Flags & CreepFlags.Leaked) != 0)
                {
                    int lost = c.IsBoss != 0 ? Lives : c.LeakWeight;   // chefe custa todas as vidas (§1.2)
                    LivesLost += lost;
                    if (!InfiniteLives) Lives = math.max(0, Lives - lost);
                    Events.Push(GameEventType.Leak, i, c.TypeIndex, c.Pos, lost);
                    if (c.IsBoss != 0) { _bossSlot = -1; _bossLeaked = true; }
                    Creeps.Return(i);
                }
            }
            if (!InfiniteLives && Lives <= 0 && Phase != SimPhase.Lost)
            {
                Phase = SimPhase.Lost;
                Stars = 0;
                Events.Push(GameEventType.Defeat, 0, 0, _corePos, 0);
            }
        }

        /// <summary>Camadas (BTD6): o pai morto solta os filhos no mesmo ponto, um pouco espalhados para trás.</summary>
        void SpawnChildren(in CreepState parent)
        {
            int type = _childType[parent.TypeIndex];
            int count = _childCount[parent.TypeIndex];
            if (type < 0 || count <= 0) return;
            uint inherit = parent.Traits & (uint)(EnemyTraits.Camo | EnemyTraits.Regen);
            for (int k = 0; k < count; k++)
            {
                float2 at = parent.BasePos - parent.Dir * (0.45f * k);
                int idx = Spawn(type, at, inherit);
                if (idx < 0) break;   // pool cheio: os filhos restantes se perdem (raro; o pool é dimensionado com as camadas)
                CreepState child = Creeps.Items[idx];
                child.SlowPct = parent.SlowPct; child.SlowTimer = parent.SlowTimer;   // continua lento se o pai estava
                Creeps.Items[idx] = child;
            }
        }

        void OnWaveCleared()
        {
            WaveDataSO cleared = Level.Waves[WaveIndex(WaveNumber)];
            int bonus = (int)math.round(Rules.WaveGold(cleared != null && !FreePlay ? cleared.GetBonusGold(WaveNumber) : BalanceFormulas.WaveGold(WaveNumber))
                                        * Knowledge.WaveGoldFactor);
            Gold += bonus;
            Events.Push(GameEventType.WaveCleared, WaveNumber, 0, _corePos, bonus);
            for (int h = 0; h < HeroUnit.Length; h++)
                if (HeroUnit[h] >= 0) GainHeroXp(h, HeroLeveling.WaveEndXp(WaveNumber));   // presença (o resto veio dos abates)
            if (!FreePlay && WaveNumber >= WaveCount)
            {
                Phase = SimPhase.Won;
                Stars = BalanceFormulas.Stars(true, LivesLost, StartLives);
                Events.Push(GameEventType.Victory, Stars, 0, _corePos, Stars);
            }
            else
            {
                Phase = SimPhase.Intermission;
                PhaseTimer = IntermissionTime * Rules.IntermissionFactor;
            }
        }

        /// <summary>Onda (1-based, pode passar de WaveCount no Modo Livre) → índice da onda configurada.</summary>
        /// Modo Livre (06/12): depois da última onda, repete só o quarto final da fase (as ondas mais fortes), em
        /// ciclo, com a vida crescendo pelo número da onda. Antes voltava à onda 1 e parecia que a fase recomeçava.
        int WaveIndex(int waveNumber)
        {
            if (WaveCount <= 0) return 0;
            if (waveNumber <= WaveCount) return math.max(0, waveNumber - 1);
            int tail = math.max(1, WaveCount / 4);
            return WaveCount - tail + (waveNumber - WaveCount - 1) % tail;
        }

        // =====================================================================================
        // Chefe (GDD §9.2)
        // =====================================================================================
        float BossTorchInterval()
        {
            if (_boss == null || _boss.Phases == null) return 0f;
            for (int i = 0; i < _boss.Phases.Length; i++)
                if (_boss.Phases[i].Action == BossAction.DisablePedestal) return _boss.Phases[i].Interval;
            return 0f;
        }

        void UpdateBoss()
        {
            if (_bossSlot < 0 || _boss == null || _boss.Phases == null) return;
            CreepState c = Creeps.Items[_bossSlot];
            if (Creeps.Active[_bossSlot] == 0 || c.Serial != _bossSerial || (c.Flags & CreepFlags.Alive) == 0) return;
            BossHpFraction = c.Hp / c.MaxHp;

            BossPhase[] phases = _boss.Phases;
            for (int i = 0; i < phases.Length; i++)
            {
                BossPhase p = phases[i];
                if (p.Action == BossAction.DisablePedestal && p.HpThreshold >= 1f)
                {
                    UpdateTorch(p);
                    continue;
                }
                // Periódicas a partir do limiar: Regen (hibernar do Urso) e StunTowers (carga do Rinoceronte)
                if ((p.Action == BossAction.Regen || p.Action == BossAction.StunTowers || p.Action == BossAction.Dash) && p.Interval > 0f)
                {
                    if (BossHpFraction > p.HpThreshold) continue;
                    _bossPhaseTimer[i] -= Dt;
                    if (_bossPhaseTimer[i] > 0f) continue;
                    _bossPhaseTimer[i] = p.Interval;
                    if (p.Action == BossAction.Regen)
                    {
                        c.Hp = math.min(c.MaxHp, c.Hp + c.MaxHp * p.Value);
                        Creeps.Items[_bossSlot] = c;
                        BossHpFraction = c.Hp / c.MaxHp;
                    }
                    else if (p.Action == BossAction.Dash)
                    {
                        // salto (teleporte) para a frente, seguindo a pista em passos de 0,5 m
                        float left = math.min(p.Value, 16f);
                        for (int k = 0; k < 32 && left > 1e-3f; k++)
                        {
                            float step = math.min(0.5f, left);
                            float2 next = c.BasePos + Flow.View.SampleDirection(c.BasePos) * step;
                            if (!Flow.View.IsWalkable(next)) break;
                            c.BasePos = next;
                            left -= step;
                        }
                        c.Pos = c.BasePos;
                        Creeps.Items[_bossSlot] = c;
                    }
                    else StunTowersNear(c.Pos, p.Value);
                    Events.Push(GameEventType.BossPhase, i, (int)p.Action, c.Pos, p.Value);
                    continue;
                }
                if (_bossPhaseFired[i] || BossHpFraction > p.HpThreshold) continue;
                _bossPhaseFired[i] = true;
                Events.Push(GameEventType.BossPhase, i, (int)p.Action, c.Pos, p.HpThreshold);
                switch (p.Action)
                {
                    case BossAction.Summon:
                        if (p.SummonType != null)
                            for (int k = 0; k < p.SummonCount; k++) Spawn(p.SummonType.PoolId, _lairPos);
                        break;
                    case BossAction.SummonHere:
                        if (p.SummonType != null)
                            for (int k = 0; k < p.SummonCount; k++) Spawn(p.SummonType.PoolId, c.BasePos);
                        break;
                    case BossAction.Shield:
                        c.Shield += c.MaxHp * p.Value;
                        Creeps.Items[_bossSlot] = c;
                        break;
                }
            }
        }

        /// <summary>Carga que atordoa: congela por <paramref name="seconds"/> s os campeões e heróis perto do chefe.</summary>
        void StunTowersNear(float2 center, float seconds)
        {
            float r2 = BossStunRadius * BossStunRadius;
            for (int i = 0; i < MaxUnits; i++)
            {
                TowerState t = Units[i];
                if (t.Active == 0 || math.distancesq(t.Pos, center) > r2) continue;
                t.DisabledTimer = math.max(t.DisabledTimer, seconds);
                Units[i] = t;
                if (t.Pedestal >= 0) Events.Push(GameEventType.PedestalDisabled, t.Pedestal, i, t.Pos, seconds);
            }
        }

        /// <summary>Pisão Glacial: telegrafa 1,5 s numa unidade e a congela por Value s.</summary>
        void UpdateTorch(BossPhase p)
        {
            if (_torchPedestal >= 0)
            {
                _torchTelegraph -= Dt;
                if (_torchTelegraph > 0f) return;
                int unit = PedestalUnit[_torchPedestal];
                if (unit >= 0)
                {
                    TowerState t = Units[unit];
                    t.DisabledTimer = p.Value;
                    Units[unit] = t;
                }
                Events.Push(GameEventType.PedestalDisabled, _torchPedestal, unit, PedestalXZ(_torchPedestal), p.Value);
                _torchPedestal = -1;
                _torchTimer = p.Interval;
                return;
            }
            _torchTimer -= Dt;
            if (_torchTimer > 0f) return;

            int occupied = 0;
            for (int i = 0; i < PedestalUnit.Length; i++) if (PedestalUnit[i] >= 0) occupied++;
            if (occupied == 0) { _torchTimer = p.Interval; return; }
            int pick = _rng.NextInt(0, occupied);
            for (int i = 0; i < PedestalUnit.Length; i++)
            {
                if (PedestalUnit[i] < 0) continue;
                if (pick-- == 0) { _torchPedestal = i; break; }
            }
            _torchTelegraph = TorchTelegraph;
            Events.Push(GameEventType.PedestalTelegraph, _torchPedestal, 0, PedestalXZ(_torchPedestal), TorchTelegraph);
        }

        void OnBossDefeated(in CreepState c)
        {
            _bossSlot = -1;
            BossHpFraction = 0f;
            Events.Push(GameEventType.BossDefeated, 0, c.TypeIndex, c.Pos, 0);
            if (Level.UnlocksHero != null && !FreePlay)
                Events.Push(GameEventType.HeroRescued, Level.UnlocksHero.Id, 0, c.Pos, 0);
        }

        // =====================================================================================
        // Comandos do jogador (zero-GC)
        // =====================================================================================
        public float2 PedestalXZ(int pedestal) => new float2(Pedestals[pedestal].x, Pedestals[pedestal].z);

        public bool StartNextWave(bool early)
        {
            if (Phase != SimPhase.Building && Phase != SimPhase.Intermission) return false;
            if (WaveCount == 0 || (WaveNumber >= WaveCount && !FreePlay)) return false;
            TakeSnapshot();   // antes do bônus: salvar/continuar não pode repetir o bônus de adiantar (QA 03/12)
            if (early) Gold += EarlyCallBonus;   // GDD §8.5
            WaveNumber++;
            _cursor = _waveFirst[WaveIndex(WaveNumber)];
            _waveTime = 0f;
            Phase = SimPhase.WaveActive;
            PhaseTimer = 0f;
            Events.Push(GameEventType.WaveStarted, WaveNumber, WaveCount, _lairPos, 0);
            return true;
        }

        public int EarlyCallBonus => !Rules.NoEarlyBonus && (Phase == SimPhase.Building || Phase == SimPhase.Intermission)
            ? math.min(BalanceFormulas.MaxEarlyCallGold, (int)math.ceil(PhaseTimer)) : 0;

        /// <summary>
        /// Campeão liberado nesta partida. Um modo "Só X" libera os campeões dele mesmo antes do capítulo em que
        /// abririam (senão "Só Místicos" no capítulo 1 ficaria sem nenhum campeão).
        /// </summary>
        public bool IsArchetypeAllowed(TowerDataSO def) =>
            Rules.AllowsArchetype(def.Archetype)
            && (Rules.AllowedArchetypes != MatchRules.AllArchetypes || BalanceFormulas.IsArchetypeUnlocked(def.Archetype, GlobalLevel));

        /// <summary>Preço do campeão nesta partida (dificuldade aplicada). Use sempre este, nunca def.BaseCost.</summary>
        public int TowerCost(int defIndex) => Price(TowerDefs[defIndex].BaseCost);

        /// <summary>Preço final: dificuldade (Rules) e desconto do Saber Ancestral.</summary>
        public int Price(int baseCost) => Knowledge.PriceFactor == 1f ? Rules.Cost(baseCost)
                                        : math.max(0, (int)math.round(Rules.Cost(baseCost) * Knowledge.PriceFactor));

        /// <summary>Preço de chamar o herói nesta partida (dificuldade aplicada).</summary>
        public int HeroCost(int hero) => Price(Loadout[hero].SummonCost);

        /// <summary>Vender é permitido nesta partida? (Desafio Puro proíbe.)</summary>
        public bool SellAllowed => !Rules.NoSell;

        // =====================================================================================
        // Modo Livre e Continuar (estilo BTD6)
        // =====================================================================================
        /// <summary>Depois da vitória: segue jogando com as ondas em ciclo; a vida cresce com o número da onda (α).</summary>
        public bool EnterFreePlay()
        {
            if (Phase != SimPhase.Won || WaveCount == 0) return false;
            FreePlay = true;
            Phase = SimPhase.Intermission;
            PhaseTimer = IntermissionTime * Rules.IntermissionFactor;
            return true;
        }

        /// <summary>Dá para continuar depois de perder? Não se o chefe passou nem no Desafio Puro.</summary>
        public bool CanContinue => Phase == SimPhase.Lost && !Rules.NoContinue && !_bossLeaked;

        /// <summary>Continua do ponto em que perdeu, com as vidas cheias. O custo (Ouro do Tempo) é cobrado pela UI.</summary>
        public bool Continue()
        {
            if (!CanContinue) return false;
            Continues++;
            Lives = StartLives;
            bool waveRunning = WaveNumber > 0 && (_cursor < _waveEnd[WaveIndex(WaveNumber)] || Creeps.ActiveCount > 0);
            Phase = waveRunning ? SimPhase.WaveActive : SimPhase.Intermission;
            if (!waveRunning) PhaseTimer = IntermissionTime;
            return true;
        }

        // ---------------------------------------------------------------- posicionamento livre (zero-GC)
        /// <summary>Distância do ponto ao eixo do caminho (m).</summary>
        public float DistanceToPath(Vector3 p)
        {
            float best = float.MaxValue;
            for (int s = 0; s < _path.Length - 1; s++)
            {
                float ax = _path[s].x, az = _path[s].z;
                float bx = _path[s + 1].x - ax, bz = _path[s + 1].z - az;
                float len2 = bx * bx + bz * bz;
                float t = len2 > 0f ? math.saturate(((p.x - ax) * bx + (p.z - az) * bz) / len2) : 0f;
                float dx = p.x - (ax + bx * t), dz = p.z - (az + bz * t);
                best = math.min(best, dx * dx + dz * dz);
            }
            return math.sqrt(best);
        }

        /// <summary>
        /// Pode construir aqui? Dentro da área do mapa, fora do caminho (com a base inteira), longe do covil e do
        /// Núcleo e sem encostar em outra unidade. <paramref name="ignoreSpot"/>: ponto que está sendo movido.
        /// </summary>
        public bool CanPlaceAt(Vector3 p, int ignoreSpot = -1)
        {
            if (!_playArea.Contains(new Vector2(p.x, p.z))) return false;
            if (_path == null || DistanceToPath(p) < _pathHalfWidth + FootprintRadius) return false;
            float lx = p.x - _lairPos.x, lz = p.z - _lairPos.y, cx = p.x - _corePos.x, cz = p.z - _corePos.y;
            float clear2 = LandmarkClearance * LandmarkClearance;
            if (lx * lx + lz * lz < clear2 || cx * cx + cz * cz < clear2) return false;
            float min2 = 4f * FootprintRadius * FootprintRadius;
            for (int i = 0; i < SpotCount; i++)
            {
                if (i == ignoreSpot || PedestalUnit[i] < 0) continue;
                float dx = p.x - Pedestals[i].x, dz = p.z - Pedestals[i].z;
                if (dx * dx + dz * dz < min2) return false;
            }
            return true;
        }

        /// <summary>Ponto vazio movido (ou criado) em <paramref name="p"/>; -1 se não pode construir ali.</summary>
        public int AcquireSpot(Vector3 p)
        {
            if (!CanPlaceAt(p)) return -1;
            p.y = 0f;
            for (int i = 0; i < SpotCount; i++)
                if (PedestalUnit[i] < 0) { Pedestals[i] = p; return i; }
            if (SpotCount >= MaxSpots) return -1;
            Pedestals[SpotCount] = p;
            return SpotCount++;
        }

        /// <summary>Unidade (ponto ocupado) mais perto de <paramref name="p"/> num raio; -1 se nenhuma.</summary>
        public int OccupiedSpotNear(Vector3 p, float radius)
        {
            int best = -1;
            float bestD = radius * radius;
            for (int i = 0; i < SpotCount; i++)
            {
                if (PedestalUnit[i] < 0) continue;
                float dx = Pedestals[i].x - p.x, dz = Pedestals[i].z - p.z;
                float d = dx * dx + dz * dz;
                if (d <= bestD) { bestD = d; best = i; }
            }
            return best;
        }

        public bool CanBuild(int pedestal, int defIndex) =>
            pedestal >= 0 && pedestal < SpotCount && PedestalUnit[pedestal] < 0
            && defIndex >= 0 && defIndex < TowerDefs.Length && IsArchetypeAllowed(TowerDefs[defIndex])
            && Gold >= TowerCost(defIndex) && IsPlaying && CanAddTower(defIndex);

        /// <summary>Campeões (torres) em campo agora.</summary>
        public int TowerCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < MaxUnits; i++) if (Units[i].Active != 0 && Units[i].Kind == UnitKind.Tower) n++;
                return n;
            }
        }

        /// <summary>Missão com limite de campeões (ex.: "Dois Caçadores") e o limite foi atingido.</summary>
        public bool TowerLimitReached => Rules.MaxTowers > 0 && TowerCount >= Rules.MaxTowers;

        /// <summary>Campeões deste tipo em campo (Odisseia: tripulação).</summary>
        public int TowerCountOf(TowerArchetype a)
        {
            int n = 0;
            for (int i = 0; i < MaxUnits; i++)
                if (Units[i].Active != 0 && Units[i].Kind == UnitKind.Tower && TowerDefs[Units[i].DefIndex].Archetype == a) n++;
            return n;
        }

        /// <summary>Quantos ainda cabem deste tipo na tripulação (int.MaxValue sem Odisseia).</summary>
        public int CrewLeft(TowerArchetype a) => Rules.HasCrew ? math.max(0, Rules.CrewFor(a) - TowerCountOf(a)) : int.MaxValue;

        /// <summary>Limites de missão e de tripulação deixam pôr mais um campeão deste tipo?</summary>
        public bool CanAddTower(int defIndex) =>
            !TowerLimitReached && (!Rules.HasCrew || CrewLeft(TowerDefs[defIndex].Archetype) > 0);

        public bool IsPlaying => Phase == SimPhase.Building || Phase == SimPhase.WaveActive || Phase == SimPhase.Intermission;

        public int BuildTower(int pedestal, int defIndex)
        {
            if (!CanBuild(pedestal, defIndex)) return -1;
            TowerDataSO def = TowerDefs[defIndex];
            int slot = PlaceUnit(PedestalXZ(pedestal), pedestal, defIndex, UnitKind.Tower, default);
            if (slot < 0) return -1;
            int cost = TowerCost(defIndex);
            Gold -= cost;
            Spent[slot] = cost;
            PedestalUnit[pedestal] = slot;
            Events.Push(GameEventType.TowerBuilt, slot, pedestal, PedestalXZ(pedestal), cost);
            return slot;
        }

        /// <summary>Posiciona uma torre sem custo e fora de pedestal (testes de estresse/ferramentas).</summary>
        public int PlaceTowerFree(float2 pos, int defIndex, UpgradeState upgrades) =>
            PlaceUnit(pos, -1, defIndex, UnitKind.Tower, upgrades);

        int PlaceUnit(float2 pos, int pedestal, int defIndex, byte kind, UpgradeState upgrades)
        {
            for (int i = 0; i < MaxUnits; i++)
            {
                if (Units[i].Active != 0) continue;
                Units[i] = new TowerState { Pos = pos, Pedestal = pedestal, DefIndex = defIndex, Kind = kind, Active = 1, Target = -1 };
                Upgrades[i] = upgrades;
                Spent[i] = 0;
                if (kind == UnitKind.Tower) RecomputeTower(i); else RecomputeHero(i);
                return i;
            }
            return -1;
        }

        public int UpgradeCost(int slot, int path)
        {
            TowerDataSO def = TowerDefs[Units[slot].DefIndex];
            int next = Upgrades[slot].Get(path) + 1;
            return next > UpgradeState.MaxTier ? int.MaxValue : Price(def.GetTierCost(path, next));
        }

        public bool CanUpgrade(int slot, int path) =>
            IsPlaying && slot >= 0 && Units[slot].Active != 0 && Units[slot].Kind == UnitKind.Tower
            && Upgrades[slot].CanUpgrade(path, MaxTier) && Gold >= UpgradeCost(slot, path);

        /// <summary>Upgrade travado por regra (5-2-0 ou onboarding), independente do ouro.</summary>
        public bool IsPathLocked(int slot, int path) => !Upgrades[slot].CanUpgrade(path, MaxTier);

        public bool Upgrade(int slot, int path)
        {
            if (!CanUpgrade(slot, path)) return false;
            int cost = UpgradeCost(slot, path);
            UpgradeState u = Upgrades[slot];
            u.TryUpgrade(path, MaxTier);
            Upgrades[slot] = u;
            Gold -= cost;
            Spent[slot] += cost;
            RecomputeTower(slot);
            Events.Push(GameEventType.TowerUpgraded, slot, path, Units[slot].Pos, u.Get(path));
            return true;
        }

        public int SellValue(int slot) => Knowledge.SellBonus > 0f
            ? (int)math.ceil(Spent[slot] * (BalanceFormulas.SellRatio + Knowledge.SellBonus))
            : BalanceFormulas.SellValue(Spent[slot]);

        public void Sell(int slot)
        {
            if (slot < 0 || Units[slot].Active == 0 || Units[slot].Kind != UnitKind.Tower || !IsPlaying || !SellAllowed) return;
            int value = SellValue(slot);
            Gold += value;
            int pedestal = Units[slot].Pedestal;
            if (pedestal >= 0) PedestalUnit[pedestal] = -1;
            ClearSoldiers(slot);
            Events.Push(GameEventType.TowerSold, slot, pedestal, Units[slot].Pos, value);
            Units[slot] = default;
            Upgrades[slot] = default;
            Spent[slot] = 0;
        }

        public void SetPriority(int slot, TargetPriority priority)
        {
            TowerState t = Units[slot];
            t.Priority = (byte)priority;
            Units[slot] = t;
        }

        void RecomputeTower(int slot)
        {
            TowerState t = Units[slot];
            TowerDataSO def = TowerDefs[t.DefIndex];
            UpgradeState u = Upgrades[slot];
            t.Archetype = (byte)def.Archetype;
            t.Interval = math.max(0.05f, def.GetStat(StatId.Interval, def.Interval, u));
            t.Interval /= _auraHaste;   // aura de herói (ex.: Tambores da Tribo do Krog)
            t.Range = def.GetStat(StatId.Range, def.Range, u) * Knowledge.RangeFor(def.Archetype) * _auraRange;
            t.CritChance = def.GetStat(StatId.CritChance, 0f, u);
            t.HitsFlying = (byte)(def.HitsFlying ? 1 : 0);
            bool camo = def.DetectsCamo;

            HitPayload p = default;
            p.DamageType = (byte)def.DamageType;
            p.Damage = def.GetStat(StatId.Damage, def.Damage, u) * EraPower;
            p.Splash = def.GetStat(StatId.SplashRadius, def.SplashRadius, u);
            p.ArmorIgnore = def.GetStat(StatId.ArmorIgnore, 0f, u);
            p.KnockbackBossMul = 0.25f;

            if (def.Archetype == TowerArchetype.Guard)
            {
                // Quartel: a torre não ataca; o golpe (com os efeitos das melhorias) é de cada soldado.
                p.Damage = def.GetStat(StatId.Damage, def.SoldierDamage, u) * EraPower;
                t.Interval = 1e6f;
            }

            for (int path = 0; path < UpgradeState.PathCount; path++)
            {
                int tier = u.Get(path);
                for (int k = 0; k < tier; k++)
                    if (def.Paths[path].Tiers[k].GrantsCamoDetection) camo = true;
                if (tier == 0) continue;
                SkillEffect[] fx = def.Paths[path].Tiers[tier - 1].OnHitEffects;   // vale o maior tier comprado
                if (fx == null) continue;
                for (int e = 0; e < fx.Length; e++) ApplyOnHitEffect(ref p, fx[e]);
            }
            t.DetectsCamo = (byte)(camo ? 1 : 0);
            p.Damage *= Knowledge.DamageFor(def.Archetype) * _auraDamage;   // Saber Ancestral e aura de herói
            t.ProjectileSpeed = ProjectileSpeedFor(def.Archetype);
            t.Payload = p;
            Units[slot] = t;
            if (def.Archetype == TowerArchetype.Guard) SetupSoldiers(slot, def);
        }

        // =====================================================================================
        // Soldados do Guardião (zero-GC: array fixo, laços simples)
        // =====================================================================================
        /// <summary>Ponto do caminho mais perto de <paramref name="p"/> e a direção do trecho.</summary>
        float2 NearestOnPath(float2 p, out float2 tangent)
        {
            float best = float.MaxValue;
            float2 point = p;
            tangent = new float2(1f, 0f);
            for (int s = 0; s < _path.Length - 1; s++)
            {
                float2 a = new float2(_path[s].x, _path[s].z), b = new float2(_path[s + 1].x, _path[s + 1].z);
                float2 ab = b - a;
                float len2 = math.lengthsq(ab);
                if (len2 < 1e-6f) continue;
                float t = math.saturate(math.dot(p - a, ab) / len2);
                float2 q = a + ab * t;
                float d = math.distancesq(p, q);
                if (d < best) { best = d; point = q; tangent = ab / math.sqrt(len2); }
            }
            return point;
        }

        /// <summary>Postos no caminho (no alcance do quartel). Soldados novos saem do quartel um por vez.</summary>
        void SetupSoldiers(int slot, TowerDataSO def)
        {
            TowerState t = Units[slot];
            float2 tangent = new float2(1f, 0f);
            float2 rally = t.Pos;
            if (_path != null) rally = NearestOnPath(t.Pos, out tangent);
            float2 toRally = rally - t.Pos;
            float d = math.length(toRally);
            if (d > t.Range && d > 1e-4f) rally = t.Pos + toRally / d * t.Range;   // caminho longe: fica na borda do alcance
            UpgradeState u = Upgrades[slot];
            int count = math.clamp((int)math.round(def.GetStat(StatId.SoldierCount, def.SoldierCount, u)), 1, SoldiersPerGuard);
            float hp = math.max(1f, def.GetStat(StatId.SoldierHp, def.SoldierHp, u)) * EraPower;   // Veteranos / Formação
            float interval = math.max(0.2f, def.GetStat(StatId.Interval, def.SoldierInterval, u)); // Fúria
            interval /= _auraHaste;   // aura de herói (Tambores da Tribo…)
            for (int k = 0; k < SoldiersPerGuard; k++)
            {
                ref SoldierState s = ref Soldiers[slot * SoldiersPerGuard + k];
                if (k >= count) { s = default; continue; }
                s.Post = rally + tangent * ((k - (count - 1) * 0.5f) * SoldierSpacing);
                s.MaxHp = hp;
                s.Interval = interval;
                if (s.Active != 0) continue;            // melhoria: mantém quem já está em campo
                s.Active = 1;
                s.Alive = 0;
                s.Respawn = 0.3f + 0.6f * k;            // saem em fila
                s.Engaged = -1;
                s.Hp = hp;
                s.Pos = s.PrevPos = t.Pos;
            }
        }

        void ClearSoldiers(int slot)
        {
            for (int k = 0; k < SoldiersPerGuard; k++) Soldiers[slot * SoldiersPerGuard + k] = default;
        }

        /// <summary>
        /// Alvo do soldado dentro do alcance do Guardião (<paramref name="center"/>, <paramref name="radius"/>):
        /// primeiro um inimigo LIVRE (o soldado o segura e apanha dele); se não houver, ajuda outro soldado no
        /// inimigo já segurado mais perto (ou no chefe) — bate sem apanhar, porque o inimigo luta com quem segura.
        /// </summary>
        int FindBlockTarget(float2 center, float radius, float2 from, out int serial, out byte holder)
        {
            int free = FindFreeTarget(center, radius, from, out serial);
            holder = 1;
            if (free >= 0) return free;
            holder = 0;
            serial = 0;
            int best = -1;
            float r2 = radius * radius, bestD = float.MaxValue;
            var items = Creeps.Items;
            for (int i = 0; i < Creeps.Capacity; i++)
            {
                if (Creeps.Active[i] == 0) continue;
                CreepState c = items[i];
                if ((c.Flags & CreepFlags.Alive) == 0 || (c.Traits & (uint)EnemyTraits.Flying) != 0) continue;
                if (c.Blocked == 0 && c.IsBoss == 0) continue;   // só reforça quem já está em combate
                if (math.distancesq(c.Pos, center) > r2) continue;
                float d = math.distancesq(c.Pos, from);
                if (d < bestD) { bestD = d; best = i; }
            }
            if (best >= 0)
            {
                serial = items[best].Serial;
                if (items[best].IsBoss != 0) holder = 1;   // o chefe pisoteia todo mundo em volta
            }
            return best;
        }

        /// <summary>Inimigo livre (não segurado, não voador) no alcance, o mais perto do soldado; reivindica.</summary>
        int FindFreeTarget(float2 center, float radius, float2 from, out int serial)
        {
            serial = 0;
            int best = -1;
            float r2 = radius * radius, bestD = float.MaxValue;
            var items = Creeps.Items;
            for (int i = 0; i < Creeps.Capacity; i++)
            {
                if (Creeps.Active[i] == 0) continue;
                CreepState c = items[i];
                if ((c.Flags & CreepFlags.Alive) == 0 || c.Blocked != 0) continue;
                if ((c.Traits & (uint)EnemyTraits.Flying) != 0) continue;
                if (math.distancesq(c.Pos, center) > r2) continue;
                float d = math.distancesq(c.Pos, from);
                if (d < bestD) { bestD = d; best = i; }
            }
            if (best < 0) return -1;
            CreepState chosen = items[best];
            serial = chosen.Serial;
            if (chosen.IsBoss == 0) { chosen.Blocked = 1; items[best] = chosen; }
            return best;
        }

        /// <summary>
        /// Dano/s que um inimigo causa no soldado que o segura. Cresce junto com a vida do inimigo (fase, onda,
        /// Era), para os soldados não ficarem fortes demais no fim do jogo.
        /// </summary>
        public float CreepMeleeDps(in CreepState c)
        {
            float baseHp = EnemyTypes[c.TypeIndex].BaseHp;
            float scale = baseHp > 0f ? c.MaxHp / baseHp : EraPower;
            return (CreepMeleeBase + CreepMeleePerMass * c.Mass) * scale;
        }

        void UpdateSoldiers()
        {
            var items = Creeps.Items;
            var active = Creeps.Active;
            // Bloqueio vale só enquanto alguém segura: limpa e reivindica de novo a cada tick.
            for (int i = 0; i < Creeps.Capacity; i++)
                if (active[i] != 0 && items[i].Blocked != 0) { CreepState c = items[i]; c.Blocked = 0; items[i] = c; }

            // Passe 1: confirma quem continua segurando quem (antes de procurar alvos novos).
            for (int s = 0; s < Soldiers.Length; s++)
            {
                ref SoldierState so = ref Soldiers[s];
                if (so.Active == 0 || so.Alive == 0 || so.Engaged < 0) continue;
                int e = so.Engaged;
                if (active[e] == 0 || items[e].Serial != so.EngagedSerial || (items[e].Flags & CreepFlags.Alive) == 0) { so.Engaged = -1; continue; }
                TowerState owner = Units[s / SoldiersPerGuard];
                float leash = owner.Range + SoldierLeash;
                if (math.distancesq(items[e].Pos, owner.Pos) > leash * leash) { so.Engaged = -1; continue; }   // saiu do alcance
                if (items[e].IsBoss != 0) { so.Holder = 1; continue; }
                // O primeiro da fila segura (e apanha); os outros no mesmo inimigo só ajudam.
                if (items[e].Blocked == 0) { CreepState c = items[e]; c.Blocked = 1; items[e] = c; so.Holder = 1; }
                else so.Holder = 0;
            }

            // Passe 2: renascer, andar, bater e apanhar.
            for (int s = 0; s < Soldiers.Length; s++)
            {
                ref SoldierState so = ref Soldiers[s];
                if (so.Active == 0) continue;
                TowerState tower = Units[s / SoldiersPerGuard];
                if (tower.Active == 0) { so = default; continue; }
                so.PrevPos = so.Pos;
                if (so.Swing > 0f) so.Swing -= Dt;
                if (so.Alive == 0)
                {
                    so.Respawn -= Dt;
                    if (so.Respawn > 0f) continue;
                    so.Alive = 1;
                    so.Hp = so.MaxHp;
                    so.Engaged = -1;
                    so.AttackTimer = 0f;
                    so.Pos = so.PrevPos = tower.Pos;   // sai do quartel
                    continue;
                }

                if (so.Engaged < 0) so.Engaged = FindBlockTarget(tower.Pos, tower.Range, so.Pos, out so.EngagedSerial, out so.Holder);
                else if (so.Holder == 0)
                {
                    // Ajudante: se aparecer um inimigo livre no alcance, larga o reforço e vai segurá-lo.
                    int free = FindFreeTarget(tower.Pos, tower.Range, so.Pos, out int freeSerial);
                    if (free >= 0) { so.Engaged = free; so.EngagedSerial = freeSerial; so.Holder = 1; }
                }
                float2 goal = so.Post;
                if (so.Engaged >= 0)
                {
                    float2 cp = items[so.Engaged].Pos;
                    goal = cp + math.normalizesafe(so.Pos - cp, new float2(0f, 1f)) * 1.0f;   // encosta no inimigo
                }
                float2 delta = goal - so.Pos;
                float dist = math.length(delta), step = SoldierSpeed * Dt;
                so.Pos = dist <= step ? goal : so.Pos + delta / dist * step;

                if (so.Engaged < 0) { so.Hp = math.min(so.MaxHp, so.Hp + SoldierRegen * Dt); continue; }
                int e2 = so.Engaged;
                CreepState creep = items[e2];
                if (math.distance(so.Pos, creep.Pos) > SoldierReach) continue;
                so.AttackTimer -= Dt;
                if (so.AttackTimer <= 0f)
                {
                    DamageCalculator.ApplyHit(ref creep, tower.Payload);
                    items[e2] = creep;
                    so.AttackTimer += so.Interval;
                    so.Swing = 0.25f;
                }
                if (so.Holder != 0) so.Hp -= CreepMeleeDps(creep) * Dt;   // revida em quem segura
                if (so.Hp <= 0f)
                {
                    so.Alive = 0;
                    so.Respawn = SoldierRespawn;
                    so.Engaged = -1;
                }
            }
        }

        void ApplyOnHitEffect(ref HitPayload p, in SkillEffect fx)
        {
            switch (fx.Type)
            {
                case EffectType.DoT:
                    p.DotDps = fx.Magnitude * EraPower;
                    p.DotDuration = fx.Duration;
                    p.DotType = (byte)fx.DamageType;
                    break;
                case EffectType.Knockback:
                    p.Knockback = fx.Magnitude;
                    p.KnockbackBossMul = fx.BossMultiplier;
                    break;
                case EffectType.Stun:
                    p.StunDuration = fx.Duration;
                    break;
                case EffectType.Shred:
                    p.ArmorIgnore = math.max(p.ArmorIgnore, fx.Magnitude);
                    break;
                case EffectType.Slow:
                    p.SlowPct = math.max(p.SlowPct, fx.Magnitude);
                    p.SlowDuration = math.max(p.SlowDuration, fx.Duration);
                    p.SlowBossMul = fx.BossMultiplier > 0f ? fx.BossMultiplier : 0.5f;
                    break;
            }
        }

        /// <summary>PROV: velocidade de projétil por arquétipo (m/s). 0 = acerto instantâneo.</summary>
        static float ProjectileSpeedFor(TowerArchetype a)
        {
            switch (a)
            {
                case TowerArchetype.Marksman: return 22f;
                case TowerArchetype.Launcher: return 11f;
                case TowerArchetype.Alchemist: return 16f;
                default: return 0f;
            }
        }

        // =====================================================================================
        // Heróis (GDD §6.1)
        // =====================================================================================
        public bool HeroesAllowed(bool devOverride) => devOverride || BalanceFormulas.HeroSlotsForLevel(GlobalLevel) > 0;

        public bool CanSummonHero(int hero, int pedestal) =>
            IsPlaying && !Rules.NoHero && hero >= 0 && hero < Loadout.Length && HeroUnit[hero] < 0
            && pedestal >= 0 && pedestal < SpotCount && PedestalUnit[pedestal] < 0
            && Gold >= HeroCost(hero);

        public int SummonHero(int hero, int pedestal)
        {
            if (!CanSummonHero(hero, pedestal)) return -1;
            int slot = PlaceUnit(PedestalXZ(pedestal), pedestal, hero, UnitKind.Hero, default);
            if (slot < 0) return -1;
            Gold -= HeroCost(hero);
            PedestalUnit[pedestal] = slot;
            HeroUnit[hero] = slot;
            Events.Push(GameEventType.HeroSummoned, hero, pedestal, PedestalXZ(pedestal), 0);
            return slot;
        }

        /// <summary>Posiciona um herói sem custo e fora de pedestal (testes de estresse).</summary>
        public int PlaceHeroFree(int hero, float2 pos)
        {
            int slot = PlaceUnit(pos, -1, hero, UnitKind.Hero, default);
            if (slot >= 0) HeroUnit[hero] = slot;
            return slot;
        }

        /// <summary>ProjectileState.Visual dos heróis: HeroVisualBase + índice no Loadout (torres usam 0–3).</summary>
        public const int HeroVisualBase = 200;

        void RecomputeHero(int slot)
        {
            TowerState t = Units[slot];
            HeroDataSO h = Loadout[t.DefIndex];
            int level = HeroLevel != null && t.DefIndex < HeroLevel.Length ? HeroLevel[t.DefIndex] : 1;
            t.Interval = math.max(0.05f, h.AttackInterval * HeroLeveling.IntervalFactor(level));
            // Simplificação do MVP: o herói ataca do pedestal tudo o que entra no raio de guarda.
            t.Range = math.max(h.AttackRange, h.GuardRadius) * HeroLeveling.RangeFactor(level);
            t.HitsFlying = (byte)(h.AttackRange >= 3f ? 1 : 0);
            bool melee = HeroAttacks.Style(h.Id) == HeroAttackStyle.Melee;   // Gara: corte de foice, sem projétil
            t.ProjectileSpeed = h.AttackRange >= 3f && !melee ? 18f : 0f;
            t.Archetype = (byte)(HeroVisualBase + t.DefIndex);   // o projétil sabe qual herói o atirou (lança 3D do Krog)
            HitPayload p = default;
            p.DamageType = (byte)h.AttackType;
            p.Damage = h.AttackDamage * EraPower * HeroLeveling.DamageFactor(level);
            p.KnockbackBossMul = 0.25f;
            p.HeroMark = (byte)(t.DefIndex < 8 ? 1 << t.DefIndex : 0);
            if (melee) p.Splash = HeroAttacks.MeleeArc;   // o arco do golpe pega quem está colado no alvo
            // marcos de nível (HeroMilestones): o que o herói ganha nos níveis 3, 7, 10… (auras ficam em RefreshEraAuras)
            HeroMilestone[] ms = HeroMilestones.For(h.Id);
            for (int m = 0; m < ms.Length; m++)
            {
                HeroMilestone x = ms[m];
                if (level < x.Level) continue;
                switch (x.Kind)
                {
                    case MilestoneKind.Burn: p.DotDps = p.Damage * x.A; p.DotDuration = x.B; p.DotType = p.DamageType; break;
                    case MilestoneKind.Slow: p.SlowPct = math.max(p.SlowPct, x.A); p.SlowDuration = math.max(p.SlowDuration, x.B); p.SlowBossMul = 0.5f; break;
                    case MilestoneKind.Stun: p.StunDuration = math.max(p.StunDuration, x.A); break;
                    case MilestoneKind.ArmorPierce: p.ArmorIgnore = math.max(p.ArmorIgnore, x.A); break;
                    case MilestoneKind.Splash: p.Splash = math.max(p.Splash, x.A); break;
                    case MilestoneKind.Knockback: p.Knockback = math.max(p.Knockback, x.A); break;
                    case MilestoneKind.Camo: t.DetectsCamo = 1; break;
                    case MilestoneKind.AttackSpeed: t.Interval = math.max(0.05f, t.Interval / (1f + x.A)); break;
                    case MilestoneKind.Range: t.Range *= 1f + x.A; break;
                }
            }
            t.Payload = p;
            if (p.Damage <= 0f) t.Range = 0f;
            Units[slot] = t;
        }

        /// <summary>
        /// Auras de nível 15 (ex.: Tambores da Tribo do Krog): valem enquanto o herói está em campo, no nível, numa fase
        /// da era dele. Campeões de fases de outras eras nunca recebem. Ao mudar, recalcula os campeões (e soldados).
        /// </summary>
        void RefreshEraAuras()
        {
            float haste = 1f, damage = 1f, range = 1f;
            for (int h = 0; h < Loadout.Length; h++)
            {
                HeroDataSO hd = Loadout[h];
                if (HeroUnit[h] < 0 || hd == null || hd.Era != Era) continue;
                HeroMilestone[] ms = HeroMilestones.For(hd.Id);
                for (int m = 0; m < ms.Length; m++)
                {
                    HeroMilestone x = ms[m];
                    if (!x.IsAura || HeroLevel[h] < x.Level) continue;
                    if (x.Kind == MilestoneKind.AuraHaste) haste = math.max(haste, 1f + x.A);
                    else if (x.Kind == MilestoneKind.AuraDamage) damage = math.max(damage, 1f + x.A);
                    else range = math.max(range, 1f + x.A);
                }
            }
            if (haste == _auraHaste && damage == _auraDamage && range == _auraRange) return;
            _auraHaste = haste; _auraDamage = damage; _auraRange = range;
            EraHaste = haste > 1f;
            for (int i = 0; i < MaxUnits; i++)
                if (Units[i].Active != 0 && Units[i].Kind == UnitKind.Tower) RecomputeTower(i);
        }

        /// <summary>Multiplicadores da habilidade pelos marcos (força e recarga).</summary>
        void SkillMilestones(int hero, out float power, out float cooldown)
        {
            power = 1f; cooldown = 1f;
            HeroMilestone[] ms = HeroMilestones.For(Loadout[hero].Id);
            for (int m = 0; m < ms.Length; m++)
            {
                if (HeroLevel[hero] < ms[m].Level) continue;
                if (ms[m].Kind == MilestoneKind.SkillPower) power *= 1f + ms[m].A;
                else if (ms[m].Kind == MilestoneKind.SkillCooldown) cooldown *= 1f - ms[m].A;
            }
        }

        /// <summary>
        /// Abate com participação de herói (07/12): cada herói que acertou o inimigo e ainda está em campo ganha a
        /// parte dele do XP da onda na hora — pode subir de nível no meio da onda. Zero alocação.
        /// </summary>
        void GiveKillXp(in CreepState c)
        {
            int wave = math.max(1, WaveNumber);
            int units = WaveCount > 0 ? _waveUnits[WaveIndex(wave)] : 1;
            float xp = HeroLeveling.KillXp(wave, units);
            if (c.IsBoss != 0) xp += HeroLeveling.WaveXp(wave) * HeroLeveling.BossKillXpShare;
            for (int h = 0; h < HeroUnit.Length && h < 8; h++)
            {
                if ((c.HeroHits & (1 << h)) == 0 || HeroUnit[h] < 0) continue;
                _heroXpCarry[h] += xp;
                int whole = (int)_heroXpCarry[h];
                if (whole <= 0) continue;
                _heroXpCarry[h] -= whole;
                GainHeroXp(h, whole);
            }
        }

        /// <summary>Soma XP ao herói; ao subir de nível, recalcula os atributos e avisa a apresentação.</summary>
        public void GainHeroXp(int hero, int xp)
        {
            if (hero < 0 || hero >= HeroXp.Length || xp <= 0) return;
            AddHeroXpRaw(hero, (int)math.round(xp * Knowledge.HeroXpFactor));
        }

        // ---------------------------------------------------------------- comprar nível do herói (07/12)
        public int HeroXpToNext(int hero) => HeroLeveling.XpToNextLevel(HeroXp[hero]);

        /// <summary>Ouro da fase para o próximo nível (com a dificuldade e os descontos da partida).</summary>
        public int HeroLevelGoldCost(int hero) => Price(HeroXpToNext(hero) * HeroLeveling.GoldPerXp);

        bool HeroCanLevel(int hero) =>
            IsPlaying && hero >= 0 && hero < HeroXp.Length && HeroUnit[hero] >= 0 && HeroLevel[hero] < HeroLeveling.MaxLevel;

        public bool CanBuyHeroLevel(int hero) => HeroCanLevel(hero) && Gold >= HeroLevelGoldCost(hero);

        /// <summary>Paga com o ouro da fase e sobe exatamente um nível.</summary>
        public bool BuyHeroLevel(int hero)
        {
            if (!CanBuyHeroLevel(hero)) return false;
            Gold -= HeroLevelGoldCost(hero);
            AddHeroXpRaw(hero, HeroXpToNext(hero));
            return true;
        }

        /// <summary>Nível pago com moeda da conta (Ouro do Tempo ou Gemas): só até o nível 10.</summary>
        public bool CanGrantHeroLevel(int hero) => HeroCanLevel(hero) && HeroLevel[hero] < HeroLeveling.MetaLevelCap;

        /// <summary>A apresentação já cobrou da conta; aqui só sobe um nível.</summary>
        public bool GrantHeroLevel(int hero)
        {
            if (!CanGrantHeroLevel(hero)) return false;
            AddHeroXpRaw(hero, HeroXpToNext(hero));
            return true;
        }

        void AddHeroXpRaw(int hero, int xp)
        {
            HeroXp[hero] += xp;
            int level = HeroLeveling.LevelForXp(HeroXp[hero]);
            if (level <= HeroLevel[hero]) return;
            HeroLevel[hero] = level;
            int unit = HeroUnit[hero];
            if (unit >= 0)
            {
                RecomputeHero(unit);
                Events.Push(GameEventType.HeroLevelUp, hero, level, Units[unit].Pos, level);
            }
        }

        // =====================================================================================
        // Partida salva (estilo BTD6): volta no começo da onda em que o jogador saiu
        // =====================================================================================
        void TakeSnapshot()
        {
            for (int i = 0; i < MaxUnits; i++)
            {
                _snapUnits[i] = Units[i];
                _snapUpgrades[i] = Upgrades[i];
                _snapSpent[i] = Spent[i];
            }
            for (int h = 0; h < _snapHeroXp.Length; h++) _snapHeroXp[h] = HeroXp[h];
            _snapGold = Gold;
            _snapLives = Lives;
            _snapLivesLost = LivesLost;
            _snapWave = WaveNumber;
            _snapContinues = Continues;
            _snapFreePlay = FreePlay;
            _snapTicks = TickCount;
            _snapValid = true;
        }

        /// <summary>
        /// Preenche o save (aloca: chamar só ao pausar/sair). Durante uma onda, grava a foto do começo dela;
        /// entre ondas, o estado atual. False se a partida já acabou.
        /// </summary>
        public bool CaptureSave(ChronoDefense.Core.SavedMatch save)
        {
            if (save == null || Level == null || Phase == SimPhase.Won || Phase == SimPhase.Lost || Phase == SimPhase.Loading) return false;
            bool snap = Phase == SimPhase.WaveActive && _snapValid;
            save.Level = Level.name;
            save.Difficulty = (int)Rules.Difficulty;
            save.Mode = (int)Rules.Mode;
            save.Wave = snap ? _snapWave : WaveNumber;
            save.Gold = snap ? _snapGold : Gold;
            save.Lives = snap ? _snapLives : Lives;
            save.LivesLost = snap ? _snapLivesLost : LivesLost;
            save.Continues = snap ? _snapContinues : Continues;
            save.FreePlay = snap ? _snapFreePlay : FreePlay;
            save.Ticks = snap ? _snapTicks : TickCount;
            save.Units.Clear();
            for (int i = 0; i < MaxUnits; i++)
            {
                TowerState t = snap ? _snapUnits[i] : Units[i];
                if (t.Active == 0) continue;
                UpgradeState u = snap ? _snapUpgrades[i] : Upgrades[i];
                save.Units.Add(new ChronoDefense.Core.SavedUnit
                {
                    Kind = t.Kind, DefIndex = t.DefIndex, X = t.Pos.x, Z = t.Pos.y,
                    A = u.A, B = u.B, C = u.C, Spent = snap ? _snapSpent[i] : Spent[i], Priority = t.Priority,
                });
            }
            save.HeroXp = new int[HeroXp.Length];
            for (int h = 0; h < HeroXp.Length; h++) save.HeroXp[h] = snap ? _snapHeroXp[h] : HeroXp[h];
            return true;
        }

        /// <summary>Recoloca campeões, heróis, ouro e vidas de um save (logo depois do Load). Avisa a apresentação por eventos.</summary>
        public bool RestoreSave(ChronoDefense.Core.SavedMatch save)
        {
            if (save == null || Level == null || save.Level != Level.name) return false;
            if (save.HeroXp != null)
                for (int h = 0; h < HeroXp.Length && h < save.HeroXp.Length; h++)
                {
                    HeroXp[h] = save.HeroXp[h];
                    HeroLevel[h] = HeroLeveling.LevelForXp(HeroXp[h]);
                }
            if (save.Units != null)
                foreach (ChronoDefense.Core.SavedUnit su in save.Units)
                {
                    var p = new Vector3(su.X, 0f, su.Z);
                    if (su.Kind == UnitKind.Tower)
                    {
                        if (su.DefIndex < 0 || su.DefIndex >= TowerDefs.Length) continue;
                        int spot = AcquireSpot(p);
                        if (spot < 0) continue;
                        var u = new UpgradeState { A = su.A, B = su.B, C = su.C };
                        int slot = PlaceUnit(PedestalXZ(spot), spot, su.DefIndex, UnitKind.Tower, u);
                        if (slot < 0) continue;
                        Spent[slot] = su.Spent;
                        PedestalUnit[spot] = slot;
                        SetPriority(slot, (TargetPriority)su.Priority);
                        Events.Push(GameEventType.TowerBuilt, slot, spot, PedestalXZ(spot), 0);
                    }
                    else if (su.Kind == UnitKind.Hero)
                    {
                        int hero = su.DefIndex;
                        if (hero < 0 || hero >= Loadout.Length || HeroUnit[hero] >= 0) continue;
                        int spot = AcquireSpot(p);
                        if (spot < 0) continue;
                        int slot = PlaceUnit(PedestalXZ(spot), spot, hero, UnitKind.Hero, default);
                        if (slot < 0) continue;
                        PedestalUnit[spot] = slot;
                        HeroUnit[hero] = slot;
                        SetPriority(slot, (TargetPriority)su.Priority);
                        Events.Push(GameEventType.HeroSummoned, hero, spot, PedestalXZ(spot), 0);
                    }
                }
            WaveNumber = math.clamp(save.Wave, 0, FreePlay || save.FreePlay ? int.MaxValue : WaveCount);
            Gold = save.Gold;
            Lives = math.max(1, save.Lives);
            LivesLost = save.LivesLost;
            Continues = save.Continues;
            FreePlay = save.FreePlay;
            TickCount = math.max(0, save.Ticks);
            Phase = WaveNumber > 0 ? SimPhase.Intermission : SimPhase.Building;
            PhaseTimer = FirstWaveDelay;   // tempo para o jogador se situar antes da próxima onda
            _snapValid = false;
            return true;
        }

        // =====================================================================================
        // Poderes de uso único (BTD6 Powers) — zero-GC; o estoque fica na conta (HUD)
        // =====================================================================================
        public float PowerCooldown => math.max(0f, _powerCooldown);

        public bool CanUsePower(PowerId p) =>
            IsPlaying && !Rules.NoPowers && _powerCooldown <= 0f && !(p == PowerId.Palisade && Rules.OneLife);

        public bool UsePower(PowerId p)
        {
            if (!CanUsePower(p)) return false;
            float value = 0f;
            switch (p)
            {
                case PowerId.StoneRain:
                case PowerId.FrostAge:
                    for (int i = 0; i < Creeps.Capacity; i++)
                    {
                        if (Creeps.Active[i] == 0) continue;
                        CreepState c = Creeps.Items[i];
                        if ((c.Flags & CreepFlags.Alive) == 0) continue;
                        if (p == PowerId.StoneRain)
                        {
                            float dmg = Powers.StoneRainDamage * EraPower * (c.IsBoss != 0 ? Powers.StoneRainBossMul : 1f);
                            DamageCalculator.ApplyDamage(ref c, DamageCalculator.AgainstCreep(c, dmg, (byte)DamageType.True, false, 0f));
                            c.HitFlash = 1f;
                        }
                        else DamageCalculator.ApplySlow(ref c, Powers.FrostSlow, Powers.FrostDuration);
                        Creeps.Items[i] = c;
                        value += 1f;
                    }
                    break;
                case PowerId.Bonfire:
                    int gold = Powers.BonfireGold(WaveNumber);
                    Gold += gold;
                    value = gold;
                    break;
                case PowerId.WarDrums:
                    for (int i = 0; i < MaxUnits; i++)
                    {
                        TowerState t = Units[i];
                        if (t.Active == 0) continue;
                        t.AttackSpeedTimer = math.max(t.AttackSpeedTimer, Powers.DrumsDuration);
                        t.AttackSpeedBonus = math.max(t.AttackSpeedBonus, Powers.DrumsBonus);
                        Units[i] = t;
                        value += 1f;
                    }
                    break;
                case PowerId.Palisade:
                    Lives += Powers.PalisadeLives;
                    value = Powers.PalisadeLives;
                    break;
            }
            _powerCooldown = Powers.Cooldown;
            Events.Push(GameEventType.PowerUsed, (int)p, 0, _corePos, value);
            return true;
        }

        public float HeroSkillCooldownMax(int hero) => Loadout[hero].Skill != null ? Loadout[hero].Skill.Cooldown : 0f;

        public bool CanCastHeroSkill(int hero) =>
            IsPlaying && hero >= 0 && hero < Loadout.Length && HeroUnit[hero] >= 0
            && HeroCooldown[hero] <= 0f && Loadout[hero].Skill != null;

        /// <summary>SkillSystem do MVP: interpreta o array de SkillEffect (GDD §10.3).</summary>
        public bool CastHeroSkill(int hero, float2 point)
        {
            if (!CanCastHeroSkill(hero)) return false;
            SkillDataSO s = Loadout[hero].Skill;
            _castMark = (byte)(hero < 8 ? 1 << hero : 0);
            float levelMul = HeroLeveling.SkillFactor(HeroLevel[hero]);
            SkillMilestones(hero, out float msPower, out float msCooldown);
            levelMul *= msPower;
            if (s.Targeting == SkillTargeting.Self || s.Targeting == SkillTargeting.Global)
                point = Units[HeroUnit[hero]].Pos;
            float radius = s.Targeting == SkillTargeting.Global ? 1000f : s.Radius;

            float crowd = 0f;
            for (int i = 0; i < s.Effects.Length; i++)
                if (s.Effects[i].Type == EffectType.CrowdBonus) crowd = s.Effects[i].Magnitude;

            for (int i = 0; i < s.Effects.Length; i++)
            {
                SkillEffect fx = s.Effects[i];
                if (fx.Type == EffectType.DoT && s.Duration > 0f)
                {
                    OpenZone(point, radius, s.Duration, fx.Magnitude * EraPower * levelMul, (byte)fx.DamageType, crowd, _castMark);
                    continue;
                }
                if (fx.Type == EffectType.AttackSpeedBuff)
                {
                    // Jehanne: campeões no raio atacam mais rápido por Duration s (mesmo mecanismo dos Tambores de Guerra)
                    float rr = radius * radius;
                    for (int u = 0; u < MaxUnits; u++)
                    {
                        TowerState t = Units[u];
                        if (t.Active == 0 || t.Kind != UnitKind.Tower || math.distancesq(t.Pos, point) > rr) continue;
                        t.AttackSpeedTimer = math.max(t.AttackSpeedTimer, fx.Duration);
                        t.AttackSpeedBonus = math.max(t.AttackSpeedBonus, fx.Magnitude);
                        Units[u] = t;
                    }
                    continue;
                }
                if (fx.Type == EffectType.CritBuff)
                {
                    // Turing: todos os campeões e heróis acertam crítico por Duration s
                    for (int u = 0; u < MaxUnits; u++)
                    {
                        TowerState t = Units[u];
                        if (t.Active == 0) continue;
                        t.CritTimer = math.max(t.CritTimer, fx.Duration);
                        Units[u] = t;
                    }
                    continue;
                }
                if (fx.Type == EffectType.CoreShield)
                {
                    // Marx: escudo do Núcleo = vidas extras que podem passar das vidas iniciais (até +Magnitude)
                    if (!InfiniteLives) Lives = math.max(Lives, math.min(Lives + (int)fx.Magnitude, StartLives + (int)fx.Magnitude));
                    continue;
                }
                if (fx.Type == EffectType.HealCore)
                {
                    // Yeshua: devolve vidas ao Núcleo (sem passar do que a partida começou, se já estiver acima disso)
                    if (!InfiniteLives) Lives = math.max(Lives, math.min(Lives + (int)fx.Magnitude, math.max(StartLives, Lives)));
                    continue;
                }
                ApplyInstantEffect(fx, point, fx.WholeMap != 0 ? 1000f : radius, levelMul);
            }
            _castMark = 0;
            HeroCooldown[hero] = s.Cooldown * msCooldown;
            Events.Push(GameEventType.SkillCast, hero, s.Id, point, radius);
            return true;
        }

        void OpenZone(float2 center, float radius, float duration, float dps, byte type, float crowdPerEnemy, byte heroMark = 0)
        {
            for (int z = 0; z < MaxZones; z++)
            {
                if (Zones[z].Active != 0) continue;
                Zones[z] = new SkillZone
                {
                    Center = center, Radius = radius, Timer = duration, Duration = duration, Dps = dps, DamageType = type,
                    CrowdBonusPerEnemy = crowdPerEnemy, CrowdBonusMax = CrowdBonusCap, Active = 1, HeroMark = heroMark,
                };
                return;
            }
        }

        /// <summary>Marca em _pickScratch os N inimigos do raio mais perto do Núcleo (menor Progress). Devolve quantos.</summary>
        int PickLeading(in SkillEffect fx, float2 center, float r2)
        {
            int want = math.min(fx.MaxTargets, MaxPickedTargets), got = 0;
            for (int i = 0; i < Creeps.Capacity; i++)
            {
                if (Creeps.Active[i] == 0) continue;
                CreepState c = Creeps.Items[i];
                if ((c.Flags & CreepFlags.Alive) == 0 || math.distancesq(c.Pos, center) > r2) continue;
                if (fx.RequiresTraits != EnemyTraits.None && (c.Traits & (uint)fx.RequiresTraits) == 0) continue;
                if (got < want) { _pickScratch[got++] = i; continue; }
                int worst = 0;   // troca o menos adiantado da lista, se este estiver mais adiantado
                for (int k = 1; k < got; k++)
                    if (Creeps.Items[_pickScratch[k]].Progress > Creeps.Items[_pickScratch[worst]].Progress) worst = k;
                if (c.Progress < Creeps.Items[_pickScratch[worst]].Progress) _pickScratch[worst] = i;
            }
            return got;
        }

        float2 _pullCenter;   // centro do puxão do Newton (ApplyEffectTo)
        byte _castMark;       // herói lançando a habilidade agora (XP de participação nos efeitos instantâneos)

        void ApplyInstantEffect(in SkillEffect fx, float2 center, float radius, float damageMul = 1f)
        {
            _pullCenter = center;
            float r2 = radius * radius;
            if (fx.MaxTargets > 0)
            {
                int n = PickLeading(fx, center, r2);
                for (int k = 0; k < n; k++) ApplyEffectTo(fx, _pickScratch[k], damageMul);
                return;
            }
            for (int i = 0; i < Creeps.Capacity; i++)
            {
                if (Creeps.Active[i] == 0) continue;
                CreepState c = Creeps.Items[i];
                if ((c.Flags & CreepFlags.Alive) == 0 || math.distancesq(c.Pos, center) > r2) continue;
                if (fx.RequiresTraits != EnemyTraits.None && (c.Traits & (uint)fx.RequiresTraits) == 0) continue;
                ApplyEffectTo(fx, i, damageMul);
            }
        }

        /// <summary>Um efeito instantâneo num inimigo (já filtrado por raio e traços).</summary>
        void ApplyEffectTo(in SkillEffect fx, int i, float damageMul)
        {
            {
                CreepState c = Creeps.Items[i];
                float bossMul = c.IsBoss != 0 ? fx.BossMultiplier : 1f;
                switch (fx.Type)
                {
                    case EffectType.Damage:
                        DamageCalculator.ApplyDamage(ref c, DamageCalculator.AgainstCreep(c, fx.Magnitude * EraPower * damageMul, (byte)fx.DamageType, false, 0f));
                        break;
                    case EffectType.Slow: DamageCalculator.ApplySlow(ref c, fx.Magnitude * bossMul, fx.Duration); break;
                    case EffectType.Stun: DamageCalculator.ApplyStun(ref c, fx.Duration); break;
                    case EffectType.Knockback: c.PendingKnockback += fx.Magnitude * bossMul; break;
                    case EffectType.Vulnerability: c.Vuln = math.max(c.Vuln, fx.Magnitude); c.VulnTimer = math.max(c.VulnTimer, fx.Duration); break;
                    case EffectType.Shred:
                        if (fx.DamageType != DamageType.Magical) c.ShredArmor = math.max(c.ShredArmor, fx.Magnitude);
                        if (fx.DamageType != DamageType.Physical) c.ShredMagic = math.max(c.ShredMagic, fx.Magnitude);
                        c.ShredTimer = math.max(c.ShredTimer, fx.Duration);
                        break;
                    case EffectType.RemoveShield: c.Shield = 0f; break;
                    case EffectType.Confuse:
                        // Trino Socrático: param a marcha e brigam entre si (dano verdadeiro leve); chefes só ficam lentos
                        if (c.IsBoss != 0) DamageCalculator.ApplySlow(ref c, 0.5f, fx.Duration);
                        else
                        {
                            DamageCalculator.ApplyStun(ref c, fx.Duration);
                            if (fx.Magnitude > 0f && c.DotTimer <= 0f)
                            { c.DotDps = fx.Magnitude * EraPower * damageMul; c.DotTimer = fx.Duration; c.DotType = (byte)DamageType.True; }
                        }
                        break;
                    case EffectType.Knockup:
                        DamageCalculator.ApplyStun(ref c, fx.Duration);   // no ar: não anda (chefe: metade, regra de CC)
                        break;
                    case EffectType.Pull:
                    {
                        // Newton: puxa para o centro em passos de 0,5 m, só por onde dá para andar (chefe: metade)
                        float left = fx.Magnitude * bossMul;
                        for (int k = 0; k < 24 && left > 1e-3f; k++)
                        {
                            float2 to = _pullCenter - c.BasePos;
                            float d = math.length(to);
                            if (d < 0.3f) break;
                            float step = math.min(0.5f, math.min(left, d));
                            float2 next = c.BasePos + to / d * step;
                            if ((c.Traits & (uint)EnemyTraits.Flying) == 0 && !Flow.View.IsWalkable(next)) break;
                            c.BasePos = next;
                            left -= step;
                        }
                        c.Pos = c.BasePos;
                        break;
                    }
                    case EffectType.MassDamage:
                        DamageCalculator.ApplyDamage(ref c, DamageCalculator.AgainstCreep(c,
                            fx.Magnitude * EraPower * damageMul * math.clamp(c.Mass / 30f, 0.3f, 5f), (byte)fx.DamageType, false, 0f));
                        break;
                    case EffectType.HpDrain:
                        DamageCalculator.ApplyDamage(ref c, c.Hp * (c.IsBoss != 0 ? fx.BossMultiplier : fx.Magnitude));
                        break;
                    case EffectType.DoT:
                        // DoT "no corpo" (sem zona): sangramento do Temüjin, erosão do Al-Mu'allim
                        if (fx.Magnitude * EraPower * damageMul >= c.DotDps || c.DotTimer <= 0f)
                        { c.DotDps = fx.Magnitude * EraPower * damageMul * bossMul; c.DotTimer = fx.Duration; c.DotType = (byte)fx.DamageType; }
                        break;
                    case EffectType.Execute:
                        // Julius (tropas leves) e Yeshua (mortos-vivos/sombras): somem na hora; chefe perde Magnitude da vida máxima
                        DamageCalculator.ApplyDamage(ref c, c.IsBoss != 0 ? fx.Magnitude * c.MaxHp : c.Hp + c.Shield + 1f);
                        break;
                }
                c.HeroHits |= _castMark;
                Creeps.Items[i] = c;
            }
        }

        public void Dispose()
        {
            Creeps.Dispose();
            Projectiles.Dispose();
            if (Units.IsCreated) Units.Dispose();
            if (Zones.IsCreated) Zones.Dispose();
            Grid.Dispose();
            if (_hashScratch.IsCreated) _hashScratch.Dispose();
            if (_queryScratch.IsCreated) _queryScratch.Dispose();
            if (_impacts.IsCreated) _impacts.Dispose();
            if (_impactCount.IsCreated) _impactCount.Dispose();
            Flow?.Dispose();
            Flow = null;
        }
    }
}

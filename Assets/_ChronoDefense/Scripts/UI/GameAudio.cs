// Áudio do jogo (Bloco 4, 03/12): efeitos com pool de AudioSources e duas músicas (menu/partida) com troca suave.
// Clipes em Resources/Audio/ (gerados por Tools/gen_audio.py; trocar por áudio profissional com o mesmo nome —
// replica/AUDIO_PEDIDOS.md). Volumes vêm das Configurações (ProfileData.Music / Sfx).
// Zero-GC no combate: clipes e fontes criados uma vez; tocar = escolher uma fonte do anel e chamar Play().
// Cada som tem intervalo mínimo (150 inimigos morrendo juntos não viram 150 sons) e variação de tom.
// Também concentra o "suco" ligado aos eventos da simulação: tremor de câmera no impacto da pedra e vibração.
using ChronoDefense.Core;
using ChronoDefense.Data;
using ChronoDefense.Systems;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronoDefense.UI
{
    public enum Sfx : byte
    {
        Click, ThrowSpear, ThrowStone, ImpactStone, ImpactOrb, EnemyDeath, Coin, Build, Upgrade, Sell,
        WaveStart, Boss, Leak, Victory, Defeat, Skill, LevelUp, Power,
        HeroSlash, HeroMagic, HeroArrow, HeroGun, HeroCannon,   // ataque básico dos heróis (HeroAttacks, 07/12)
    }

    public sealed class GameAudio : MonoBehaviour
    {
        const int Voices = 12;
        const float MusicFadeSeconds = 1.2f;
        public const string Folder = "Audio/";
        public const string MenuMusic = "MUS_Menu", MatchMusic = "MUS_Match";

        // Mesma ordem do enum Sfx
        static readonly string[] Files =
        {
            "SFX_Click", "SFX_ThrowSpear", "SFX_ThrowStone", "SFX_ImpactStone", "SFX_ImpactOrb", "SFX_EnemyDeath", "SFX_Coin",
            "SFX_Build", "SFX_Upgrade", "SFX_Sell", "SFX_WaveStart", "SFX_Boss", "SFX_Leak", "SFX_Victory", "SFX_Defeat",
            "SFX_Skill", "SFX_LevelUp", "SFX_Power",
            "SFX_HeroSlash", "SFX_HeroMagic", "SFX_HeroArrow", "SFX_HeroGun", "SFX_HeroCannon",
        };
        static readonly float[] BaseVolume =   { 0.55f, 0.35f, 0.45f, 0.8f, 0.6f, 0.35f, 0.6f, 0.75f, 0.8f, 0.7f, 0.7f, 1f, 0.8f, 0.9f, 0.9f, 0.85f, 0.8f, 0.9f, 0.5f, 0.45f, 0.4f, 0.5f, 0.6f };
        static readonly float[] MinInterval =  { 0.05f, 0.06f, 0.08f, 0.09f, 0.07f, 0.05f, 0.1f, 0.1f, 0.1f, 0.1f, 0.5f, 1f, 0.35f, 1f, 1f, 0.3f, 0.3f, 0.3f, 0.08f, 0.1f, 0.06f, 0.1f, 0.2f };
        static readonly float[] PitchJitter =  { 0.04f, 0.12f, 0.1f, 0.08f, 0.1f, 0.15f, 0.04f, 0.04f, 0f, 0f, 0f, 0.03f, 0.05f, 0f, 0f, 0.05f, 0f, 0.05f, 0.12f, 0.08f, 0.1f, 0.08f, 0.05f };

        static GameAudio _instance;
        static bool _quitting;
        static float _lastVibrate = -10f;

        AudioClip[] _clips;
        readonly float[] _lastPlayed = new float[Files.Length];
        AudioSource[] _voices;
        int _nextVoice;
        AudioSource _musicA, _musicB;   // A = tocando, B = saindo (troca suave)
        float _fade = 1f, _duck = 1f, _duckTimer;
        string _currentMusic;
        AudioListener _ownListener;

        static GameAudio Instance
        {
            get
            {
                if (_instance == null && !_quitting)
                {
                    var go = new GameObject("GameAudio");
                    DontDestroyOnLoad(go);
                    _instance = go.AddComponent<GameAudio>();
                }
                return _instance;
            }
        }

        static float SfxVolume => Mathf.Clamp01(PlayerProfile.Data.Sfx);
        static float MusicVolume => Mathf.Clamp01(PlayerProfile.Data.Music);

        void Awake()
        {
            Application.quitting += () => _quitting = true;
            AudioListener.volume = 1f;   // antes o volume de efeitos mexia no AudioListener inteiro (inclusive música)
            _clips = new AudioClip[Files.Length];
            for (int i = 0; i < Files.Length; i++)
            {
                _clips[i] = Resources.Load<AudioClip>(Folder + Files[i]);
                _lastPlayed[i] = -10f;
            }
            _voices = new AudioSource[Voices];
            for (int i = 0; i < Voices; i++) _voices[i] = NewSource(false);
            _musicA = NewSource(true);
            _musicB = NewSource(true);
            SceneManager.sceneLoaded += (s, m) => EnsureListener();
            EnsureListener();
        }

        AudioSource NewSource(bool music)
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = music;
            s.spatialBlend = 0f;   // tudo 2D: a câmera de cima não precisa de áudio posicional
            s.priority = music ? 0 : 128;
            return s;
        }

        /// <summary>Sem AudioListener na cena nada toca; com dois, o Unity reclama. Mantém exatamente um.</summary>
        void EnsureListener()
        {
            AudioListener[] all = FindObjectsByType<AudioListener>();
            int others = 0;
            for (int i = 0; i < all.Length; i++) if (all[i] != _ownListener && all[i].isActiveAndEnabled) others++;
            if (others == 0 && _ownListener == null) _ownListener = gameObject.AddComponent<AudioListener>();
            else if (others > 0 && _ownListener != null) { Destroy(_ownListener); _ownListener = null; }
        }

        // ------------------------------------------------------------------ API

        public static void Play(Sfx id, float volume = 1f)
        {
            GameAudio a = Instance;
            if (a != null) a.PlayInternal(id, volume);
        }

        /// <summary>Clique de botão (ligado nos construtores de botão das telas).</summary>
        public static void Click() => Play(Sfx.Click);

        /// <summary>Menu = música calma; partida = tambores. Troca suave se já estiver tocando outra.</summary>
        public static void PlayMusic(bool match)
        {
            GameAudio a = Instance;
            if (a != null) a.SwitchMusic(match ? MatchMusic : MenuMusic);
        }

        /// <summary>Chamado pelo GameBootstrap quando a fase termina de carregar.</summary>
        public static void OnMatchLoaded(Camera cam)
        {
            PlayMusic(true);
            CameraShake.Attach(cam);
        }

        /// <summary>Vibração curta do celular (opção nas Configurações). No máximo uma a cada 0,8 s.</summary>
        public static void Vibrate()
        {
            if (!PlayerProfile.Data.Vibration) return;
            float now = Time.unscaledTime;
            if (now - _lastVibrate < 0.8f) return;
            _lastVibrate = now;
#if UNITY_ANDROID || UNITY_IOS
            if (!Application.isEditor) Handheld.Vibrate();
#endif
        }

        /// <summary>Sons e "suco" dos eventos da simulação (GameBootstrap.ConsumeEvents). Zero-GC.</summary>
        public static void OnGameEvent(in GameEvent e)
        {
            switch (e.Type)
            {
                case GameEventType.Kill: Play(Sfx.EnemyDeath); break;
                case GameEventType.TowerBuilt:
                case GameEventType.HeroSummoned: Play(Sfx.Build); break;
                case GameEventType.TowerUpgraded: Play(Sfx.Upgrade); break;
                case GameEventType.TowerSold: Play(Sfx.Sell); break;
                case GameEventType.WaveStarted: Play(Sfx.WaveStart); break;
                case GameEventType.WaveCleared: Play(Sfx.Coin); break;
                case GameEventType.BossSpawned: Play(Sfx.Boss); CameraShake.Kick(0.6f); Vibrate(); break;
                case GameEventType.Leak: Play(Sfx.Leak); Vibrate(); break;
                case GameEventType.SkillCast: Play(Sfx.Skill); break;
                case GameEventType.HeroLevelUp: Play(Sfx.LevelUp); break;
                case GameEventType.PowerUsed: Play(Sfx.Power); break;
                case GameEventType.Victory: Play(Sfx.Victory); Duck(3f); break;
                case GameEventType.Defeat: Play(Sfx.Defeat); Duck(3f); Vibrate(); break;
                case GameEventType.ProjectileImpact:
                    bool stone = e.A == (int)TowerArchetype.Launcher;   // área de outros campeões não treme a câmera (QA 03/12)
                    Play(stone ? Sfx.ImpactStone : Sfx.ImpactOrb);
                    if (stone) CameraShake.Kick(0.25f);   // tremor leve e curto (Bloco 4)
                    break;
            }
        }

        /// <summary>Arremesso de um campeão (TowerPlacer, quando a recarga reinicia).</summary>
        public static void PlayThrow(byte archetype) =>
            Play(archetype == (byte)TowerArchetype.Launcher ? Sfx.ThrowStone : Sfx.ThrowSpear);

        /// <summary>Ataque básico de um herói: o som segue o estilo dele (HeroAttacks: corte, magia, flecha…).</summary>
        public static void PlayHeroAttack(int heroId)
        {
            switch (HeroAttacks.Style(heroId))
            {
                case HeroAttackStyle.Melee: Play(Sfx.HeroSlash); break;
                case HeroAttackStyle.Magic: Play(Sfx.HeroMagic); break;
                case HeroAttackStyle.Arrow: Play(Sfx.HeroArrow); break;
                case HeroAttackStyle.Gun: Play(Sfx.HeroGun); break;
                case HeroAttackStyle.Cannon: Play(Sfx.HeroCannon); break;
                default: Play(Sfx.ThrowSpear); break;
            }
        }

        /// <summary>Abaixa a música por alguns segundos (vitória/derrota).</summary>
        public static void Duck(float seconds)
        {
            GameAudio a = Instance;
            if (a == null) return;
            a._duckTimer = seconds;
        }

        // ------------------------------------------------------------------ interno

        void PlayInternal(Sfx id, float volume)
        {
            int i = (int)id;
            if (i < 0 || i >= _clips.Length) return;
            AudioClip clip = _clips[i];
            if (clip == null) return;
            float now = Time.unscaledTime;
            if (now - _lastPlayed[i] < MinInterval[i]) return;
            float v = BaseVolume[i] * volume * SfxVolume;
            if (v <= 0.001f) return;
            _lastPlayed[i] = now;
            AudioSource s = _voices[_nextVoice];
            _nextVoice = (_nextVoice + 1) % Voices;
            s.clip = clip;
            s.volume = v;
            float j = PitchJitter[i];
            s.pitch = j > 0f ? 1f + Random.Range(-j, j) : 1f;
            s.Play();
        }

        void SwitchMusic(string name)
        {
            if (_currentMusic == name) return;
            AudioClip clip = Resources.Load<AudioClip>(Folder + name);
            _currentMusic = name;
            if (clip == null) return;
            // a que tocava vira a que sai
            AudioSource old = _musicA;
            _musicA = _musicB;
            _musicB = old;
            _musicA.clip = clip;
            _musicA.volume = 0f;
            _musicA.Play();
            _fade = 0f;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (_fade < 1f) _fade = Mathf.Min(1f, _fade + dt / MusicFadeSeconds);
            if (_duckTimer > 0f) _duckTimer -= dt;
            float duckTarget = _duckTimer > 0f ? 0.3f : 1f;
            _duck = Mathf.MoveTowards(_duck, duckTarget, dt * 1.5f);
            float music = MusicVolume * 0.6f * _duck;
            _musicA.volume = music * _fade;
            if (_musicB.isPlaying)
            {
                _musicB.volume = music * (1f - _fade);
                if (_fade >= 1f) _musicB.Stop();
            }
        }
    }
}

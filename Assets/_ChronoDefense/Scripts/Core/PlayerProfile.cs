// Progresso da conta salvo no aparelho (GDD §1.1 "ouro de conta, XP de conta"; §13 economia; estudo do menu do BTD6).
// Ouro do Tempo = ouro de conta (ganho jogando); Gemas = moeda de cosméticos (§13.1: nada de poder à venda).
// Um JSON em PlayerPrefs ("ChronoDefense.Profile.v1"). Só é lido/gravado no menu e no fim da partida: fora do hot loop.
using System;
using System.Collections.Generic;
using ChronoDefense.Data;
using UnityEngine;

namespace ChronoDefense.Core
{
    [Serializable]
    public sealed class ProfileData
    {
        public int Version = 1;
        public int Gold;                 // Ouro do Tempo
        public int Gems;                 // Gemas (cosméticos)
        public int Xp;                   // XP dentro do nível atual
        public int Level = 1;            // nível da conta
        public long LastChestDay = -1;   // dia (UTC, desde 1970) do último baú aberto
        public int ChestsOpened;
        public int BossWins;
        public int Wins;
        public int SelectedHero = 1;     // Krog
        public float Music = 0.8f;
        public float Sfx = 1f;
        public int Quality = -1;         // -1 = automático (o que o URP escolheu)
        public List<string> WonLevels = new List<string>();
        public List<string> ClaimedAchievements = new List<string>();
        public List<int> UnlockedHeroes = new List<int>();
        public List<string> OwnedItems = new List<string>();
        public long PassUntilDay;        // último dia (DayIndex UTC) com o passe ativo; 0 = nunca teve
        public List<StarEntry> Stars = new List<StarEntry>();
        public List<string> Medals = new List<string>();   // "fase|dificuldade|modo" (BTD6: uma medalha por combinação)
        public List<string> Knowledge = new List<string>(); // nós do Saber Ancestral comprados
        public string LastDailyDone = "";                   // dia (aaaammdd) do último Desafio do Dia vencido
        public int[] PowerStock = new int[0];               // poderes de uso único, índice = PowerId
        public bool PowersSeeded;                           // presente de boas-vindas: 1 de cada
        public List<StarEntry> BestTimes = new List<StarEntry>();   // recorde por fase em segundos (Stars = s)
        public List<string> QuestsDone = new List<string>();        // missões com história cumpridas
        public string OdysseyDoneWeek = "";                         // semana (aaaa-Wss) da última Odisseia completa
        public bool TutorialSeen;                                   // tutorial da Fase 1 já visto ou pulado (03/12)
        public bool Vibration = true;                               // vibrar no vazamento, chefe e derrota (03/12)
        public bool GoldNumbers;                                    // números de ouro sobre os inimigos (03/12)
    }

    [Serializable]
    public struct StarEntry
    {
        public string Level;
        public int Stars;
    }

    /// <summary>Resultado de uma partida, para o painel de fim.</summary>
    public struct MatchReward
    {
        public int Gold;
        public int Xp;
        public int LevelsGained;
        public int LevelUpGold;
        public bool FirstWin;
        public int HeroUnlocked;        // 0 = nenhum
        public bool NewMedal;           // primeira vitória nesta dificuldade e modo
    }

    public static class PlayerProfile
    {
        public const string Key = "ChronoDefense.Profile.v1";
        static ProfileData _data;
        static bool _memoryOnly;   // testes: não grava no PlayerPrefs

        /// <summary>Avisado quando ouro, gemas, nível ou desbloqueios mudam (menu atualiza a barra).</summary>
        public static event Action Changed;

        public static ProfileData Data
        {
            get
            {
                if (_data == null) Load();
                return _data;
            }
        }

        public static void Load()
        {
            _memoryOnly = false;
            _data = null;
            string json = PlayerPrefs.GetString(Key, "");
            if (!string.IsNullOrEmpty(json))
            {
                try { _data = JsonUtility.FromJson<ProfileData>(json); }
                catch (Exception e) { Debug.LogWarning("[Perfil] Save inválido, começando do zero: " + e.Message); }
            }
            if (_data == null) _data = new ProfileData();
            Normalize(_data);
        }

        static void Normalize(ProfileData d)
        {
            if (d.WonLevels == null) d.WonLevels = new List<string>();
            if (d.ClaimedAchievements == null) d.ClaimedAchievements = new List<string>();
            if (d.UnlockedHeroes == null) d.UnlockedHeroes = new List<int>();
            if (d.OwnedItems == null) d.OwnedItems = new List<string>();
            if (d.Stars == null) d.Stars = new List<StarEntry>();
            if (d.Medals == null) d.Medals = new List<string>();
            if (d.Knowledge == null) d.Knowledge = new List<string>();
            if (d.LastDailyDone == null) d.LastDailyDone = "";
            if (d.BestTimes == null) d.BestTimes = new List<StarEntry>();
            if (d.QuestsDone == null) d.QuestsDone = new List<string>();
            if (d.OdysseyDoneWeek == null) d.OdysseyDoneWeek = "";
            if (d.PowerStock == null || d.PowerStock.Length < Powers.Count) Array.Resize(ref d.PowerStock, Powers.Count);
            if (!d.PowersSeeded)
            {
                for (int i = 0; i < Powers.Count; i++) d.PowerStock[i] += 1;
                d.PowersSeeded = true;
            }
            if (d.Level < 1) d.Level = 1;
        }

        public static void Save()
        {
            if (!_memoryOnly)
            {
                PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
                PlayerPrefs.Save();
            }
            Changed?.Invoke();
        }

        /// <summary>Apaga todo o progresso da conta e as estrelas das fases (Configurações ▸ Apagar progresso).</summary>
        public static void ResetAll()
        {
            foreach (StarEntry s in Data.Stars) PlayerPrefs.DeleteKey(GameSession.StarsKeyPrefix + s.Level);
            PlayerPrefs.DeleteKey(Key);
            MatchSave.Clear();          // a partida salva era do perfil apagado (QA 03/12)
            _data = new ProfileData();
            Normalize(_data);           // sem isso o estoque de poderes ficava vazio e a partida travava (QA 03/12, S1)
            Save();
        }

        /// <summary>Só para testes: troca o perfil em memória sem tocar no PlayerPrefs.</summary>
        public static void UseForTests(ProfileData data)
        {
            _memoryOnly = data != null;
            _data = data ?? new ProfileData();
            Normalize(_data);
        }

        // ------------------------------------------------------------------ moedas
        public static bool TrySpendGold(int amount)
        {
            if (amount < 0 || Data.Gold < amount) return false;
            Data.Gold -= amount;
            return true;
        }

        public static bool TrySpendGems(int amount)
        {
            if (amount < 0 || Data.Gems < amount) return false;
            Data.Gems -= amount;
            return true;
        }

        /// <summary>Soma XP e sobe de nível quantas vezes couber; cada nível dá ouro. Devolve os níveis ganhos.</summary>
        public static int AddXp(int xp, out int levelUpGold)
        {
            levelUpGold = 0;
            int gained = 0;
            Data.Xp += Mathf.Max(0, xp);
            while (Data.Xp >= ProgressionRules.XpToNext(Data.Level))
            {
                Data.Xp -= ProgressionRules.XpToNext(Data.Level);
                Data.Level++;
                gained++;
                levelUpGold += ProgressionRules.LevelUpGold;
            }
            Data.Gold += levelUpGold;
            return gained;
        }

        // ------------------------------------------------------------------ fases
        public static int StarsOf(string levelName)
        {
            foreach (StarEntry s in Data.Stars) if (s.Level == levelName) return s.Stars;
            return 0;
        }

        public static int TotalStars()
        {
            int sum = 0;
            foreach (StarEntry s in Data.Stars) sum += s.Stars;
            return sum;
        }

        static void SetBestStars(string levelName, int stars)
        {
            for (int i = 0; i < Data.Stars.Count; i++)
            {
                if (Data.Stars[i].Level != levelName) continue;
                if (stars > Data.Stars[i].Stars) Data.Stars[i] = new StarEntry { Level = levelName, Stars = stars };
                return;
            }
            Data.Stars.Add(new StarEntry { Level = levelName, Stars = stars });
        }

        /// <summary>
        /// Fim de partida: prêmio em Ouro do Tempo e XP (GDD §1.1), melhor estrela, contadores e resgate de herói
        /// (Bíblia §2.3: vencer o chefe da fase N liberta o herói da tabela). Grava o perfil.
        /// </summary>
        public static MatchReward RecordResult(LevelDataSO level, bool won, int stars) =>
            RecordResult(level, won, stars, MatchRules.Default);

        /// <summary>
        /// Igual, com dificuldade e modo (BTD6): a vitória dá a medalha da combinação; o prêmio cheio vem na primeira
        /// medalha de cada combinação (repetir paga 25%) e é multiplicado pelo fator da dificuldade/modo.
        /// </summary>
        public static MatchReward RecordResult(LevelDataSO level, bool won, int stars, MatchRules rules)
        {
            var r = new MatchReward();
            if (level == null) return r;
            string id = level.name;
            if (won)
            {
                r.FirstWin = !Data.WonLevels.Contains(id);
                if (r.FirstWin) Data.WonLevels.Add(id);
                string medal = MedalKey(id, rules.Difficulty, rules.Mode);
                r.NewMedal = !rules.Special && !Data.Medals.Contains(medal);   // missões e odisseias têm prêmio próprio
                if (r.NewMedal) Data.Medals.Add(medal);
                SetBestStars(id, Mathf.Clamp(stars, 0, 3));
                Data.Wins++;
                if (level.IsBossLevel) Data.BossWins++;
                float pass = !rules.Special && PassActive(DateTime.UtcNow) ? 1f + StoreRules.PassRewardBonus(rules.Difficulty) : 1f;
                r.Gold = Mathf.RoundToInt(ProgressionRules.VictoryGold(level, stars, r.NewMedal) * rules.RewardFactor * pass);
                r.Xp = Mathf.RoundToInt(ProgressionRules.VictoryXp(level, stars, r.NewMedal) * rules.RewardFactor * pass);
                int hero = HeroRoster.RescuedAt(level.GlobalIndex);
                if (hero > 0 && !Data.UnlockedHeroes.Contains(hero))
                {
                    Data.UnlockedHeroes.Add(hero);
                    r.HeroUnlocked = hero;
                }
            }
            else
            {
                r.Xp = ProgressionRules.DefeatXp(level);
            }
            Data.Gold += r.Gold;
            r.LevelsGained = AddXp(r.Xp, out r.LevelUpGold);
            Save();
            return r;
        }

        // ------------------------------------------------------------------ medalhas (dificuldade × modo)
        public static string MedalKey(string levelName, Difficulty d, GameMode m) => levelName + "|" + (int)d + "|" + (int)m;

        public static bool HasMedal(string levelName, Difficulty d, GameMode m) => Data.Medals.Contains(MedalKey(levelName, d, m));

        /// <summary>Medalhas da fase (de 0 até o total de combinações, 11).</summary>
        public static int MedalCount(string levelName)
        {
            int n = 0;
            string prefix = levelName + "|";
            foreach (string k in Data.Medals) if (k.StartsWith(prefix, StringComparison.Ordinal)) n++;
            return n;
        }

        /// <summary>
        /// BTD6: o Padrão de Fácil, Médio e Difícil está sempre aberto; os outros modos abrem ao vencer o Padrão da
        /// mesma dificuldade; o Impossível abre ao vencer o Difícil · Padrão.
        /// </summary>
        public static bool IsModeUnlocked(string levelName, Difficulty d, GameMode m)
        {
            if (m == GameMode.Standard)
                return d != Difficulty.Impossible || HasMedal(levelName, Difficulty.Hard, GameMode.Standard);
            return HasMedal(levelName, d, GameMode.Standard);
        }

        /// <summary>Cobra o Continuar da partida em Ouro do Tempo. False (sem cobrar) se não houver ouro.</summary>
        public static bool TryPayContinue(int continuesUsed)
        {
            if (!TrySpendGold(ProgressionRules.ContinueCost(continuesUsed))) return false;
            Save();
            return true;
        }

        // ------------------------------------------------------------------ Saber Ancestral (melhorias permanentes)
        public static bool HasKnowledge(string id) => Data.Knowledge.Contains(id);

        public static int KnowledgeSpent()
        {
            int n = 0;
            foreach (string id in Data.Knowledge)
            {
                KnowledgeNode node = KnowledgeTree.Find(id);
                if (node != null) n += node.Cost;
            }
            return n;
        }

        public static int KnowledgePoints() => Mathf.Max(0, KnowledgeTree.PointsEarned(Data.Level) - KnowledgeSpent());

        public static bool CanBuyKnowledge(KnowledgeNode n) =>
            n != null && !HasKnowledge(n.Id) && KnowledgePoints() >= n.Cost
            && (string.IsNullOrEmpty(n.Requires) || HasKnowledge(n.Requires));

        public static bool TryBuyKnowledge(KnowledgeNode n)
        {
            if (!CanBuyKnowledge(n)) return false;
            Data.Knowledge.Add(n.Id);
            Save();
            return true;
        }

        /// <summary>Devolve todos os pontos (de graça, como o respec do BTD6 depois do primeiro).</summary>
        public static void ResetKnowledge()
        {
            Data.Knowledge.Clear();
            Save();
        }

        public static KnowledgeBonuses CurrentKnowledge() => KnowledgeTree.Compute(Data.Knowledge);

        // ------------------------------------------------------------------ Poderes de uso único
        public static int PowerCount(PowerId p) => Data.PowerStock[(int)p];

        /// <summary>Só muda a memória (sem gravar): usado pelo HUD no combate; gravar no fim com Save().</summary>
        public static void SetPowerCount(PowerId p, int count) => Data.PowerStock[(int)p] = Mathf.Max(0, count);

        public static bool TryBuyPower(PowerId p)
        {
            if (!TrySpendGold(Powers.Price(p))) return false;
            Data.PowerStock[(int)p]++;
            Save();
            return true;
        }

        // ------------------------------------------------------------------ recorde de tempo (corrida)
        public static float BestTime(string levelName)
        {
            foreach (StarEntry e in Data.BestTimes) if (e.Level == levelName) return e.Stars;
            return 0f;
        }

        /// <summary>Grava o tempo se for recorde (sem gravar no disco: o RecordResult da vitória grava). True = recorde novo.</summary>
        public static bool SubmitTime(string levelName, float seconds)
        {
            int s = Mathf.Max(1, Mathf.RoundToInt(seconds));
            for (int i = 0; i < Data.BestTimes.Count; i++)
            {
                if (Data.BestTimes[i].Level != levelName) continue;
                if (s >= Data.BestTimes[i].Stars) return false;
                Data.BestTimes[i] = new StarEntry { Level = levelName, Stars = s };
                return true;
            }
            Data.BestTimes.Add(new StarEntry { Level = levelName, Stars = s });
            return true;
        }

        // ------------------------------------------------------------------ Missões com história
        public static bool IsQuestDone(string id) => Data.QuestsDone.Contains(id);

        /// <summary>A primeira missão está sempre aberta; as outras abrem ao cumprir a anterior.</summary>
        public static bool IsQuestUnlocked(string id)
        {
            int i = Quests.IndexOf(id);
            return i == 0 || (i > 0 && IsQuestDone(Quests.All[i - 1].Id));
        }

        /// <summary>Marca a missão como cumprida e paga o prêmio (só na primeira vez). False se já estava cumprida.</summary>
        public static bool TryCompleteQuest(QuestDef q)
        {
            if (q == null || IsQuestDone(q.Id)) return false;
            Data.QuestsDone.Add(q.Id);
            Data.Gold += q.RewardGold;
            Data.Gems += q.RewardGems;
            Save();
            return true;
        }

        // ------------------------------------------------------------------ Odisseia
        public static bool OdysseyDone(string weekKey) => Data.OdysseyDoneWeek == weekKey;

        public static bool TryCompleteOdyssey(string weekKey, int gold, int gems)
        {
            if (OdysseyDone(weekKey)) return false;
            Data.OdysseyDoneWeek = weekKey;
            Data.Gold += gold;
            Data.Gems += gems;
            Save();
            return true;
        }

        // ------------------------------------------------------------------ Desafio do Dia
        public static bool DailyDone(string dayKey) => Data.LastDailyDone == dayKey;

        /// <summary>Registra o desafio do dia vencido e paga o bônus (uma vez por dia). False se já tinha vencido.</summary>
        public static bool TryClaimDaily(string dayKey, int gold, int gems)
        {
            if (DailyDone(dayKey)) return false;
            Data.LastDailyDone = dayKey;
            Data.Gold += gold;
            Data.Gems += gems;
            Save();
            return true;
        }

        // ------------------------------------------------------------------ heróis
        public static bool IsHeroUnlocked(int heroId) => Data.UnlockedHeroes.Contains(heroId);

        // ------------------------------------------------------------------ loja (07/12): herói com Gemas e passe
        public static bool CanBuyHero(HeroInfo hero) =>
            hero != null && !IsHeroUnlocked(hero.Id) && hero.Era <= StoreRules.HeroBuyMaxEra;

        /// <summary>Libera o herói na hora por Gemas (o resgate na campanha continua grátis).</summary>
        public static bool TryBuyHero(HeroInfo hero)
        {
            if (!CanBuyHero(hero) || !TrySpendGems(StoreRules.HeroGemPrice)) return false;
            Data.UnlockedHeroes.Add(hero.Id);
            Save();
            return true;
        }

        public static bool PassActive(DateTime utcNow) => Data.PassUntilDay >= DayIndex(utcNow);

        /// <summary>Chamado pela loja quando a compra do passe for confirmada. Comprar de novo soma 60 dias.</summary>
        public static void ActivatePass(DateTime utcNow)
        {
            long today = DayIndex(utcNow);
            Data.PassUntilDay = Math.Max(Data.PassUntilDay, today - 1) + StoreRules.PassDays;
            Save();
        }

        public static void SelectHero(int heroId)
        {
            if (!IsHeroUnlocked(heroId)) return;
            Data.SelectedHero = heroId;
            Save();
        }

        // ------------------------------------------------------------------ baú diário
        public static long DayIndex(DateTime utc) => (long)Math.Floor((utc - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalDays);

        // relógio adiantado e depois corrigido: o baú não fica trancado até a data "do futuro" (QA 03/12)
        public static bool CanOpenChest(DateTime utcNow) => DayIndex(utcNow) != Data.LastChestDay;

        /// <summary>Abre o baú do dia (uma vez por dia UTC). Perder um dia não zera a sequência (como no BTD6).</summary>
        public static bool TryOpenChest(DateTime utcNow, out int gold, out int gems)
        {
            gold = gems = 0;
            if (!CanOpenChest(utcNow)) return false;
            ProgressionRules.ChestReward(Data.ChestsOpened, out gold, out gems);
            Data.ChestsOpened++;
            Data.LastChestDay = DayIndex(utcNow);
            Data.Gold += gold;
            Data.Gems += gems;
            Save();
            return true;
        }

        // ------------------------------------------------------------------ conquistas
        public static bool IsClaimed(string achievementId) => Data.ClaimedAchievements.Contains(achievementId);

        public static bool TryClaim(Achievement a)
        {
            if (a == null || IsClaimed(a.Id) || a.Progress(Data) < a.Goal) return false;
            Data.ClaimedAchievements.Add(a.Id);
            Data.Gold += a.Gold;
            Data.Gems += a.Gems;
            Save();
            return true;
        }

        /// <summary>Quantas conquistas estão completas e ainda não foram resgatadas (selo no botão do menu).</summary>
        public static int ClaimableCount()
        {
            int n = 0;
            foreach (Achievement a in Achievements.All)
                if (!IsClaimed(a.Id) && a.Progress(Data) >= a.Goal) n++;
            return n;
        }
    }
}

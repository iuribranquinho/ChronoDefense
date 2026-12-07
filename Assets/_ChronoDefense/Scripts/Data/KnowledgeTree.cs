// Saber Ancestral: melhorias permanentes da conta (o "Monkey Knowledge" do BTD6, com tema histórico).
// Cada nível da conta dá 1 ponto; os pontos compram nós em 3 ramos (Caça, Fogo e Tribo). Bônus pequenos e
// constantes, que nunca substituem a estratégia. Desligado no Desafio Puro (como o CHIMPS desliga o Knowledge).
// Struct de bônus blittable (só números): copiada para a simulação no Load e lida sem alocar.
namespace ChronoDefense.Data
{
    public enum KnowledgeBranch : byte { Hunt = 0, Fire = 1, Tribe = 2 }

    public enum KnowledgeEffect : byte
    {
        StartGold,        // + ouro inicial
        PriceDiscount,    // − fração do preço de campeões, heróis e melhorias
        SellBonus,        // + fração do valor de venda
        ExtraLives,       // + vidas (não vale no Impossível)
        WaveGold,         // + fração do ouro de fim de onda
        HeroXp,           // + fração do XP do herói
        HeroStartLevel,   // herói começa N níveis acima
        DamageMarksman,   // + fração do dano do Atirador
        RangeMarksman,    // + fração do alcance do Atirador
        DamageLauncher,   // + fração do dano do Lançador
        DamageAlchemist,  // + fração do dano do Alquimista
        RangeAlchemist,   // + fração do alcance do Alquimista
        DamageGuard,      // + fração do dano dos soldados do Guardião
    }

    public sealed class KnowledgeNode
    {
        public readonly string Id, Name, Description, Requires;
        public readonly KnowledgeBranch Branch;
        public readonly int Cost;
        public readonly KnowledgeEffect Effect;
        public readonly float Value;

        public KnowledgeNode(string id, KnowledgeBranch branch, string name, string description, int cost, string requires, KnowledgeEffect effect, float value)
        {
            Id = id; Branch = branch; Name = name; Description = description; Cost = cost; Requires = requires; Effect = effect; Value = value;
        }
    }

    [System.Serializable]
    public struct KnowledgeBonuses
    {
        public int StartGold, ExtraLives, HeroStartLevels;
        public float PriceFactor;        // 1 = sem desconto
        public float SellBonus;          // somado à fração de venda (0,70)
        public float WaveGoldFactor, HeroXpFactor;
        public float DamageMarksman, DamageLauncher, DamageAlchemist, DamageGuard;   // multiplicadores (1 = nada)
        public float RangeMarksman, RangeAlchemist;

        public static KnowledgeBonuses None => new KnowledgeBonuses
        {
            PriceFactor = 1f, WaveGoldFactor = 1f, HeroXpFactor = 1f,
            DamageMarksman = 1f, DamageLauncher = 1f, DamageAlchemist = 1f, DamageGuard = 1f,
            RangeMarksman = 1f, RangeAlchemist = 1f,
        };

        public float DamageFor(TowerArchetype a) =>
            a == TowerArchetype.Marksman ? DamageMarksman : a == TowerArchetype.Launcher ? DamageLauncher
            : a == TowerArchetype.Alchemist ? DamageAlchemist : DamageGuard;

        public float RangeFor(TowerArchetype a) =>
            a == TowerArchetype.Marksman ? RangeMarksman : a == TowerArchetype.Alchemist ? RangeAlchemist : 1f;
    }

    public static class KnowledgeTree
    {
        public static readonly string[] BranchNames = { "Caça", "Fogo", "Tribo" };

        public static readonly KnowledgeNode[] All =
        {
            // Caça: Atirador e Lançador
            new KnowledgeNode("caca_lancas", KnowledgeBranch.Hunt, "Lanças Afiadas", "Atirador causa +5% de dano.", 1, null, KnowledgeEffect.DamageMarksman, 0.05f),
            new KnowledgeNode("caca_olho", KnowledgeBranch.Hunt, "Olho de Águia", "Atirador alcança +6% mais longe.", 1, "caca_lancas", KnowledgeEffect.RangeMarksman, 0.06f),
            new KnowledgeNode("caca_pedras", KnowledgeBranch.Hunt, "Pedras Pesadas", "Lançador causa +6% de dano.", 2, "caca_lancas", KnowledgeEffect.DamageLauncher, 0.06f),
            new KnowledgeNode("caca_mestre", KnowledgeBranch.Hunt, "Mestre Caçador", "Atirador causa mais +8% de dano.", 3, "caca_olho", KnowledgeEffect.DamageMarksman, 0.08f),
            // Fogo: Alquimista e herói
            new KnowledgeNode("fogo_brasa", KnowledgeBranch.Fire, "Brasa Viva", "Xamã causa +5% de dano.", 1, null, KnowledgeEffect.DamageAlchemist, 0.05f),
            new KnowledgeNode("fogo_historias", KnowledgeBranch.Fire, "Histórias ao Fogo", "O herói ganha +20% de XP.", 1, "fogo_brasa", KnowledgeEffect.HeroXp, 0.20f),
            new KnowledgeNode("fogo_fumaca", KnowledgeBranch.Fire, "Sinais de Fumaça", "Xamã alcança +8% mais longe.", 2, "fogo_brasa", KnowledgeEffect.RangeAlchemist, 0.08f),
            new KnowledgeNode("fogo_lenda", KnowledgeBranch.Fire, "Lenda Viva", "O herói começa a partida no nível 3.", 3, "fogo_historias", KnowledgeEffect.HeroStartLevel, 2f),
            // Tribo: economia e defesa
            new KnowledgeNode("tribo_coleta", KnowledgeBranch.Tribe, "Coleta", "Começa cada partida com +60 de ouro.", 1, null, KnowledgeEffect.StartGold, 60f),
            new KnowledgeNode("tribo_troca", KnowledgeBranch.Tribe, "Troca Justa", "Vender devolve +5% (75% no total).", 1, "tribo_coleta", KnowledgeEffect.SellBonus, 0.05f),
            new KnowledgeNode("tribo_palicada", KnowledgeBranch.Tribe, "Paliçada", "+3 vidas por partida (menos no Impossível).", 2, "tribo_coleta", KnowledgeEffect.ExtraLives, 3f),
            new KnowledgeNode("tribo_escudos", KnowledgeBranch.Tribe, "Escudos de Couro", "Guerreiros do Acampamento causam +8% de dano.", 2, "tribo_palicada", KnowledgeEffect.DamageGuard, 0.08f),
            new KnowledgeNode("tribo_mercado", KnowledgeBranch.Tribe, "Mercado", "+10% de ouro no fim de cada onda.", 2, "tribo_troca", KnowledgeEffect.WaveGold, 0.10f),
            new KnowledgeNode("tribo_artesaos", KnowledgeBranch.Tribe, "Artesãos", "Campeões, heróis e melhorias 3% mais baratos.", 3, "tribo_mercado", KnowledgeEffect.PriceDiscount, 0.03f),
        };

        public static KnowledgeNode Find(string id)
        {
            for (int i = 0; i < All.Length; i++) if (All[i].Id == id) return All[i];
            return null;
        }

        /// <summary>Pontos ganhos pela conta: 1 por nível a partir do 2.</summary>
        public static int PointsEarned(int accountLevel) => accountLevel > 1 ? accountLevel - 1 : 0;

        /// <summary>Soma os bônus dos nós comprados (ids desconhecidos são ignorados).</summary>
        public static KnowledgeBonuses Compute(System.Collections.Generic.IList<string> owned)
        {
            KnowledgeBonuses b = KnowledgeBonuses.None;
            if (owned == null) return b;
            for (int i = 0; i < owned.Count; i++)
            {
                KnowledgeNode n = Find(owned[i]);
                if (n == null) continue;
                switch (n.Effect)
                {
                    case KnowledgeEffect.StartGold: b.StartGold += (int)n.Value; break;
                    case KnowledgeEffect.PriceDiscount: b.PriceFactor *= 1f - n.Value; break;
                    case KnowledgeEffect.SellBonus: b.SellBonus += n.Value; break;
                    case KnowledgeEffect.ExtraLives: b.ExtraLives += (int)n.Value; break;
                    case KnowledgeEffect.WaveGold: b.WaveGoldFactor += n.Value; break;
                    case KnowledgeEffect.HeroXp: b.HeroXpFactor += n.Value; break;
                    case KnowledgeEffect.HeroStartLevel: b.HeroStartLevels += (int)n.Value; break;
                    case KnowledgeEffect.DamageMarksman: b.DamageMarksman += n.Value; break;
                    case KnowledgeEffect.RangeMarksman: b.RangeMarksman += n.Value; break;
                    case KnowledgeEffect.DamageLauncher: b.DamageLauncher += n.Value; break;
                    case KnowledgeEffect.DamageAlchemist: b.DamageAlchemist += n.Value; break;
                    case KnowledgeEffect.RangeAlchemist: b.RangeAlchemist += n.Value; break;
                    case KnowledgeEffect.DamageGuard: b.DamageGuard += n.Value; break;
                }
            }
            return b;
        }
    }
}

// Textos dos heróis para o Salão dos Heróis (07/12): nome e descrição da habilidade (lidos do SkillDataSO, para
// nunca ficarem diferentes do jogo) e o que muda a cada nível. Só no menu: aloca strings à vontade.
using System.Globalization;
using System.Text;
using ChronoDefense.Data;

namespace ChronoDefense.UI
{
    public static class HeroTexts
    {
        static readonly CultureInfo Br = CultureInfo.GetCultureInfo("pt-BR");
        static string N(float v) => v.ToString("0.##", Br);
        static string Pct(float v) => (v * 100f).ToString("0", Br) + "%";

        /// <summary>Nome da habilidade por id do herói (índice 0 vazio).</summary>
        public static readonly string[] SkillNames =
            { "", "Caça Coordenada de Fogo!", "Raízes do Sedentarismo!", "Código Retributivo!", "Dilema Socrático!",
              "Falange de Sarissas!", "Veni, Vidi, Vici!", "Purificação Radiante!",
              "Tempestade Unificadora!", "Carga dos Doze Paladinos!", "Horda dos Arqueiros Nômades!", "Estandarte da Fúria Divina!",
              "Prensa de Tipos de Chumbo!", "Salva Lateral das Caravelas!", "Tanque Giratório & Ornitóptero!", "Impacto das 95 Teses!",
              "Singularidade Gravitacional!", "Grande Bateria Imperial!", "União Proletária!", "Dilatação Temporal!",
              "Resistência Pacífica!", "Overclock Algorítmico!", "Um Pequeno Passo!" };

        public static string SkillName(int heroId) =>
            heroId > 0 && heroId < SkillNames.Length ? SkillNames[heroId].TrimEnd('!') : "Habilidade";

        /// <summary>Linhas da habilidade: recarga, onde age e cada efeito.</summary>
        public static string SkillDescription(HeroDataSO hero)
        {
            SkillDataSO s = hero != null ? hero.Skill : null;
            if (s == null) return "Em breve.";
            var sb = new StringBuilder(256);
            string where = s.Targeting == SkillTargeting.Global ? "No mapa inteiro"
                : s.Targeting == SkillTargeting.Self ? "Em volta do herói (" + N(s.Radius) + " m)"
                : s.Targeting == SkillTargeting.Line ? "Em linha reta"
                : s.Targeting == SkillTargeting.Sector ? "Em leque à frente"
                : "Onde você tocar (" + N(s.Radius) + " m de raio)";
            sb.Append("· ").Append(where).Append(" · recarga de ").Append(N(s.Cooldown)).Append(" s");
            if (s.Effects != null)
                foreach (SkillEffect fx in s.Effects)
                {
                    string line = Effect(fx, s);
                    if (!string.IsNullOrEmpty(line)) sb.Append("\n· ").Append(line);
                }
            return sb.ToString();
        }

        static string Effect(in SkillEffect fx, SkillDataSO s)
        {
            switch (fx.Type)
            {
                case EffectType.DoT when s.Duration > 0f:
                    return "Chão em chamas: " + N(fx.Magnitude) + " de dano por segundo por " + N(s.Duration) + " s";
                case EffectType.Damage:
                    return N(fx.Magnitude) + " de dano" + (fx.MaxTargets > 0 ? " nos " + fx.MaxTargets + " inimigos mais adiantados" : "");
                case EffectType.CrowdBonus:
                    return "+" + Pct(fx.Magnitude) + " de dano para cada inimigo a mais na área (até +150%)";
                case EffectType.AttackSpeedBuff:
                    return "Campeões na área atacam " + Pct(fx.Magnitude) + " mais rápido por " + N(fx.Duration) + " s";
                case EffectType.CritBuff:
                    return "Todos os campeões acertam golpes críticos por " + N(fx.Duration) + " s";
                case EffectType.HealCore:
                    return "Devolve " + N(fx.Magnitude) + " vidas ao Núcleo";
                case EffectType.CoreShield:
                    return "Escudo no Núcleo: +" + N(fx.Magnitude) + " vidas extras";
                case EffectType.Reflect:
                    return "Devolve " + Pct(fx.Magnitude) + " do dano aos inimigos";
                case EffectType.Summon:
                    return "Chama reforços por " + N(fx.Duration) + " s";
                default:
                    return UpgradeInfoText.Describe(fx);
            }
        }

        /// <summary>O que o herói ganha subindo de nível: bônus de todo nível e os marcos especiais.</summary>
        public static string Levels(int heroId)
        {
            var sb = new StringBuilder(512);
            sb.Append("Sobe de nível ao ajudar a derrotar inimigos e ao fim de cada onda (até o nível ")
              .Append(HeroLeveling.MaxLevel).Append(").\n");
            sb.Append("· Todo nível: +8% de dano, +1,5% de velocidade de ataque, +2% de alcance e +6% de força da habilidade");
            HeroMilestone[] ms = HeroMilestones.For(heroId);
            for (int i = 0; i < ms.Length; i++)
                Milestone(sb, ms[i].Level, HeroMilestones.Text(ms[i]) + (ms[i].IsAura ? " (só nas fases da era dele)" : ""));
            return sb.ToString();
        }

        static void Milestone(StringBuilder sb, int level, string text) =>
            sb.Append("\n<color=#FFD23C>· Nível ").Append(level).Append(":</color> ").Append(text);
    }
}

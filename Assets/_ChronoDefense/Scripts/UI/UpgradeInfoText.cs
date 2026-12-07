// Explicação dos níveis de cada caminho de melhoria (botão "!" no painel do campeão, 01/12).
// O texto sai dos próprios dados (TowerDataSO.Paths[p].Tiers[t]): muda sozinho quando o balanceamento muda.
// Montado uma vez no carregamento da fase; no combate o HUD só troca a string pronta (zero-GC).
using System.Globalization;
using System.Text;
using ChronoDefense.Data;

namespace ChronoDefense.UI
{
    public static class UpgradeInfoText
    {
        static readonly CultureInfo Br = new CultureInfo("pt-BR");

        /// <summary>Nome do nível 5 de cada caminho (arquétipo × caminho), como no GDD §7.2.</summary>
        static readonly string[,] Tier5Names =
        {
            { "Sniper de Elite", "Chuva de Flechas", "Marca do Caçador" },
            { "Morteiro Pesado", "Catapulta de Fogo", "Bombarda Sísmica" },
            { "Raio Arcano", "Ácido Alquímico", "Polimorfia" },
            { "Paladinos de Elite", "Berserkers", "Muralha Viva" },
        };

        static string N(float v) => v.ToString("0.##", Br);
        static string Pct(float v) => (v * 100f).ToString("0", Br) + "%";

        /// <summary>
        /// Texto do cartão: um nível por linha. Os <paramref name="bought"/> níveis já comprados aparecem em verde
        /// com "(comprado)", o próximo em amarelo com ▶ e os outros em branco.
        /// </summary>
        public static string Build(TowerDataSO def, int path, int bought, string pathName, int maxTier = UpgradeState.MaxTier)
        {
            var sb = new StringBuilder(512);
            sb.Append("<size=120%><b>").Append(pathName).Append("</b></size>\n");
            UpgradeTier[] tiers = def != null && def.Paths != null && path < def.Paths.Length ? def.Paths[path].Tiers : null;
            if (tiers == null) return sb.Append("Sem melhorias neste caminho.").ToString();
            bool guard = def.Archetype == TowerArchetype.Guard;
            for (int t = 0; t < tiers.Length; t++)
            {
                bool locked = t >= maxTier;   // ainda trancado nesta fase (Era 1 libera os níveis aos poucos)
                string color = t < bought ? "#9FD08A" : locked ? "#8A96A3" : t == bought ? "#FFD23C" : "#FFFFFF";
                sb.Append("\n<color=").Append(color).Append("><b>");
                sb.Append(t == bought && !locked ? "» " : "").Append("Nível ").Append(t + 1);
                if (t == tiers.Length - 1) sb.Append(" · ").Append(Tier5Names[(int)def.Archetype, path]);
                if (t < bought) sb.Append("  (comprado)");
                else if (locked) sb.Append("  (libera no capítulo ").Append(BalanceFormulas.ChapterUnlockingTier(t + 1)).Append(')');
                sb.Append("</b></color>\n<size=88%>");
                AppendTier(sb, tiers[t], guard);
                sb.Append("</size>\n");
            }
            sb.Append("\n<size=80%><color=#C8D6E6>Bônus de dano, alcance e vida somam com os níveis anteriores. ")
              .Append("Efeitos (queimadura, lentidão, atordoamento...) trocam pelos do nível novo.</color></size>");
            return sb.ToString();
        }

        static void AppendTier(StringBuilder sb, in UpgradeTier tier, bool guard)
        {
            int lines = 0;
            if (tier.Modifiers != null)
                foreach (StatModifier m in tier.Modifiers) { Line(sb, Describe(m, guard), ref lines); }
            if (tier.OnHitEffects != null)
                foreach (SkillEffect fx in tier.OnHitEffects) { Line(sb, Describe(fx), ref lines); }
            if (tier.GrantsCamoDetection) Line(sb, "Enxerga inimigos camuflados", ref lines);
            if (lines == 0) sb.Append("· (sem mudança)");
        }

        static void Line(StringBuilder sb, string text, ref int lines)
        {
            if (string.IsNullOrEmpty(text)) return;
            if (lines > 0) sb.Append('\n');
            sb.Append("· ").Append(text);
            lines++;
        }

        public static string Describe(StatModifier m, bool guard)
        {
            bool add = m.Op == ModifierOp.Add;
            float v = m.Value;
            switch (m.Stat)
            {
                case StatId.Damage:
                    return (add ? "+" + N(v) + " de dano" : PctChange(v) + " de dano") + (guard ? " dos soldados" : "");
                case StatId.Interval:
                    if (add) return (v < 0 ? "Ataca " + N(-v) + " s mais rápido" : "Ataca " + N(v) + " s mais devagar");
                    // intervalo × v: velocidade × 1/v
                    return v < 1f ? (guard ? "Soldados atacam " : "Ataca ") + Pct(1f / v - 1f) + " mais rápido"
                                  : (guard ? "Soldados atacam " : "Ataca ") + Pct(1f - 1f / v) + " mais devagar (golpes mais pesados)";
                case StatId.Range:
                    return add ? "+" + N(v) + " m de alcance" + (guard ? " do posto" : "") : PctChange(v) + " de alcance";
                case StatId.SplashRadius:
                    return add ? "+" + N(v) + " m de área de impacto" : PctChange(v) + " de área de impacto";
                case StatId.ProjectileCount:
                    return add ? "+" + N(v) + " projéteis por ataque" : PctChange(v) + " projéteis";
                case StatId.PierceCount:
                    return add ? "Atravessa +" + N(v) + " inimigos" : PctChange(v) + " de perfuração";
                case StatId.CritChance:
                    return add ? "+" + Pct(v) + " de chance de crítico" : PctChange(v) + " de chance de crítico";
                case StatId.ArmorIgnore:
                    return add ? "Ignora +" + Pct(v) + " da armadura" : PctChange(v) + " de perfuração de armadura";
                case StatId.SoldierCount:
                    return add ? "+" + N(v) + " soldado(s)" : PctChange(v) + " soldados";
                case StatId.SoldierHp:
                    return add ? "+" + N(v) + " de vida dos soldados" : PctChange(v) + " de vida dos soldados";
                case StatId.SoldierArmor:
                    return add ? "+" + N(v) + " de armadura dos soldados" : PctChange(v) + " de armadura dos soldados";
                case StatId.SoldierDamage:
                    return add ? "+" + N(v) + " de dano dos soldados" : PctChange(v) + " de dano dos soldados";
                case StatId.LifeSteal:
                    return add ? "Recupera " + Pct(v) + " do dano como vida" : PctChange(v) + " de roubo de vida";
                default:
                    return null;
            }
        }

        static string PctChange(float mul) => (mul >= 1f ? "+" : "-") + Pct(System.Math.Abs(mul - 1f));

        public static string Describe(SkillEffect fx)
        {
            string boss = fx.BossMultiplier > 0f && fx.BossMultiplier < 1f
                ? (System.Math.Abs(fx.BossMultiplier - 0.5f) < 0.01f ? " (chefes: metade)" : " (chefes: " + Pct(fx.BossMultiplier) + ")") : "";
            switch (fx.Type)
            {
                case EffectType.DoT:
                    string kind = fx.DamageType == DamageType.True ? "Ácido" : fx.DamageType == DamageType.Magical ? "Queimadura" : "Sangramento";
                    return kind + ": " + N(fx.Magnitude) + " de dano por segundo" + (fx.Duration > 0f ? " por " + N(fx.Duration) + " s" : "");
                case EffectType.Slow:
                    return "Deixa " + Pct(fx.Magnitude) + " mais lento" + (fx.Duration > 0f ? " por " + N(fx.Duration) + " s" : "") + boss;
                case EffectType.Stun:
                    return "Atordoa por " + N(fx.Duration) + " s" + boss;
                case EffectType.Knockback:
                    return "Empurra " + N(fx.Magnitude) + " m para trás" + boss;
                case EffectType.Knockup:
                    return "Joga para o alto por " + N(fx.Duration) + " s" + boss;
                case EffectType.Shred:
                    return "Tira " + Pct(fx.Magnitude) + " da armadura e da resistência mágica";
                case EffectType.Vulnerability:
                    return "Alvo leva +" + Pct(fx.Magnitude) + " de dano" + (fx.Duration > 0f ? " por " + N(fx.Duration) + " s" : "");
                case EffectType.Confuse:
                    return "Confunde (anda para trás) por " + N(fx.Duration) + " s";
                case EffectType.RemoveShield:
                    return "Quebra escudos";
                case EffectType.Execute:
                    return "Elimina na hora inimigos com pouca vida";
                case EffectType.Polymorph:
                    return "Transforma o inimigo por " + N(fx.Duration) + " s";
                case EffectType.Pull:
                    return "Puxa os inimigos " + N(fx.Magnitude) + " m";
                case EffectType.Damage:
                    return "+" + N(fx.Magnitude) + " de dano extra no acerto";
                default:
                    return null;
            }
        }
    }
}

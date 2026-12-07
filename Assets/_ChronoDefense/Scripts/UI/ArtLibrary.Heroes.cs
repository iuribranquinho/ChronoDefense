// Figuras provisórias dos 22 heróis (sem modelo 3D ainda): no pedestal e na foto da HUD cada herói aparece com as
// cores e o adereço da Bíblia §5, em vez do desenho do Krog. Geradas uma vez por herói, quando pedidas (fora do combate).
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace ChronoDefense.UI
{
    public sealed partial class ArtLibrary
    {
        enum HeroHat : byte { None, Crown, Helmet, Hood, Bicorne, Cap, SpaceHelmet, Halo, Laurel, FurHat, Bald }
        enum HeroItem : byte { None, Spear, Staff, Sword, Tablet, Hammer, Bow, Banner, Orb, Spyglass }

        readonly struct HeroLook
        {
            public readonly Color Skin, Cloth, Hair, Accent;
            public readonly HeroHat Hat;
            public readonly HeroItem Item;
            public readonly bool Emblem;   // sem figura humana (Al-Mu'allim: Bíblia §8, Ponto em Aberto nº 2)
            public HeroLook(string skin, string cloth, string hair, string accent, HeroHat hat, HeroItem item, bool emblem = false)
            { Skin = Hex(skin); Cloth = Hex(cloth); Hair = Hex(hair); Accent = Hex(accent); Hat = hat; Item = item; Emblem = emblem; }
        }

        /// <summary>Índice = id do herói (1..22). O Krog (1) mantém o desenho próprio.</summary>
        static readonly HeroLook[] Looks =
        {
            default,
            default,                                                                                                       // 1 Krog
            new HeroLook("#A0704A", "#6B8E3A", "#3B2A1E", "#C8A24A", HeroHat.None, HeroItem.Staff),                       // 2 Gara
            new HeroLook("#8A6040", "#2E4A9E", "#1E1A16", "#D4AF37", HeroHat.Crown, HeroItem.Tablet),                     // 3 Hammur-Abi
            new HeroLook("#C9A27E", "#EDE8DC", "#8A8A8A", "#7A4FB0", HeroHat.None, HeroItem.Tablet),                      // 4 Trino Socrático
            new HeroLook("#D2A27A", "#B23A2A", "#C89B4A", "#D4AF37", HeroHat.Helmet, HeroItem.Spear),                     // 5 Alexandros
            new HeroLook("#D2A27A", "#7A1A26", "#3B2A1E", "#6B8E3A", HeroHat.Laurel, HeroItem.Sword),                     // 6 Julius
            new HeroLook("#B98A5E", "#F2EEE3", "#4A3222", "#FFD36B", HeroHat.Halo, HeroItem.None),                        // 7 Yeshua
            new HeroLook("#000000", "#1F6B4A", "#000000", "#E8D27A", HeroHat.None, HeroItem.None, emblem: true),          // 8 Al-Mu'allim (emblema)
            new HeroLook("#D2A27A", "#2E4A9E", "#E0D8C8", "#D4AF37", HeroHat.Crown, HeroItem.Sword),                      // 9 Karolus
            new HeroLook("#C08A5A", "#8A3A2A", "#1E1A16", "#7A5A3A", HeroHat.FurHat, HeroItem.Bow),                       // 10 Temüjin
            new HeroLook("#E0B896", "#9AA4B0", "#6B4A2A", "#2E4A9E", HeroHat.None, HeroItem.Banner),                      // 11 Jehanne
            new HeroLook("#E0B896", "#4A3A2A", "#8A8A8A", "#D4AF37", HeroHat.Cap, HeroItem.Tablet),                       // 12 Gutenberg
            new HeroLook("#E0B896", "#2E4A6E", "#D0D0D0", "#B23A2A", HeroHat.Bicorne, HeroItem.Spyglass),                 // 13 Colombo
            new HeroLook("#E0B896", "#8A3A2A", "#E8E4DA", "#C8A24A", HeroHat.Cap, HeroItem.Staff),                        // 14 Leonardo
            new HeroLook("#E0B896", "#1E1A16", "#4A3222", "#D4AF37", HeroHat.None, HeroItem.Hammer),                      // 15 Lutero
            new HeroLook("#E8C8A8", "#5A3A6A", "#E8E4DA", "#C8102E", HeroHat.None, HeroItem.Orb),                         // 16 Newton (maçã)
            new HeroLook("#E8C8A8", "#1E3A7A", "#3B2A1E", "#D4AF37", HeroHat.Bicorne, HeroItem.Sword),                    // 17 Napoléon
            new HeroLook("#E0B896", "#3A3A3A", "#D0D0D0", "#B23A2A", HeroHat.None, HeroItem.Tablet),                      // 18 Marx (livro; sem foice e martelo)
            new HeroLook("#E8C8A8", "#6E6A5E", "#F2F2F2", "#5AB4E8", HeroHat.None, HeroItem.Orb),                         // 19 Einstein
            new HeroLook("#9A6A4A", "#F2EEE3", "#9A6A4A", "#E8E4DA", HeroHat.Bald, HeroItem.Staff),                       // 20 Bapu
            new HeroLook("#E8C8A8", "#5A6A4A", "#3B2A1E", "#3FD07A", HeroHat.None, HeroItem.Tablet),                      // 21 Turing
            new HeroLook("#E0B896", "#F2F2F2", "#3B2A1E", "#E06A1A", HeroHat.SpaceHelmet, HeroItem.Banner),               // 22 Neil
        };

        readonly Dictionary<int, Sprite> _heroIcons = new Dictionary<int, Sprite>();
        readonly Dictionary<int, Sprite> _heroPortraits = new Dictionary<int, Sprite>();

        /// <summary>Figura de corpo inteiro do herói no pedestal (Krog: o desenho original).</summary>
        public Sprite HeroIconFor(int heroId)
        {
            if (heroId <= 1 || heroId >= Looks.Length) return HeroIcon;
            if (_heroIcons.TryGetValue(heroId, out Sprite s)) return s;
            HeroLook look = Looks[heroId];
            s = MakeSprite("HER_" + heroId.ToString("00") + "_Icon", 128, 192, p => HeroPixel(p, look), 128 / 1.1f, new Vector2(0.5f, 0.04f));
            _heroIcons[heroId] = s;
            return s;
        }

        /// <summary>Retrato (busto) do herói para a HUD.</summary>
        public Sprite PortraitFor(int heroId)
        {
            if (heroId <= 1 || heroId >= Looks.Length) return Portrait;
            if (_heroPortraits.TryGetValue(heroId, out Sprite s)) return s;
            HeroLook look = Looks[heroId];
            s = MakeSprite("HER_" + heroId.ToString("00") + "_Portrait", 128, 128, p => HeroPortraitPixel(p, look), 128);
            _heroPortraits[heroId] = s;
            return s;
        }

        static readonly Dictionary<int, Texture2D> _menuPortraits = new Dictionary<int, Texture2D>();

        /// <summary>
        /// Retrato do herói para os menus (Salão dos Heróis), sem precisar de uma ArtLibrary de partida.
        /// Desenhado uma vez por herói e guardado; o Krog usa o retrato dele.
        /// </summary>
        public static Texture2D MenuPortrait(int heroId)
        {
            if (_menuPortraits.TryGetValue(heroId, out Texture2D t) && t != null) return t;
            // 07/12: retrato tirado do modelo 3D (Resources/Sprites/Heroes/HER_NN_Portrait.png), quando o herói já tem um
            t = Resources.Load<Texture2D>("Sprites/Heroes/HER_" + heroId.ToString("00") + "_Portrait");
            if (t != null) { _menuPortraits[heroId] = t; return t; }
            HeroLook look = heroId > 1 && heroId < Looks.Length ? Looks[heroId] : default;
            t = heroId > 1 && heroId < Looks.Length
                ? DrawTexture(128, 128, p => HeroPortraitPixel(p, look))
                : DrawTexture(128, 128, KrogPortraitPixel);
            t.name = "TEX_HER_" + heroId.ToString("00") + "_MenuPortrait";
            _menuPortraits[heroId] = t;
            return t;
        }

        Sprite _bossBadge;

        /// <summary>
        /// Rosto da barra do chefe: a ficha desenhada do próprio chefe (eras 2–5, sem modelo 3D);
        /// sem ficha, o retrato do Krog tingido de roxo (o Krog Corrompido da fase 10).
        /// </summary>
        public Sprite BossBadge(ChronoDefense.Data.EnemyDataSO boss, out bool tinted)
        {
            tinted = true;
            if (boss == null || CreepTokens == null || boss.PoolId < 0 || boss.PoolId >= CreepTokens.Length || CreepTokens[boss.PoolId] == null)
                return Portrait;
            tinted = false;
            if (_bossBadge == null)
            {
                Texture2D t = CreepTokens[boss.PoolId];
                _bossBadge = Own(Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), t.width));
                _bossBadge.name = "SPR_BossBadge";
            }
            return _bossBadge;
        }

        static float Box(float2 p, float2 c, float2 half, float r)
        {
            float2 b = math.abs(p - c) - half;
            return math.length(math.max(b, 0f)) + math.min(math.max(b.x, b.y), 0f) - r;
        }

        /// <summary>Corpo inteiro chibi 2,8 cabeças (mesmas proporções do Krog). Espaço 0..1, y para cima.</summary>
        static Color HeroPixel(float2 p, HeroLook k)
        {
            if (k.Emblem) return EmblemPixel(p, k, 0.5f, 0.5f, 0.42f);
            float2 headC = new float2(0.5f, 0.72f);
            float head = math.distance(p, headC) - 0.19f;
            float body = Box(p, new float2(0.5f, 0.32f), new float2(0.22f, 0.24f), 0.05f);
            float d = math.min(head, body);
            Color c = head < 0f ? k.Skin : k.Cloth;

            // cabelo / barba (atrás e em cima da cabeça)
            if (head < 0f && k.Hat != HeroHat.Bald && p.y > 0.8f) c = k.Hair;
            // cinto / faixa de destaque
            if (body < 0f && math.abs(p.y - 0.36f) < 0.025f) c = k.Accent;

            // chapéu
            float hat = 1f;
            switch (k.Hat)
            {
                case HeroHat.Crown: hat = Box(p, new float2(0.5f, 0.9f), new float2(0.15f, 0.04f), 0f);
                    if (p.y > 0.93f && p.y < 0.99f && math.abs(math.frac(p.x * 10f) - 0.5f) < 0.2f && math.abs(p.x - 0.5f) < 0.15f) hat = -1f; break;
                case HeroHat.Laurel: hat = math.abs(math.distance(p, headC) - 0.19f) - 0.025f; if (p.y < 0.75f) hat = 1f; break;
                case HeroHat.Helmet: hat = math.min(math.distance(p, headC + new float2(0f, 0.04f)) - 0.2f, Box(p, new float2(0.5f, 0.97f), new float2(0.03f, 0.05f), 0f));
                    if (p.y < 0.76f) hat = 1f; break;
                case HeroHat.Hood: hat = math.distance(p, headC + new float2(0f, 0.02f)) - 0.22f; if (p.y < 0.7f || math.distance(p, headC - new float2(0f, 0.03f)) < 0.13f) hat = 1f; break;
                case HeroHat.Bicorne: hat = Box(p, new float2(0.5f, 0.9f), new float2(0.26f, 0.04f), 0.03f); break;
                case HeroHat.Cap: hat = Box(p, new float2(0.5f, 0.89f), new float2(0.17f, 0.05f), 0.02f); break;
                case HeroHat.FurHat: hat = Box(p, new float2(0.5f, 0.9f), new float2(0.19f, 0.06f), 0.03f); break;
                case HeroHat.SpaceHelmet: hat = math.abs(math.distance(p, headC) - 0.23f) - 0.03f; break;
                case HeroHat.Halo: hat = math.abs(math.distance(p, headC + new float2(0f, 0.05f)) - 0.27f) - 0.015f; if (p.y < 0.72f) hat = 1f; break;
            }
            bool hatIn = hat < 0f;
            if (hatIn) { c = k.Hat == HeroHat.Halo ? k.Accent : k.Hat == HeroHat.Laurel ? k.Accent : k.Hat == HeroHat.SpaceHelmet ? Color.white : k.Hat == HeroHat.Crown ? k.Accent : k.Hat == HeroHat.FurHat ? k.Accent : k.Cloth * 0.7f; c.a = 1f; d = math.min(d, -0.02f); }

            // adereço na mão direita
            float item = 1f; bool accentItem = false;
            switch (k.Item)
            {
                case HeroItem.Spear: item = math.abs((p.x - 0.82f) - (p.y - 0.5f) * 0.15f) - 0.022f; if (p.y < 0.05f || p.y > 0.98f) item = 1f; accentItem = p.y > 0.88f; break;
                case HeroItem.Staff: item = math.abs(p.x - 0.82f) - 0.022f; if (p.y < 0.05f || p.y > 0.9f) item = 1f; if (math.distance(p, new float2(0.82f, 0.9f)) < 0.05f) { item = -1f; accentItem = true; } break;
                case HeroItem.Sword: item = Box(p, new float2(0.82f, 0.5f), new float2(0.02f, 0.2f), 0f); if (Box(p, new float2(0.82f, 0.32f), new float2(0.07f, 0.015f), 0f) < 0f) { item = -1f; accentItem = true; } break;
                case HeroItem.Tablet: item = Box(p, new float2(0.8f, 0.36f), new float2(0.1f, 0.13f), 0.01f); accentItem = math.abs(p.x - 0.8f) < 0.06f && math.abs(math.frac(p.y * 20f) - 0.5f) < 0.15f; break;
                case HeroItem.Hammer: item = math.min(Box(p, new float2(0.82f, 0.4f), new float2(0.02f, 0.2f), 0f), Box(p, new float2(0.82f, 0.62f), new float2(0.08f, 0.05f), 0.01f)); accentItem = p.y > 0.57f; break;
                case HeroItem.Bow: item = math.abs(math.distance(p, new float2(0.7f, 0.45f)) - 0.2f) - 0.018f; if (p.x < 0.78f) item = 1f; break;
                case HeroItem.Banner: item = math.abs(p.x - 0.84f) - 0.018f; if (p.y < 0.05f || p.y > 0.98f) item = 1f;
                    if (Box(p, new float2(0.72f, 0.84f), new float2(0.1f, 0.08f), 0f) < 0f) { item = -1f; accentItem = true; } break;
                case HeroItem.Orb: item = math.distance(p, new float2(0.8f, 0.42f)) - 0.07f; accentItem = true; break;
                case HeroItem.Spyglass: item = math.abs((p.y - 0.45f) - (p.x - 0.8f) * 0.6f) - 0.025f; if (p.x < 0.7f || p.x > 0.95f) item = 1f; accentItem = p.x > 0.9f; break;
            }
            if (item < 0f)
            {
                c = accentItem ? k.Accent : Hex("#5A4632");
                d = math.min(d, item);
            }
            if (d > 0.012f) return Color.clear;
            if (d > -0.015f) c = Ink(c);
            // olhos
            if (head < 0f && !hatIn && item >= 0f && math.abs(p.y - 0.7f) < 0.025f && math.abs(math.abs(p.x - 0.5f) - 0.07f) < 0.022f) c = Ink(k.Skin);
            c.a = 1f;
            return c;
        }

        static Color HeroPortraitPixel(float2 p, HeroLook k)
        {
            Color bg = Color.Lerp(Hex("#2B3A55"), Hex("#1C2A4A"), p.y);
            if (k.Emblem) { Color e = EmblemPixel(p, k, 0.5f, 0.5f, 0.4f); return e.a > 0f ? e : bg; }
            float2 headC = new float2(0.5f, 0.5f);
            float head = math.distance(p, headC) - 0.27f;
            float shoulders = Box(p, new float2(0.5f, 0.02f), new float2(0.4f, 0.16f), 0.08f);
            // chapéu (desenhado também fora da cabeça)
            float hat = 1f;
            switch (k.Hat)
            {
                case HeroHat.Crown: hat = Box(p, new float2(0.5f, 0.8f), new float2(0.2f, 0.05f), 0f);
                    if (p.y > 0.84f && p.y < 0.93f && math.abs(p.x - 0.5f) < 0.2f && math.abs(math.frac(p.x * 7.5f) - 0.5f) < 0.22f) hat = -1f; break;
                case HeroHat.Laurel: hat = math.abs(math.distance(p, headC) - 0.27f) - 0.035f; if (p.y < 0.6f) hat = 1f; break;
                case HeroHat.FurHat: hat = Box(p, new float2(0.5f, 0.82f), new float2(0.27f, 0.08f), 0.04f); break;
                case HeroHat.Helmet: hat = math.distance(p, headC + new float2(0f, 0.05f)) - 0.3f; if (p.y < 0.64f) hat = 1f;
                    if (Box(p, new float2(0.5f, 0.92f), new float2(0.04f, 0.08f), 0f) < 0f) hat = -1f; break;
                case HeroHat.Cap: hat = Box(p, new float2(0.5f, 0.8f), new float2(0.23f, 0.06f), 0.03f); break;
                case HeroHat.Bicorne: hat = Box(p, new float2(0.5f, 0.81f), new float2(0.38f, 0.06f), 0.05f); break;
                case HeroHat.SpaceHelmet: hat = math.abs(math.distance(p, headC) - 0.32f) - 0.04f; break;
                case HeroHat.Halo: hat = math.abs(math.distance(p, headC + new float2(0f, 0.08f)) - 0.36f) - 0.03f; if (p.y < 0.55f) hat = 1f; break;
            }
            if (hat < 0f)
            {
                Color h = k.Hat == HeroHat.Halo || k.Hat == HeroHat.Laurel || k.Hat == HeroHat.Crown || k.Hat == HeroHat.FurHat ? k.Accent
                        : k.Hat == HeroHat.SpaceHelmet ? Color.white : k.Cloth * 0.7f;
                if (hat > -0.025f && k.Hat != HeroHat.Halo) h = Ink(h);
                h.a = 1f;
                return h;
            }
            if (head > 0f && shoulders > 0f) return bg;
            Color c = head < 0f ? k.Skin : k.Cloth;
            if (head < 0f && k.Hat != HeroHat.Bald && (p.y > 0.66f || (math.abs(p.x - 0.5f) > 0.21f && p.y > 0.42f))) c = k.Hair;   // cabelo
            if (head < 0f && math.abs(p.y - 0.5f) < 0.035f && math.abs(math.abs(p.x - 0.5f) - 0.1f) < 0.03f) c = Ink(k.Skin);       // olhos
            if ((head < 0f && head > -0.03f) || (shoulders < 0f && shoulders > -0.03f && head > 0f)) c = Ink(c);
            if (shoulders < 0f && head > 0f && math.abs(p.x - 0.5f) < 0.04f && p.y < 0.2f) c = k.Accent;   // gola / medalhão
            c.a = 1f;
            return c;
        }

        /// <summary>Al-Mu'allim: estrela geométrica de oito pontas em luz, sem figura humana (tradição anicônica).</summary>
        static Color EmblemPixel(float2 p, HeroLook k, float cx, float cy, float r)
        {
            float2 q = p - new float2(cx, cy);
            float a = math.atan2(q.y, q.x), d = math.length(q);
            float star = r * (0.72f + 0.28f * math.abs(math.cos(a * 4f)));   // 8 pontas
            if (d > star) return Color.clear;
            Color c = d < r * 0.38f ? k.Accent : k.Cloth;
            if (math.abs(d - r * 0.38f) < 0.02f || d > star - 0.03f) c = Ink(k.Cloth);
            c.a = 1f;
            return c;
        }
    }
}

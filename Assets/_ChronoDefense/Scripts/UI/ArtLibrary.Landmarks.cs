// Marcos desenhados de cada era (Bíblia §3.8 "pontos de interesse" e §4.2–4.5 "props"), até as eras 2–5 ganharem
// modelos 3D próprios: ficam na moldura do mapa, junto das árvores, e nunca no chão de construção.
using Unity.Mathematics;
using UnityEngine;

namespace ChronoDefense.UI
{
    public sealed partial class ArtLibrary
    {
        /// <summary>Marcos altos da era do mapa (null na Era 1, que já tem modelos e árvores próprias).</summary>
        public Sprite[] Landmarks { get; private set; }

        /// <summary>Monta os marcos da era (chamado por Build). 128 × 192 px, pivô na base, ~4,5 m de altura.</summary>
        void BuildLandmarks(int era)
        {
            Landmarks = null;
            switch (era)
            {
                case 2: Landmarks = new[] { M("Obelisk", ObeliskPixel, 5.5f), M("Column", ColumnPixel, 4.6f), M("Amphora", AmphoraPixel, 2.2f) }; break;
                case 3: Landmarks = new[] { M("CastleTower", CastleTowerPixel, 5.5f), M("Banner", BannerPixel, 4f), M("Haystack", HaystackPixel, 2.2f) }; break;
                case 4: Landmarks = new[] { M("Windmill", WindmillPixel, 5.5f), M("ClockTower", ClockTowerPixel, 5.5f), M("Barrel", BarrelPixel, 1.8f) }; break;
                case 5: Landmarks = new[] { M("Chimney", ChimneyPixel, 6f), M("RadioMast", RadioMastPixel, 6.5f), M("Crates", CratesPixel, 2f) }; break;
            }
        }

        Sprite M(string name, System.Func<float2, Color> px, float heightM) =>
            MakeSprite("LMK_" + name, 128, 192, px, 192 / heightM, new Vector2(0.5f, 0.02f));

        // ---------------------------------------------------------------- utilidades de desenho
        static Color Outlined(Color c, float d) { if (d > -0.015f) c = Ink(c); c.a = 1f; return c; }
        static float Tri(float2 p, float2 a, float2 b, float2 c)
        {
            float2 e0 = b - a, e1 = c - b, e2 = a - c;
            float2 v0 = p - a, v1 = p - b, v2 = p - c;
            float2 pq0 = v0 - e0 * math.saturate(math.dot(v0, e0) / math.dot(e0, e0));
            float2 pq1 = v1 - e1 * math.saturate(math.dot(v1, e1) / math.dot(e1, e1));
            float2 pq2 = v2 - e2 * math.saturate(math.dot(v2, e2) / math.dot(e2, e2));
            float s = math.sign(e0.x * e2.y - e0.y * e2.x);
            float2 d = math.min(math.min(new float2(math.dot(pq0, pq0), s * (v0.x * e0.y - v0.y * e0.x)),
                                         new float2(math.dot(pq1, pq1), s * (v1.x * e1.y - v1.y * e1.x))),
                                new float2(math.dot(pq2, pq2), s * (v2.x * e2.y - v2.y * e2.x)));
            return -math.sqrt(d.x) * math.sign(d.y);
        }

        // ---------------------------------------------------------------- projéteis das eras 2–5 (256×64 / 64×64)
        /// <summary>Flecha: haste fina, penas na cauda, ponta de bronze/ferro à direita.</summary>
        static Color ArrowPixel(float2 p)
        {
            float y = (p.y - 0.5f) * 4f;
            Color outc = Color.clear;
            if (p.x > 0.06f && p.x < 0.8f && math.abs(y) < 0.12f) outc = math.abs(y) > 0.07f ? Ink(Hex("#8A6438")) : Hex("#B08452");
            if (p.x > 0.04f && p.x < 0.22f && math.abs(y) < 0.5f - (p.x - 0.04f) * 1.2f && math.abs(y) > 0.08f)
                outc = math.frac(p.x * 30f) < 0.5f ? Hex("#E8E4DA") : Hex("#A3202F");   // penas
            float tx = (p.x - 0.78f) / 0.2f;
            if (tx >= 0f && tx <= 1f && math.abs(y) < 0.36f * (1f - tx)) outc = math.abs(y) > 0.3f * (1f - tx) - 0.05f ? Ink(Hex("#8A8A90")) : Hex("#C9C9CF");
            return outc;
        }

        /// <summary>Bala com rastro (mosquete e fuzil): ponto de metal e risco de luz atrás.</summary>
        static Color BulletPixel(float2 p)
        {
            float y = (p.y - 0.5f) * 4f;
            float head = math.distance(new float2(p.x * 4f, y), new float2(0.85f * 4f, 0f)) - 0.32f;
            if (head < 0f) return head > -0.08f ? Ink(Hex("#6E6A5E")) : Hex("#D8C49A");
            if (p.x > 0.2f && p.x < 0.82f && math.abs(y) < 0.14f * (p.x - 0.2f) / 0.62f)
            {
                Color t = Hex("#FFE8B8"); t.a = math.saturate((p.x - 0.2f) * 1.6f); return t;
            }
            return Color.clear;
        }

        static Color CannonballPixel(float2 p)
        {
            float d = math.distance(p, 0.5f) - 0.38f;
            if (d > 0.01f) return Color.clear;
            Color c = Color.Lerp(Hex("#1E1E22"), Hex("#5A5A62"), math.saturate((p.y - p.x) * 1.2f + 0.6f));
            if (math.distance(p, new float2(0.38f, 0.64f)) < 0.07f) c = Hex("#9A9AA2");   // brilho
            if (d > -0.05f) c = Ink(Hex("#1E1E22"));
            c.a = 1f;
            return c;
        }

        static Color EraOrbPixel(float2 p, int era)
        {
            float d = math.distance(p, 0.5f);
            if (d > 0.46f) return Color.clear;
            Color mid, edge;
            switch (era)
            {
                case 2: mid = Hex("#FFE08A"); edge = Hex("#F2C14E"); break;   // luz dourada (sacerdote)
                case 3: mid = Hex("#FFFFFF"); edge = Hex("#C9B8FF"); break;   // luz branca (sacerdote)
                case 4: mid = Hex("#9AF07A"); edge = Hex("#3F8A2A"); break;   // frasco verde (alquimista)
                default: mid = Hex("#A8F0FF"); edge = Hex("#3F7AE8"); break;  // raio (tesla)
            }
            Color c = d < 0.14f ? Color.white : d < 0.3f ? mid : d < 0.4f ? edge : Ink(edge);
            float spark = math.abs(math.sin(math.atan2(p.y - 0.5f, p.x - 0.5f) * (era >= 5 ? 6f : 4f)));
            if (d > 0.28f && spark > (era >= 5 ? 0.85f : 0.93f)) c = Color.white;
            c.a = d > 0.44f ? 0.6f : 1f;
            return c;
        }

        // ---------------------------------------------------------------- soldados do Guardião por era (128×192)
        /// <summary>
        /// Mesma silhueta do soldado da Era 1 (pernas, corpo, cabeça, escudo à frente e arma erguida), com o uniforme
        /// da era: hoplita (2), cavaleiro de cota de malha (3), soldado de casaca (4) e soldado moderno (5).
        /// </summary>
        static void PutPx(ref Color outc, float d, Color c)
        {
            if (d > 0.012f) return;
            Color k = d > -0.02f ? Ink(c) : c;
            k.a = Aa(d - 0.006f, 0.008f);
            outc = Over(outc, k);
        }

        static Color EraSoldierPixel(float2 p, int era)
        {
            Color skin = Hex("#C68B59"), body, legs, helmet, shieldC, shieldRim, weapon;
            switch (era)
            {
                case 2: body = Hex("#A3202F"); legs = Hex("#A8692E"); helmet = Hex("#C9963A"); shieldC = Hex("#C9963A"); shieldRim = Hex("#8A5A20"); weapon = Hex("#8A6438"); break;
                case 3: body = Hex("#8E9298"); legs = Hex("#5E5A57"); helmet = Hex("#A9ADB3"); shieldC = Hex("#2E4A9E"); shieldRim = Hex("#D4AF37"); weapon = Hex("#C9C9CF"); break;
                case 4: body = Hex("#1E3A7A"); legs = Hex("#E8E4DA"); helmet = Hex("#1E1A16"); shieldC = Color.clear; shieldRim = Color.clear; weapon = Hex("#6B4A2A"); break;
                default: body = Hex("#4F5E3A"); legs = Hex("#3E4A2E"); helmet = Hex("#3E4A2E"); shieldC = Color.clear; shieldRim = Color.clear; weapon = Hex("#2E2E32"); break;
            }
            Color outc = Color.clear;
            float2 q = new float2(p.x, p.y * 1.5f);
            PutPx(ref outc, math.max(math.abs(q.x - 0.42f) - 0.06f, math.abs(q.y - 0.12f) - 0.12f), legs);
            PutPx(ref outc, math.max(math.abs(q.x - 0.58f) - 0.06f, math.abs(q.y - 0.12f) - 0.12f), legs);
            // arma: lança (2), espada (3), mosquete (4), fuzil (5) — na mão direita, erguida
            float2 c0 = era == 3 ? new float2(0.8f, 0.55f) : new float2(0.78f, 0.4f);
            float2 c1 = era == 2 ? new float2(0.9f, 1.42f) : era == 3 ? new float2(0.9f, 1.05f) : new float2(0.9f, 1.2f);
            float2 cd = c1 - c0;
            float ct = math.saturate(math.dot(q - c0, cd) / math.dot(cd, cd));
            float wHalf = era == 3 ? 0.025f : era == 2 ? 0.02f : 0.032f;
            PutPx(ref outc, math.length(q - (c0 + cd * ct)) - wHalf, era == 3 ? weapon : ct > 0.8f && era == 2 ? Hex("#C9C9CF") : weapon);
            if (era == 3) PutPx(ref outc, math.max(math.abs(q.x - 0.8f) - 0.07f, math.abs(q.y - 0.6f) - 0.018f), Hex("#D4AF37"));   // guarda da espada
            float2 b = math.abs(q - new float2(0.5f, 0.48f)) - new float2(0.2f, 0.2f);
            PutPx(ref outc, math.length(math.max(b, 0f)) + math.min(math.max(b.x, b.y), 0f) - 0.06f, body);
            if (era == 4 && math.abs(q.x - 0.5f) < 0.03f && q.y > 0.32f && q.y < 0.68f) outc = Over(outc, Hex("#E8E4DA"));   // cruzado branco
            PutPx(ref outc, math.distance(q, new float2(0.52f, 0.95f)) - 0.22f, skin);
            // capacete / chapéu
            switch (era)
            {
                case 2: PutPx(ref outc, math.max(math.distance(q, new float2(0.52f, 1.0f)) - 0.24f, 0.93f - q.y), helmet);
                        PutPx(ref outc, math.max(math.abs(q.x - 0.52f) - 0.03f, math.abs(q.y - 1.27f) - 0.06f), Hex("#A3202F")); break;   // crista
                case 3: PutPx(ref outc, math.max(math.distance(q, new float2(0.52f, 0.98f)) - 0.25f, 0.88f - q.y), helmet);
                        PutPx(ref outc, math.max(math.abs(q.x - 0.55f) - 0.12f, math.abs(q.y - 0.93f) - 0.015f), Hex("#1E1A16")); break;   // viseira
                case 4: PutPx(ref outc, math.max(math.abs(q.x - 0.52f) - 0.17f, math.abs(q.y - 1.2f) - 0.1f), helmet); break;            // barretina
                default: PutPx(ref outc, math.max(math.distance(q, new float2(0.52f, 1.0f)) - 0.25f, 0.95f - q.y), helmet); break;       // capacete
            }
            if (math.distance(q, new float2(0.6f, 0.93f)) < 0.03f) outc = Hex("#1E1A16");   // olho
            if (shieldC.a > 0f)
            {
                float sd = era == 3 ? math.max(math.abs(q.x - 0.32f) - 0.15f, math.abs(q.y - 0.52f) - 0.2f + math.max(0f, 0.4f - q.y)) :
                                      math.distance(q, new float2(0.32f, 0.5f)) - 0.21f;
                PutPx(ref outc, sd, shieldRim);
                if (sd < -0.045f) outc = Over(outc, shieldC);
                if (era == 2 && math.distance(q, new float2(0.32f, 0.5f)) < 0.06f) outc = Over(outc, Hex("#A3202F"));
            }
            return outc;
        }

        // ---------------------------------------------------------------- Era 2 · Antiguidade
        static Color ObeliskPixel(float2 p)
        {
            // fuste afinando + piramidião dourado; hieróglifos em lápis-lazúli
            float half = math.lerp(0.13f, 0.08f, math.saturate(p.y / 0.86f));
            float shaft = math.max(math.abs(p.x - 0.5f) - half, math.max(-p.y + 0.02f, p.y - 0.86f));
            float tip = Tri(p, new float2(0.42f, 0.86f), new float2(0.58f, 0.86f), new float2(0.5f, 0.97f));
            float d = math.min(shaft, tip);
            if (d > 0.01f) return Color.clear;
            Color c = tip < 0f ? Hex("#F2C14E") : Color.Lerp(Hex("#E3B878"), Hex("#C99A5A"), math.saturate((p.x - 0.45f) * 5f));
            if (shaft < 0f && math.abs(p.x - 0.5f) < 0.035f && p.y > 0.15f && p.y < 0.8f && math.frac(p.y * 22f) < 0.45f) c = Hex("#2E4A9E");
            return Outlined(c, d);
        }

        static Color ColumnPixel(float2 p)
        {
            // coluna grega de mármore: base, fuste canelado, capitel e um pedaço de arquitrave
            float baseB = Box(p, new float2(0.5f, 0.05f), new float2(0.2f, 0.035f), 0.005f);
            float shaft = Box(p, new float2(0.5f, 0.45f), new float2(0.11f, 0.37f), 0f);
            float cap = Box(p, new float2(0.5f, 0.86f), new float2(0.19f, 0.035f), 0.01f);
            float lintel = Box(p, new float2(0.5f, 0.93f), new float2(0.26f, 0.035f), 0f);
            float d = math.min(math.min(baseB, shaft), math.min(cap, lintel));
            if (d > 0.01f) return Color.clear;
            Color marble = Hex("#F3EFE6");
            Color c = marble;
            if (shaft < 0f && math.frac((p.x - 0.39f) * 22f) < 0.25f) c = Hex("#D8D2C4");   // caneluras
            if (lintel < 0f && math.abs(p.y - 0.93f) < 0.01f) c = Hex("#6B2D6B");             // faixa púrpura
            return Outlined(c, d);
        }

        static Color AmphoraPixel(float2 p)
        {
            float2 q = new float2(p.x, p.y);
            float body = math.distance(new float2((q.x - 0.5f) * 1.25f, q.y - 0.42f), float2.zero) - 0.3f;
            float neck = Box(p, new float2(0.5f, 0.78f), new float2(0.07f, 0.1f), 0f);
            float lip = Box(p, new float2(0.5f, 0.88f), new float2(0.11f, 0.02f), 0.01f);
            float handles = math.min(math.abs(math.distance(p, new float2(0.34f, 0.72f)) - 0.08f) - 0.018f,
                                     math.abs(math.distance(p, new float2(0.66f, 0.72f)) - 0.08f) - 0.018f);
            float foot = Box(p, new float2(0.5f, 0.1f), new float2(0.08f, 0.04f), 0f);
            float d = math.min(math.min(body, neck), math.min(math.min(lip, foot), handles));
            if (d > 0.01f || p.y < 0.02f) return Color.clear;
            Color c = Hex("#C0652E");
            if (body < 0f && math.abs(p.y - 0.45f) < 0.06f) c = Hex("#1E1A16");                // faixa de figuras negras
            return Outlined(c, d);
        }

        // ---------------------------------------------------------------- Era 3 · Idade Média
        static Color CastleTowerPixel(float2 p)
        {
            float body = Box(p, new float2(0.5f, 0.4f), new float2(0.22f, 0.38f), 0f);
            float top = Box(p, new float2(0.5f, 0.82f), new float2(0.27f, 0.05f), 0f);
            bool merlon = p.y > 0.87f && p.y < 0.95f && math.abs(p.x - 0.5f) < 0.27f && math.frac((p.x - 0.23f) * 9.3f) < 0.55f;
            float d = math.min(body, top);
            if (merlon) d = math.min(d, -0.02f);
            if (d > 0.01f) return Color.clear;
            Color c = Color.Lerp(Hex("#9A968E"), Hex("#7A766E"), math.saturate((p.x - 0.4f) * 3f));
            if (body < 0f && (math.frac(p.y * 14f) < 0.08f || math.frac(p.x * 7f + math.floor(p.y * 14f) * 0.5f) < 0.06f)) c = Hex("#5E5A52");   // pedras
            if (Box(p, new float2(0.5f, 0.12f), new float2(0.07f, 0.1f), 0.04f) < 0f) c = Hex("#3A2A1E");   // portão
            if (Box(p, new float2(0.5f, 0.6f), new float2(0.025f, 0.06f), 0.01f) < 0f) c = Hex("#1E1A16");   // seteira
            return Outlined(c, d);
        }

        static Color BannerPixel(float2 p)
        {
            float pole = Box(p, new float2(0.3f, 0.48f), new float2(0.018f, 0.46f), 0f);
            float flag = math.max(Box(p, new float2(0.52f, 0.72f), new float2(0.2f, 0.18f), 0f),
                                  -Tri(p, new float2(0.52f, 0.54f), new float2(0.72f, 0.54f), new float2(0.72f, 0.64f)) - 0f);
            bool notch = Tri(p, new float2(0.6f, 0.54f), new float2(0.73f, 0.54f), new float2(0.73f, 0.66f)) < 0f;
            float d = math.min(pole, notch ? 1f : flag);
            if (d > 0.01f) return Color.clear;
            Color c = pole < 0f ? Hex("#6B4A2A") : Hex("#A3202F");
            if (!(pole < 0f) && math.distance(p, new float2(0.5f, 0.74f)) < 0.07f) c = Hex("#F2C14E");   // brasão
            return Outlined(c, d);
        }

        static Color HaystackPixel(float2 p)
        {
            float d = math.distance(new float2((p.x - 0.5f) * 0.9f, p.y - 0.05f), float2.zero) - 0.42f;
            if (d > 0.01f || p.y < 0.03f) return Color.clear;
            Color c = math.frac(p.x * 18f + p.y * 6f) < 0.3f ? Hex("#C9A04A") : Hex("#E0BE68");
            return Outlined(c, d);
        }

        // ---------------------------------------------------------------- Era 4 · Idade Moderna
        static Color WindmillPixel(float2 p)
        {
            float body = Tri(p, new float2(0.3f, 0.02f), new float2(0.7f, 0.02f), new float2(0.5f, 0.68f));
            float roof = Tri(p, new float2(0.38f, 0.56f), new float2(0.62f, 0.56f), new float2(0.5f, 0.72f));
            float2 hub = new float2(0.5f, 0.6f);
            float blades = 1f;
            for (int k = 0; k < 4; k++)
            {
                float a = math.radians(30f + 90f * k);
                float2 dir = new float2(math.cos(a), math.sin(a));
                float2 v = p - hub;
                float s = math.dot(v, dir), off = math.abs(v.x * dir.y - v.y * dir.x);
                if (s > 0.02f && s < 0.38f && off < 0.045f) blades = math.min(blades, off - 0.045f);
            }
            float d = math.min(math.min(body, roof), blades);
            if (d > 0.01f) return Color.clear;
            Color c = blades < 0f ? (math.frac(math.length(p - hub) * 18f) < 0.5f ? Hex("#E8DCC0") : Hex("#8A6A40"))
                    : roof < 0f ? Hex("#6B3A2A") : Hex("#D8C8A8");
            if (body < 0f && Box(p, new float2(0.5f, 0.1f), new float2(0.05f, 0.08f), 0.03f) < 0f) c = Hex("#4A3222");
            return Outlined(c, d);
        }

        static Color ClockTowerPixel(float2 p)
        {
            float body = Box(p, new float2(0.5f, 0.38f), new float2(0.16f, 0.36f), 0f);
            float roof = Tri(p, new float2(0.3f, 0.74f), new float2(0.7f, 0.74f), new float2(0.5f, 0.98f));
            float d = math.min(body, roof);
            if (d > 0.01f) return Color.clear;
            Color c = roof < 0f ? Hex("#2E5A4A") : Hex("#B07A5A");
            float2 clockC = new float2(0.5f, 0.6f);
            float cd = math.distance(p, clockC);
            if (cd < 0.1f)
            {
                c = Hex("#F3EFE6");
                float2 v = p - clockC;
                if ((math.abs(v.x) < 0.012f && v.y > 0f && v.y < 0.08f) || (math.abs(v.y) < 0.012f && v.x > 0f && v.x < 0.06f)) c = Hex("#1E1A16");
                if (cd > 0.085f) c = Hex("#D4AF37");
            }
            if (body < 0f && math.frac(p.y * 12f) < 0.06f) c = Hex("#8A5A40");
            return Outlined(c, math.min(d, cd < 0.1f ? -0.02f : d));
        }

        static Color BarrelPixel(float2 p)
        {
            float d = Box(p, new float2(0.5f, 0.32f), new float2(0.26f - 0.08f * math.abs(p.y - 0.32f) * 3f, 0.3f), 0.02f);
            if (d > 0.01f) return Color.clear;
            Color c = math.frac(p.x * 10f) < 0.15f ? Hex("#6B4A2A") : Hex("#9A6A3A");
            if (math.abs(p.y - 0.12f) < 0.025f || math.abs(p.y - 0.52f) < 0.025f) c = Hex("#4A4A52");   // aros
            return Outlined(c, d);
        }

        // ---------------------------------------------------------------- Era 5 · Contemporânea & Futuro
        static Color ChimneyPixel(float2 p)
        {
            float stack = Box(p, new float2(0.42f, 0.4f), new float2(0.1f - 0.03f * p.y, 0.38f), 0f);
            float shed = Box(p, new float2(0.6f, 0.12f), new float2(0.28f, 0.1f), 0f);
            float smoke = 1f;
            for (int k = 0; k < 3; k++)
                smoke = math.min(smoke, math.distance(p, new float2(0.45f + 0.08f * k, 0.84f + 0.05f * k)) - (0.07f + 0.02f * k));
            float d = math.min(math.min(stack, shed), smoke);
            if (d > 0.01f) return Color.clear;
            Color c = smoke < 0f && stack >= 0f ? new Color(0.55f, 0.55f, 0.58f, 1f)
                    : shed < 0f ? Hex("#6E6A5E") : Hex("#8A3A2A");
            if (stack < 0f && math.frac(p.y * 20f) < 0.1f) c = Hex("#5A2A1E");
            if (stack < 0f && math.abs(p.y - 0.7f) < 0.02f) c = Hex("#E0D8C8");   // faixa branca
            if (smoke < 0f && stack >= 0f) { c.a = 1f; return d > -0.012f ? Color.Lerp(c, Ink(c), 0.4f) : c; }
            return Outlined(c, d);
        }

        static Color RadioMastPixel(float2 p)
        {
            float halfW = math.lerp(0.16f, 0.02f, math.saturate(p.y / 0.92f));
            float frame = math.min(math.abs(math.abs(p.x - 0.5f) - halfW) - 0.012f, 1f);
            bool inside = math.abs(p.x - 0.5f) < halfW && p.y < 0.92f;
            float lattice = inside ? math.abs(math.frac((p.y + math.abs(p.x - 0.5f)) * 9f) - 0.5f) * 2f / 9f - 0.008f : 1f;
            float light = math.distance(p, new float2(0.5f, 0.95f)) - 0.03f;
            float d = math.min(math.min(p.y < 0.92f ? frame : 1f, lattice), light);
            if (d > 0.008f || p.y < 0.01f) return Color.clear;
            Color c = light < 0f ? Hex("#E0369B") : math.frac(p.y * 6f) < 0.5f ? Hex("#C8102E") : Hex("#F2F2F2");
            c.a = 1f;
            return d > -0.006f ? Ink(c) : c;
        }

        static Color CratesPixel(float2 p)
        {
            float a = Box(p, new float2(0.36f, 0.2f), new float2(0.18f, 0.18f), 0f);
            float b = Box(p, new float2(0.66f, 0.17f), new float2(0.14f, 0.15f), 0f);
            float c2 = Box(p, new float2(0.46f, 0.52f), new float2(0.14f, 0.14f), 0f);
            float d = math.min(math.min(a, b), c2);
            if (d > 0.01f) return Color.clear;
            Color c = Hex("#5A6A4A");
            if (math.frac(p.x * 12f) < 0.1f) c = Hex("#3A4A2E");
            if (c2 < 0f && math.abs(p.y - 0.52f) < 0.03f && math.abs(p.x - 0.46f) < 0.08f) c = Hex("#E0B020");   // faixa de aviso
            return Outlined(c, d);
        }
    }
}

// Efeitos das habilidades dos heróis (30/11): raízes da Gara (Raízes do Sedentarismo) e a onda genérica dos outros
// heróis, até cada um ganhar o seu. Texturas desenhadas uma vez no carregamento; no combate só escala e
// MaterialPropertyBlock (zero GC).
using Unity.Mathematics;
using UnityEngine;

namespace ChronoDefense.UI
{
    public sealed partial class ArtLibrary
    {
        /// <summary>Raiz saindo do chão (quad em pé, pivô na base).</summary>
        public Material RootSpikeMaterial { get; private set; }
        /// <summary>Terra revolvida com brotos, no chão sob as raízes (QuadXZ).</summary>
        public Material RootGroundMaterial { get; private set; }
        /// <summary>Anel de onda no chão, branco: a cor da era entra por _BaseColor (MaterialPropertyBlock).</summary>
        public Material ShockRingMaterial { get; private set; }
        /// <summary>Poeira e terra rachada no impacto da pedra (QuadXZ). O alfa cai do miolo para a borda:
        /// baixar o alfa de _BaseColor (MaterialPropertyBlock) desfaz a poeira de fora para dentro.</summary>
        public Material ImpactDustMaterial { get; private set; }

        void BuildSkillVfx()
        {
            RootSpikeMaterial = Own(InstancedUnlit(Own(DrawTexture(64, 160, RootSpikePixel)), "MAT_Vfx_RootSpike"));
            RootSpikeMaterial.SetFloat("_Cull", 0f);
            RootGroundMaterial = Own(InstancedUnlit(Own(DrawTexture(256, 256, RootGroundPixel)), "MAT_Vfx_RootGround"));
            RootGroundMaterial.SetFloat("_Cull", 0f);
            ShockRingMaterial = Own(InstancedUnlit(Own(DrawTexture(256, 256, ShockRingPixel)), "MAT_Vfx_ShockRing"));
            ShockRingMaterial.SetFloat("_Cull", 0f);
            ImpactDustMaterial = Own(InstancedUnlit(Own(DrawTexture(256, 256, ImpactDustPixel)), "MAT_Vfx_ImpactDust"));
            ImpactDustMaterial.SetFloat("_Cull", 0f);
        }

        /// <summary>Marca de pedrada: rachaduras escuras no meio e tufos de poeira em volta, borda irregular.</summary>
        static Color ImpactDustPixel(float2 p)
        {
            float2 q = p - 0.5f;
            float d = math.length(q) * 2f;                 // 0 no centro, 1 na borda do quad
            float ang = math.atan2(q.y, q.x);
            float edge = 0.92f + 0.06f * math.sin(ang * 7f) + 0.03f * math.sin(ang * 13f + 1f);
            if (d > edge) return Color.clear;
            float n = VNoise(p * 10f, 4);
            Color c = Color.Lerp(Hex("#8A6A45"), Hex("#C9A77A"), n);                  // poeira
            float clump = VNoise(p * 22f, 11);
            if (clump > 0.62f) c = Color.Lerp(c, Hex("#E3CFA8"), 0.6f);               // tufos claros
            if (d < 0.38f)
            {
                c = Color.Lerp(Hex("#4A3522"), Hex("#6B4E33"), n);                     // chão afundado
                float crack = math.abs(math.frac(ang * 1.1f + n * 0.8f) - 0.5f);
                if (crack < 0.06f) c = Hex("#2A1C10");                                 // rachaduras
            }
            // alfa: 1 no miolo, caindo para a borda, com ruído para a poeira se desfazer em tufos
            c.a = math.saturate(1.05f - d * 0.75f + (clump - 0.5f) * 0.5f);
            return c;
        }

        /// <summary>Raiz grossa e torta, afinando para cima, com casca escura, veio claro e duas folhinhas verdes.</summary>
        static Color RootSpikePixel(float2 p)
        {
            float bend = 0.08f * math.sin(p.y * 5.5f) * p.y;                       // curva de raiz
            float half = math.lerp(0.36f, 0.03f, math.pow(p.y, 0.8f));             // grossa na base, ponta fina
            float x = p.x - 0.5f - bend;
            Color c = Color.clear;
            float d = math.abs(x) - half;
            if (d < 0.02f)
            {
                float n = VNoise(new float2(p.x * 6f, p.y * 14f), 6);
                c = Color.Lerp(Hex("#3B2414"), Hex("#6B4426"), n);                 // casca
                if (math.abs(x + half * 0.3f) < half * 0.18f) c = Color.Lerp(c, Hex("#9C7246"), 0.7f);   // veio claro
                if (d > -0.02f) c = Ink(Hex("#3B2414"));                               // contorno
                c.a = Aa(d, 0.01f);
            }
            // folhinhas
            for (int k = 0; k < 2; k++)
            {
                float2 at = new float2(0.5f + (k == 0 ? -1f : 1f) * 0.16f, 0.48f + 0.2f * k);
                float2 q = (p - at) * new float2(k == 0 ? 1f : -1f, 1f);
                float2 r = new float2(q.x * 0.8f + q.y * 0.6f, -q.x * 0.6f + q.y * 0.8f);   // folha inclinada
                float leaf = math.length(r / new float2(0.13f, 0.05f)) - 1f;
                if (leaf < 0f)
                {
                    Color g = Color.Lerp(Hex("#4E8F2E"), Hex("#8BCB4A"), math.saturate(0.5f - r.y * 6f));
                    if (leaf > -0.25f) g = Ink(Hex("#2F5A1C"));
                    g.a = 1f;
                    c = g;
                }
            }
            return c;
        }

        /// <summary>Terra revolvida em círculo, com sulcos, pedrinhas e brotos; borda irregular.</summary>
        static Color RootGroundPixel(float2 p)
        {
            float2 q = p - 0.5f;
            float ang = math.atan2(q.y, q.x);
            float edge = 0.46f + 0.025f * math.sin(ang * 9f) + 0.015f * math.sin(ang * 17f + 2f);
            float d = math.length(q);
            if (d > edge) return Color.clear;
            float n = VNoise(p * 9f, 9);
            Color c = Color.Lerp(Hex("#3A2A1A"), Hex("#5C4129"), n);                   // terra
            float furrow = math.abs(math.frac(d * 14f + n * 0.4f) - 0.5f);
            if (furrow < 0.08f) c = Color.Lerp(c, Hex("#24180E"), 0.6f);               // sulcos em anel
            float h = Hash(math.floor(p * 36f));
            if (h > 0.975f) c = Hex("#8A7A66");                                        // pedrinhas
            else if (h > 0.955f && d < edge - 0.06f) c = Hex("#7BC043");               // brotos
            if (d > edge - 0.04f) c = Color.Lerp(c, Hex("#7BC043"), 0.5f);             // borda verde
            c.a = Aa(d - edge, 0.01f);
            return c;
        }

        /// <summary>Anel claro com borda forte por fora e brilho caindo para dentro (onda de choque).</summary>
        static Color ShockRingPixel(float2 p)
        {
            float d = math.length(p - 0.5f) * 2f;          // 0 no centro, 1 na borda do quad
            if (d > 0.97f || d < 0.72f) return Color.clear;
            float t = (d - 0.72f) / 0.25f;                 // 0 por dentro → 1 por fora
            Color c = Color.Lerp(new Color(1f, 1f, 1f, 1f), new Color(0.85f, 0.85f, 0.85f, 1f), t);
            float sparks = Hash(math.floor(p * 48f));
            c.a = t > 0.15f || sparks > 0.6f ? 1f : 0f;    // recorte (alpha test): miolo pontilhado, borda cheia
            return c;
        }
    }
}

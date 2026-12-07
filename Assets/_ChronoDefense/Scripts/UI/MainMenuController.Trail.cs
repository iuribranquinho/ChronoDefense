// Seleção de fase no visual do menu inicial (01/12). O hub (MenuHub) não muda: esta tela usa a mesma aldeia pintada
// (Hub/MENU_Hub_Bg), os painéis azul-aço com borda dourada e o botão verde redondo do JOGAR. As 10 fases do capítulo
// viram uma trilha de terra com medalhões (o 10, de chefe, maior e vermelho); à direita, o painel da fase escolhida
// com nome, miniatura do mapa, estrelas e JOGAR. A pintura antiga (Menu/MENU_E1_Main) fica só como reserva.
using ChronoDefense.Core;
using ChronoDefense.Data;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ChronoDefense.UI
{
    public sealed partial class MainMenuController
    {
        // cores do hub (MenuHub): azul-aço, borda dourada, madeira, verde do JOGAR
        static readonly Color HubPanel = new Color32(32, 52, 82, 235), HubEdge = new Color32(214, 170, 70, 255);
        static readonly Color HubSteel = new Color32(52, 86, 128, 255), HubSteelDark = new Color32(24, 38, 60, 255);
        static readonly Color HubWon = new Color32(64, 132, 46, 255), HubBoss = new Color32(170, 44, 36, 255);
        static readonly Color HubGold = new Color32(255, 204, 51, 255), HubDirt = new Color32(196, 150, 92, 255);
        static readonly Color HubText = new Color32(255, 246, 226, 255);

        /// <summary>Centro de cada medalhão (px num quadro de 1180 × 900, origem embaixo à esquerda): trilha em S.</summary>
        static readonly Vector2[] TrailNodes =
        {
            new Vector2(150, 110), new Vector2(390, 90), new Vector2(620, 170), new Vector2(520, 330), new Vector2(280, 390),
            new Vector2(330, 570), new Vector2(580, 560), new Vector2(820, 470), new Vector2(1010, 600), new Vector2(780, 735),
        };

        bool _trail;
        RectTransform _trailRoot;

        /// <summary>Tem a arte do hub? Então a seleção usa o visual novo.</summary>
        static bool CanBuildTrail => UiArt.HubBackground != null;

        void BuildTrail(RectTransform sagaRoot)
        {
            _trail = true;
            _trailRoot = sagaRoot;

            // fundo: a mesma aldeia do menu inicial, cobrindo a tela, um pouco mais escura para os painéis saltarem
            var bg = New("TrailBackground", sagaRoot);
            Stretch(bg);
            var bgImg = bg.gameObject.AddComponent<RawImage>();
            bgImg.texture = UiArt.HubBackground;
            bgImg.color = EraTint * 0.82f + new Color(0f, 0f, 0f, 0.18f);
            bgImg.raycastTarget = false;
            var fit = bg.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = (float)UiArt.HubBackground.width / UiArt.HubBackground.height;
            var shade = New("Shade", sagaRoot);
            Stretch(shade);
            var shadeImg = shade.gameObject.AddComponent<RawImage>();
            shadeImg.texture = Own(MakeGradient(new Color(0f, 0f, 0f, 0.05f), new Color(0.02f, 0.04f, 0.08f, 0.55f)));
            shadeImg.raycastTarget = false;

            // trilha de terra + medalhões, no lado esquerdo
            var area = New("Trail", sagaRoot);
            area.anchorMin = area.anchorMax = area.pivot = new Vector2(0f, 0f);
            area.anchoredPosition = new Vector2(40f, 40f);
            area.sizeDelta = new Vector2(1180f, 900f);
            for (int i = 0; i + 1 < TrailNodes.Length; i++) TrailSegment(area, TrailNodes[i], TrailNodes[i + 1], i);

            _stones = new RectTransform[10];
            _rings = new RectTransform[10];
            for (int i = 0; i < 10; i++) TrailMedal(area, i);

            BuildTrailPanel(sagaRoot);
            TrailTopBar(sagaRoot);
        }

        /// <summary>Pegadas de terra entre dois medalhões (curvinha para não ficar reta).</summary>
        void TrailSegment(RectTransform area, Vector2 a, Vector2 b, int index)
        {
            Vector2 mid = (a + b) * 0.5f + new Vector2(-(b - a).y, (b - a).x).normalized * (index % 2 == 0 ? 28f : -28f);
            const int dots = 7;
            for (int k = 1; k < dots; k++)
            {
                float t = k / (float)dots;
                Vector2 p = (1 - t) * (1 - t) * a + 2 * (1 - t) * t * mid + t * t * b;
                var d = New("Step", area);
                d.anchorMin = d.anchorMax = Vector2.zero;
                d.pivot = new Vector2(0.5f, 0.5f);
                d.anchoredPosition = p;
                float s = k % 2 == 0 ? 22f : 17f;
                d.sizeDelta = new Vector2(s, s * 0.8f);
                var img = d.gameObject.AddComponent<Image>();
                img.sprite = _circle;
                img.color = HubDirt;
                img.raycastTarget = false;
                var o = d.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(0.27f, 0.17f, 0.08f, 0.9f);
                o.effectDistance = new Vector2(2f, -2f);
            }
        }

        /// <summary>Medalhão da fase: aro dourado, miolo azul-aço (verde se vencida, vermelho no chefe), número e estrelas.</summary>
        void TrailMedal(RectTransform area, int i)
        {
            LevelDataSO level = _levels[i];
            bool boss = i == 9 || (level != null && level.Boss != null);
            int stars = GameSession.BestStars(level);
            float size = boss ? 170f : 128f;
            Vector2 c = TrailNodes[i];

            // brilho da fase escolhida (atrás)
            var ring = New("Glow" + (i + 1), area);
            ring.anchorMin = ring.anchorMax = Vector2.zero;
            ring.pivot = new Vector2(0.5f, 0.5f);
            ring.anchoredPosition = c;
            ring.sizeDelta = new Vector2(size * 1.45f, size * 1.45f);
            var glow = ring.gameObject.AddComponent<Image>();
            glow.sprite = _circle;
            glow.color = new Color(1f, 0.85f, 0.3f, 0.45f);
            glow.raycastTarget = false;
            ring.gameObject.SetActive(false);
            _rings[i] = ring;

            var medal = New("Fase" + (i + 1), area);
            medal.anchorMin = medal.anchorMax = Vector2.zero;
            medal.pivot = new Vector2(0.5f, 0.5f);
            medal.anchoredPosition = c;
            medal.sizeDelta = new Vector2(size, size);
            var rim = medal.gameObject.AddComponent<Image>();
            rim.sprite = _circle;
            rim.color = HubEdge;
            var shadow = medal.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            shadow.effectDistance = new Vector2(0f, -8f);
            var btn = medal.gameObject.AddComponent<Button>();
            btn.targetGraphic = rim;
            int index = i;
            btn.onClick.AddListener(() => SelectLevel(index));
            btn.interactable = level != null;

            var inner = New("Inner", medal);
            inner.anchorMin = new Vector2(0.1f, 0.1f);
            inner.anchorMax = new Vector2(0.9f, 0.9f);
            inner.offsetMin = inner.offsetMax = Vector2.zero;
            var fill = inner.gameObject.AddComponent<Image>();
            fill.sprite = _circle;
            fill.color = level == null ? HubSteelDark : boss ? HubBoss : stars > 0 ? HubWon : HubSteel;
            fill.raycastTarget = false;
            // reflexo de vidro (como os botões redondos do hub)
            var gloss = New("Gloss", inner);
            gloss.anchorMin = new Vector2(0.18f, 0.52f);
            gloss.anchorMax = new Vector2(0.82f, 0.9f);
            gloss.offsetMin = gloss.offsetMax = Vector2.zero;
            var gl = gloss.gameObject.AddComponent<Image>();
            gl.sprite = _circle;
            gl.color = new Color(1f, 1f, 1f, 0.16f);
            gl.raycastTarget = false;

            var num = AddText(New("Num", medal), ((_chapter - 1) * 10 + i + 1).ToString(), boss ? 58f : 50f, HubText);
            Stretch((RectTransform)num.transform);
            num.outlineWidth = 0.28f;

            if (boss)
            {
                var tag = New("BossTag", medal);
                tag.anchorMin = tag.anchorMax = new Vector2(0.5f, 1f);
                tag.pivot = new Vector2(0.5f, 0f);
                tag.anchoredPosition = new Vector2(0f, -10f);
                tag.sizeDelta = new Vector2(132f, 40f);
                var ti = tag.gameObject.AddComponent<Image>();
                ti.sprite = _rounded;
                ti.type = Image.Type.Sliced;
                ti.color = HubEdge;
                ti.raycastTarget = false;
                var tt = AddText(New("Text", tag), "CHEFE", 26f, new Color32(70, 20, 10, 255));
                Stretch((RectTransform)tt.transform);
                tt.outlineWidth = 0f;
            }

            // 3 estrelas embaixo
            for (int k = 0; k < 3; k++)
            {
                var s = New("Star", medal);
                s.anchorMin = s.anchorMax = new Vector2(0.5f, 0f);
                s.pivot = new Vector2(0.5f, 0.5f);
                s.anchoredPosition = new Vector2((k - 1) * 34f, -8f + (k == 1 ? -6f : 0f));
                s.sizeDelta = new Vector2(36f, 36f);
                var si = s.gameObject.AddComponent<Image>();
                si.sprite = _star;
                si.color = k < stars ? HubGold : new Color(0.16f, 0.13f, 0.1f, 0.95f);
                si.raycastTarget = false;
            }
            _stones[i] = medal;
        }

        /// <summary>Painel da fase à direita: azul-aço, borda dourada, miniatura emoldurada, estrelas e JOGAR redondo.</summary>
        void BuildTrailPanel(RectTransform sagaRoot)
        {
            var panel = New("LevelPanel", sagaRoot);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(1f, 0.5f);
            panel.anchoredPosition = new Vector2(-40f, -50f);
            panel.sizeDelta = new Vector2(640f, 860f);
            var img = panel.gameObject.AddComponent<Image>();
            img.sprite = _rounded;
            img.type = Image.Type.Sliced;
            img.color = HubPanel;
            var edge = panel.gameObject.AddComponent<Outline>();
            edge.effectColor = HubEdge;
            edge.effectDistance = new Vector2(5f, -5f);
            var sh = panel.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.5f);
            sh.effectDistance = new Vector2(0f, -10f);

            // faixa do título
            var ribbon = New("Ribbon", panel);
            ribbon.anchorMin = new Vector2(0f, 1f);
            ribbon.anchorMax = new Vector2(1f, 1f);
            ribbon.pivot = new Vector2(0.5f, 1f);
            ribbon.anchoredPosition = new Vector2(0f, 0f);
            ribbon.sizeDelta = new Vector2(0f, 150f);
            var rb = ribbon.gameObject.AddComponent<Image>();
            rb.sprite = _rounded;
            rb.type = Image.Type.Sliced;
            rb.color = HubSteelDark;
            rb.raycastTarget = false;
            _selTitle = MakeText(ribbon, "", 64f, HubText, new Vector2(0.5f, 1f), new Vector2(0f, -14f), new Vector2(600f, 76f));
            _selMap = MakeText(ribbon, "", 34f, HubGold, new Vector2(0.5f, 1f), new Vector2(0f, -88f), new Vector2(600f, 46f));
            _selMap.enableAutoSizing = true;
            _selMap.fontSizeMin = 20f;
            _selMap.fontSizeMax = 34f;

            // miniatura com moldura dourada
            _thumbW = 560;
            _thumbH = 320;
            var frame = New("ThumbFrame", panel);
            frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(0.5f, 1f);
            frame.anchoredPosition = new Vector2(0f, -176f);
            frame.sizeDelta = new Vector2(_thumbW + 20f, _thumbH + 20f);
            var fr = frame.gameObject.AddComponent<Image>();
            fr.sprite = _rounded;
            fr.type = Image.Type.Sliced;
            fr.color = HubEdge;
            fr.raycastTarget = false;
            var inner = New("Thumb", frame);
            inner.anchorMin = inner.anchorMax = inner.pivot = new Vector2(0.5f, 0.5f);
            inner.sizeDelta = new Vector2(_thumbW, _thumbH);
            _thumbGround = inner.gameObject.AddComponent<RawImage>();
            _thumbGround.raycastTarget = false;
            _thumbGround.enabled = false;
            var thumb = New("Path", inner);
            Stretch(thumb);
            _selThumb = thumb.gameObject.AddComponent<RawImage>();
            _selThumb.raycastTarget = false;
            var badge = New("Boss", frame);
            badge.anchorMin = badge.anchorMax = badge.pivot = new Vector2(1f, 1f);
            badge.anchoredPosition = new Vector2(-18f, -18f);
            badge.sizeDelta = new Vector2(140f, 46f);
            var bimg = badge.gameObject.AddComponent<Image>();
            bimg.sprite = _rounded;
            bimg.type = Image.Type.Sliced;
            bimg.color = Red;
            bimg.raycastTarget = false;
            Stretch((RectTransform)AddText(New("Text", badge), "CHEFE", 30, Color.white).transform);
            _selBoss = badge.gameObject;

            // estrelas grandes
            _selStars = new Image[3];
            for (int k = 0; k < 3; k++)
            {
                var s = New("SelStar", panel);
                s.anchorMin = s.anchorMax = s.pivot = new Vector2(0.5f, 1f);
                s.anchoredPosition = new Vector2((k - 1) * 92f, -530f - (k == 1 ? 0f : 10f));
                s.sizeDelta = new Vector2(k == 1 ? 86f : 72f, k == 1 ? 86f : 72f);
                _selStars[k] = s.gameObject.AddComponent<Image>();
                _selStars[k].sprite = _star;
                _selStars[k].raycastTarget = false;
            }

            // JOGAR: o mesmo botão verde redondo do menu inicial
            Texture2D playTex = UiArt.Get("Hub/HUB_Play");
            var play = New("Play", panel);
            play.anchorMin = play.anchorMax = play.pivot = new Vector2(0.5f, 0f);
            play.anchoredPosition = new Vector2(-130f, 64f);
            play.sizeDelta = new Vector2(190f, 190f);
            Graphic pg;
            if (playTex != null)
            {
                var pr = play.gameObject.AddComponent<RawImage>();
                pr.texture = playTex;
                pg = pr;
            }
            else
            {
                var pi = play.gameObject.AddComponent<Image>();
                pi.sprite = _circle;
                pi.color = Green;
                pg = pi;
            }
            var pb = play.gameObject.AddComponent<Button>();
            pb.targetGraphic = pg;
            pb.onClick.AddListener(() => { if (_selected >= 0) Play(_levels[_selected]); });
            var playLabel = MakeText(panel, "JOGAR", 68f, HubText, new Vector2(0.5f, 0f), new Vector2(92f, 122f), new Vector2(260f, 80f), true);
            playLabel.outlineWidth = 0.32f;

            // atalhos pequenos: fase de teste e sair
            var test = MakeButton(panel, "Fase de teste", new Vector2(0f, 0f), new Vector2(26f, 14f), new Vector2(280f, 40f), HubSteel, () => Play(TestLevel));
            test.GetComponentInChildren<TMP_Text>().fontSize = 24f;
            test.interactable = TestLevel != null;
            test.gameObject.SetActive(Debug.isDebugBuild);   // fase de teste só em build de teste (QA 03/12)
            var quit = MakeButton(panel, "Sair do jogo", new Vector2(1f, 0f), new Vector2(-306f, 14f), new Vector2(280f, 40f), Red, Application.Quit);
            quit.GetComponentInChildren<TMP_Text>().fontSize = 24f;

            _toast = MakeText(sagaRoot, "", 32f, Color.white, new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(1200f, 50f));
            _toast.gameObject.SetActive(false);
        }

        /// <summary>Topo: VOLTAR redondo, placa do capítulo com setas, placa da era e engrenagem (como no hub).</summary>
        void TrailTopBar(RectTransform sagaRoot)
        {
            // placa do capítulo (no lugar da barra de madeira antiga)
            var plate = New("ChapterPlate", sagaRoot);
            plate.anchorMin = plate.anchorMax = plate.pivot = new Vector2(0.5f, 1f);
            plate.anchoredPosition = new Vector2(-200f, -22f);
            plate.sizeDelta = new Vector2(760f, 104f);
            var pi = plate.gameObject.AddComponent<Image>();
            pi.sprite = _rounded;
            pi.type = Image.Type.Sliced;
            pi.color = HubPanel;
            var po = plate.gameObject.AddComponent<Outline>();
            po.effectColor = HubEdge;
            po.effectDistance = new Vector2(4f, -4f);
            var cap = MakeText(plate, "CAPÍTULO " + _chapter, 26f, HubGold, new Vector2(0.5f, 1f), new Vector2(0f, -8f), new Vector2(560f, 34f));
            cap.outlineWidth = 0.2f;
            var sub = MakeText(plate, SubBiome(_chapter), 44f, HubText, new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(560f, 56f));
            sub.enableAutoSizing = true;
            sub.fontSizeMin = 26f;
            sub.fontSizeMax = 44f;
            var prev = RoundGold(plate, "<", new Vector2(0f, 0.5f), new Vector2(-30f, 0f), 88f, () => GoToChapter(_chapter - 1));
            prev.interactable = _chapter > 1;
            bool nextOpen = ChapterExists(_chapter + 1);
            var next = RoundGold(plate, ">", new Vector2(1f, 0.5f), new Vector2(30f, 0f), 88f, () => GoToChapter(_chapter + 1));
            next.interactable = nextOpen;
            if (nextOpen && IsChapterUnlocked(_chapter + 1)) next.transform.Find("Inner").GetComponent<Image>().color = HubWon;

            // placa da era (no lugar do logotipo pintado)
            var era = New("EraPlate", sagaRoot);
            era.anchorMin = era.anchorMax = era.pivot = new Vector2(1f, 1f);
            era.anchoredPosition = new Vector2(-170f, -30f);
            era.sizeDelta = new Vector2(440f, 88f);
            var ei = era.gameObject.AddComponent<Image>();
            ei.sprite = _rounded;
            ei.type = Image.Type.Sliced;
            ei.color = HubPanel;
            var eo = era.gameObject.AddComponent<Outline>();
            eo.effectColor = HubEdge;
            eo.effectDistance = new Vector2(4f, -4f);
            var et = AddText(New("Text", era), EraTitles[Mathf.Clamp(SagaEra, 1, EraTitles.Length) - 1], 36f, HubText);
            Stretch((RectTransform)et.transform);
        }

        /// <summary>Botão redondo do hub: aro dourado, miolo azul-aço com reflexo e um rótulo (seta).</summary>
        Button RoundGold(RectTransform parent, string label, Vector2 anchor, Vector2 pos, float size, UnityAction onClick)
        {
            var r = New("Round" + label, parent);
            r.anchorMin = r.anchorMax = anchor;
            r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = pos;
            r.sizeDelta = new Vector2(size, size);
            var rim = r.gameObject.AddComponent<Image>();
            rim.sprite = _circle;
            rim.color = HubEdge;
            var sh = r.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.5f);
            sh.effectDistance = new Vector2(0f, -5f);
            var b = r.gameObject.AddComponent<Button>();
            b.targetGraphic = rim;
            b.onClick.AddListener(onClick);
            b.onClick.AddListener(GameAudio.Click);
            var inner = New("Inner", r);
            inner.anchorMin = new Vector2(0.11f, 0.11f);
            inner.anchorMax = new Vector2(0.89f, 0.89f);
            inner.offsetMin = inner.offsetMax = Vector2.zero;
            var fill = inner.gameObject.AddComponent<Image>();
            fill.sprite = _circle;
            fill.color = HubSteel;
            fill.raycastTarget = false;
            var t = AddText(New("Text", r), label, size * 0.5f, HubText);
            Stretch((RectTransform)t.transform);
            return b;
        }

        /// <summary>VOLTAR e Configurações no estilo do hub (chamado depois que o hub existe).</summary>
        void TrailCorners(RectTransform sagaRoot, UnityAction back, UnityAction settings)
        {
            var b = RoundGold(sagaRoot, "<", new Vector2(0f, 1f), new Vector2(92f, -76f), 118f, back);
            var lbl = MakeText((RectTransform)b.transform, "VOLTAR", 26f, HubText, new Vector2(0.5f, 0f), new Vector2(0f, -30f), new Vector2(200f, 36f));
            lbl.outlineWidth = 0.3f;
            Texture2D gearTex = UiArt.Get("Hub/HUB_Icon_Settings");
            var g = New("Settings", sagaRoot);
            g.anchorMin = g.anchorMax = new Vector2(1f, 1f);
            g.pivot = new Vector2(0.5f, 0.5f);
            g.anchoredPosition = new Vector2(-88f, -74f);
            g.sizeDelta = new Vector2(112f, 112f);
            Graphic gg;
            if (gearTex != null) { var raw = g.gameObject.AddComponent<RawImage>(); raw.texture = gearTex; gg = raw; }
            else { var im = g.gameObject.AddComponent<Image>(); im.sprite = _circle; im.color = HubSteel; gg = im; }
            var gb = g.gameObject.AddComponent<Button>();
            gb.targetGraphic = gg;
            gb.onClick.AddListener(settings);
        }
    }
}

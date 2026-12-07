// Menu principal (hub), no estilo da arte do Gemini (27/11): cenário pintado em tela cheia, Krog 3D vivo na praça,
// placas de Nível / Ouro do Tempo / Gemas no topo, Configurações e Loja na coluna esquerda, baú com balão no cenário
// e a barra de baixo: Campeões · Heróis · JOGAR · Conquistas · Crônicas. JOGAR abre o mapa da saga.
// Sem a arte do hub em Resources/Sprites/UI/Hub, cai num layout simples com as mesmas funções. Não é hot loop.
using System;
using ChronoDefense.Core;
using ChronoDefense.Data;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ChronoDefense.UI
{
    public sealed class MenuHub : MonoBehaviour
    {
        static readonly Color Wood = new Color32(139, 90, 43, 255), WoodDark = new Color32(70, 42, 18, 255);
        static readonly Color WoodLight = new Color32(178, 122, 66, 255), Ink = new Color32(18, 14, 10, 255);
        static readonly Color Green = new Color32(76, 187, 23, 255), Red = new Color32(214, 64, 52, 255);
        static readonly Color Gold = new Color32(255, 204, 51, 255), Gem = new Color32(232, 170, 255, 255);
        static readonly Color Dim = new Color(0f, 0f, 0f, 0.6f), Muted = new Color32(120, 100, 80, 255);
        // Color e Color32 se convertem nos dois sentidos: num "a ? b : c" os dois lados precisam ser Color
        static readonly Color Locked = new Color32(60, 50, 40, 255), Disabled = new Color32(90, 70, 50, 255), Chosen = new Color32(70, 120, 40, 255);
        static readonly Color Panel = new Color32(32, 52, 82, 235), PanelEdge = new Color32(214, 170, 70, 255), XpBlue = new Color32(70, 190, 255, 255);
        static readonly string[] EraNames = HeroRoster.EraNames;
        static readonly string[] ChampionNames = { "Caçador", "Catapulta de Pedra", "Xamã", "Acampamento do Clã" };
        static readonly string[] ChampionRoles =
        {
            "Atirador · arremessa lanças de longe",
            "Lançador · pedras que acertam em área",
            "Alquimista · fogo e queimadura",
            "Guarda · soldados seguram os inimigos no caminho",
        };
        static readonly TowerArchetype[] ChampionArchetypes = { TowerArchetype.Marksman, TowerArchetype.Launcher, TowerArchetype.Alchemist, TowerArchetype.Guard };

        RectTransform _root, _hubRoot, _art;
        TMP_FontAsset _font;
        Sprite _rounded;
        TMP_Text _level, _levelBadge, _gold, _gems, _chestText;
        Image _xpFill;
        GameObject _chestBadge, _achBadge, _chestBubble, _knowledgeBadge, _dailyBadge, _questBadge, _odysseyBadge;
        RectTransform _modal;
        Action _refreshModal;
        float _resetArmedUntil;
        TMP_Text _resetLabel;
        HubHeroView _heroView;
        RectTransform _heroRect;
        HeroDataSO _shownHero;
        /// <summary>Herói de um id (o MainMenuController liga ao Campaign); usado para trocar o herói da praça.</summary>
        public Func<int, HeroDataSO> HeroLookup;

        /// <summary>Chamado por "Apagar progresso" para limpar as estrelas de cada fase (o menu sabe quais são).</summary>
        public Action ResetStars;
        /// <summary>JOGAR: o menu mostra o mapa da saga.</summary>
        public Action OnPlay;
        /// <summary>Desafio do Dia: o menu carrega a fase deste índice (0..9) com as regras já gravadas em GameSession.</summary>
        public Action<int> OnPlayDaily;

        /// <param name="canvasRoot">Raiz do canvas (as janelas abrem por cima de tudo).</param>
        /// <param name="hubRoot">Onde a tela do hub é montada (escondida quando o mapa da saga está aberto).</param>
        public void Build(RectTransform canvasRoot, RectTransform hubRoot, TMP_FontAsset font, Sprite rounded, HeroDataSO hero)
        {
            _root = canvasRoot;
            _hubRoot = hubRoot;
            _font = font;
            _rounded = rounded;
            BuildBackground();
            BuildHero(HubHero(hero));
            BuildTopBar();
            BuildLeftColumn();
            BuildChest();
            BuildBottomBar();
            PlayerProfile.Changed += Refresh;
            Refresh();
        }

        void OnDestroy() => PlayerProfile.Changed -= Refresh;

        /// <summary>Mostra o hub (true) ou esconde para o mapa da saga (false); o herói 3D para de renderizar junto.</summary>
        public void SetVisible(bool visible)
        {
            if (_hubRoot != null) _hubRoot.gameObject.SetActive(visible);
            if (_heroView != null) _heroView.SetVisible(visible);
        }

        void Update()
        {
            if (_resetLabel != null && _resetArmedUntil > 0f && Time.unscaledTime > _resetArmedUntil)
            {
                _resetArmedUntil = 0f;
                _resetLabel.text = Loc.Tr("Apagar progresso");
            }
            float k = 1f + 0.06f * Mathf.Sin(Time.unscaledTime * 5f);
            if (_chestBubble != null && _chestBadge != null && _chestBadge.activeSelf) _chestBubble.transform.localScale = new Vector3(k, k, 1f);
            if (_chestBadge != null) _chestBadge.transform.localScale = new Vector3(k, k, 1f);
        }

        // ================================================================== cenário e herói
        void BuildBackground()
        {
            Texture2D bg = UiArt.HubBackground != null ? UiArt.HubBackground : UiArt.Get("Menu/MENU_E1_Back");
            var back = Rect("HubBack", _hubRoot, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f));
            Stretch(back);
            Img(back, new Color32(40, 70, 100, 255)).raycastTarget = false;
            _art = Rect("HubArt", _hubRoot, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f));
            var raw = _art.gameObject.AddComponent<RawImage>();
            raw.texture = bg;
            raw.raycastTarget = false;
            if (bg == null) raw.color = new Color(0f, 0f, 0f, 0f);
            var fit = _art.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;   // cobre a tela; a interface fica presa às bordas
            fit.aspectRatio = bg != null ? (float)bg.width / bg.height : 16f / 9f;
        }

        /// <summary>Herói da praça: o escolhido, se já tem modelo 3D; senão o Krog fica no lugar.</summary>
        HeroDataSO HubHero(HeroDataSO h)
        {
            if (h != null && h.ViewPrefab != null && h.ViewPrefab.RuntimeKeyIsValid()) return h;
            return HeroLookup != null ? HeroLookup(1) : h;
        }

        void BuildHero(HeroDataSO hero)
        {
            int sibling = _heroRect != null ? _heroRect.GetSiblingIndex() : -1;   // fica atrás da interface, como antes
            if (_heroView != null) Destroy(_heroView.gameObject);   // trocou de herói no Salão
            if (_heroRect != null) Destroy(_heroRect.gameObject);
            _heroView = null;
            _heroRect = null;
            _shownHero = hero;
            if (hero == null) return;
            var heroGo = new GameObject("HubHero");
            heroGo.transform.SetParent(transform, false);
            _heroView = heroGo.AddComponent<HubHeroView>();
            RenderTexture rt = _heroView.Begin(hero);
            var r = ArtRect("Hero", UiArt.HubHeroRect);
            _heroRect = r;
            if (sibling >= 0) r.SetSiblingIndex(sibling);
            var view = Rect("View", r, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f));
            Stretch(view);
            var raw = view.gameObject.AddComponent<RawImage>();
            raw.texture = rt;
            var b = view.gameObject.AddComponent<Button>();   // tocar no herói: ele ergue a arma
            b.targetGraphic = raw;
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(_heroView.Poke);
        }

        /// <summary>Retângulo normalizado da arte do cenário (x0, y0, x1, y1 com y de CIMA para baixo) → filho da arte.</summary>
        RectTransform ArtRect(string name, Rect normalized)
        {
            var r = Rect(name, _art, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f));
            r.anchorMin = new Vector2(normalized.xMin, 1f - normalized.yMax);
            r.anchorMax = new Vector2(normalized.xMax, 1f - normalized.yMin);
            r.offsetMin = r.offsetMax = Vector2.zero;
            return r;
        }

        // ================================================================== placas do topo
        void BuildTopBar()
        {
            // Nível: retrato + "NÍVEL N" + barra de XP (arte HUB_Plate_Level; sem ela, uma pílula simples)
            Texture2D lvlTex = UiArt.Get("Hub/HUB_Plate_Level");
            var lvl = PlateArt("Level", lvlTex, new Vector2(20f, -14f), 130f, new Vector2(380f, 130f));
            _level = PlateText(lvl, "NÍVEL 1", 34, Color.white, new Rect(0.39f, 0.16f, 0.54f, 0.3f), TextAlignmentOptions.Left);
            var bar = Rect("Xp", lvl, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            bar.anchorMin = new Vector2(0.385f, 1f - 0.675f);
            bar.anchorMax = new Vector2(0.925f, 1f - 0.525f);
            bar.offsetMin = bar.offsetMax = Vector2.zero;
            var barBack = Img(bar, new Color32(28, 30, 52, 255));
            barBack.sprite = _rounded;
            barBack.type = Image.Type.Sliced;
            var fill = Rect("Fill", bar, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            Stretch(fill);
            fill.offsetMin = new Vector2(3f, 3f);
            fill.offsetMax = new Vector2(-3f, -3f);
            _xpFill = Img(fill, XpBlue);
            _xpFill.sprite = _rounded;
            _xpFill.type = Image.Type.Filled;
            _xpFill.fillMethod = Image.FillMethod.Horizontal;
            _levelBadge = PlateText(lvl, "1", 26, Color.white, new Rect(0.255f, 0.7f, 0.1f, 0.21f), TextAlignmentOptions.Center);

            Texture2D goldTex = UiArt.Get("Hub/HUB_Plate_Gold");
            var gold = PlateArt("Gold", goldTex, new Vector2(420f, -24f), 110f, new Vector2(290f, 110f));
            _gold = PlateText(gold, "0", 42, Gold, new Rect(0.42f, 0.14f, 0.52f, 0.46f), TextAlignmentOptions.Center);
            PlateText(gold, "OURO DO TEMPO", 20, Color.white, new Rect(0.42f, 0.58f, 0.52f, 0.24f), TextAlignmentOptions.Center);

            Texture2D gemTex = UiArt.Get("Hub/HUB_Plate_Gems");
            var gems = PlateArt("Gems", gemTex, new Vector2(-20f, -14f), 120f, new Vector2(270f, 120f), right: true);
            _gems = PlateText(gems, "0", 42, Gem, new Rect(0.45f, 0.13f, 0.5f, 0.44f), TextAlignmentOptions.Center);
            PlateText(gems, "GEMAS", 20, Color.white, new Rect(0.45f, 0.55f, 0.5f, 0.24f), TextAlignmentOptions.Center);
        }

        /// <summary>Placa com a arte recortada (altura fixa, largura pela proporção) ou um fundo simples.</summary>
        RectTransform PlateArt(string name, Texture2D tex, Vector2 pos, float height, Vector2 fallbackSize, bool right = false)
        {
            Vector2 size = tex != null ? new Vector2(height * tex.width / tex.height, height) : fallbackSize;
            Vector2 a = right ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
            var r = Rect(name, _hubRoot, a, pos, size, a);
            if (tex != null)
            {
                var raw = r.gameObject.AddComponent<RawImage>();
                raw.texture = tex;
                raw.raycastTarget = false;
            }
            else
            {
                var img = Img(r, Panel);
                img.sprite = _rounded;
                img.type = Image.Type.Sliced;
            }
            return r;
        }

        /// <summary>Texto numa área normalizada da placa (x, y de CIMA, largura, altura).</summary>
        TMP_Text PlateText(RectTransform plate, string text, float size, Color color, Rect area, TextAlignmentOptions align)
        {
            var r = Rect("Text", plate, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            r.anchorMin = new Vector2(area.x, 1f - area.y - area.height);
            r.anchorMax = new Vector2(area.x + area.width, 1f - area.y);
            r.offsetMin = r.offsetMax = Vector2.zero;
            var t = r.gameObject.AddComponent<TextMeshProUGUI>();
            if (_font != null) t.font = _font;
            t.text = Loc.TrAll(text);
            t.fontStyle = FontStyles.Bold;
            t.color = color;
            t.alignment = align;
            t.enableAutoSizing = true;
            t.fontSizeMin = 12;
            t.fontSizeMax = size;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.outlineWidth = 0.25f;
            t.outlineColor = Ink;
            t.raycastTarget = false;
            return t;
        }

        void Refresh()
        {
            ProfileData d = PlayerProfile.Data;
            if (HeroLookup != null && _shownHero != null && _shownHero.Id != d.SelectedHero)
            {
                HeroDataSO h = HubHero(HeroLookup(d.SelectedHero));
                if (h != null && h != _shownHero)
                {
                    BuildHero(h);
                    bool visible = _hubRoot == null || _hubRoot.gameObject.activeSelf;
                    if (_heroView != null) _heroView.SetVisible(visible);
                }
            }
            if (_level != null) _level.text = Loc.Tr("NÍVEL ") + d.Level;
            if (_levelBadge != null) _levelBadge.text = d.Level.ToString();
            if (_xpFill != null) _xpFill.fillAmount = Mathf.Clamp01(d.Xp / (float)ProgressionRules.XpToNext(d.Level));
            if (_gold != null) _gold.text = d.Gold.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
            if (_gems != null) _gems.text = d.Gems.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
            bool chest = PlayerProfile.CanOpenChest(DateTime.UtcNow);
            if (_chestBadge != null) _chestBadge.SetActive(chest);
            if (_chestText != null) _chestText.text = Loc.Tr(chest ? "RECOMPENSA\nDIÁRIA" : "VOLTE\nAMANHÃ");
            if (_achBadge != null) _achBadge.SetActive(PlayerProfile.ClaimableCount() > 0);
            if (_knowledgeBadge != null) _knowledgeBadge.SetActive(HasAffordableKnowledge());
            if (_questBadge != null) _questBadge.SetActive(HasOpenQuest());
            if (_odysseyBadge != null) _odysseyBadge.SetActive(!PlayerProfile.OdysseyDone(OdysseyCatalog.WeekKey(DateTime.UtcNow)));
            if (_dailyBadge != null) _dailyBadge.SetActive(!PlayerProfile.DailyDone(DailyChallenge.DayKey(DateTime.UtcNow)));
            _refreshModal?.Invoke();
        }

        // ================================================================== coluna esquerda
        void BuildLeftColumn()
        {
            RoundButton("Configurações", _hubRoot, new Vector2(0f, 1f), new Vector2(34f, -170f), 118f, UiArt.Get("Hub/HUB_Icon_Settings"), OpenSettings, out _);
            RoundButton("Loja", _hubRoot, new Vector2(0f, 1f), new Vector2(34f, -306f), 118f, UiArt.Get("Hub/HUB_Icon_Shop"), OpenShop, out _);
            // Estilo BTD6: melhorias permanentes e desafio diário (sem arte própria ainda: disco de madeira com o nome)
            RoundButton("Saber Ancestral", _hubRoot, new Vector2(0f, 1f), new Vector2(34f, -442f), 118f, UiArt.Get("Hub/HUB_Icon_Knowledge"), OpenKnowledge, out _knowledgeBadge);
            RoundButton("Desafio do Dia", _hubRoot, new Vector2(0f, 1f), new Vector2(34f, -578f), 118f, UiArt.Get("Hub/HUB_Icon_Daily"), OpenDaily, out _dailyBadge);
            RoundButton("Poderes", _hubRoot, new Vector2(0f, 1f), new Vector2(34f, -714f), 118f, UiArt.Get("Hub/HUB_Icon_Powers"), OpenPowers, out _);
            RoundButton("Missões", _hubRoot, new Vector2(1f, 1f), new Vector2(-152f, -170f), 118f, UiArt.Get("Hub/HUB_Icon_Quests"), OpenQuests, out _questBadge);
            RoundButton("Odisseia", _hubRoot, new Vector2(1f, 1f), new Vector2(-152f, -306f), 118f, UiArt.Get("Hub/HUB_Icon_Odyssey"), OpenOdyssey, out _odysseyBadge);
        }

        /// <summary>Botão redondo com a arte do ícone (ou um disco de madeira com o nome) e um selo opcional.</summary>
        RectTransform RoundButton(string label, RectTransform parent, Vector2 anchor, Vector2 pos, float size, Texture2D icon, UnityAction onClick, out GameObject badge)
        {
            var r = Rect(label, parent, anchor, pos, new Vector2(size, size), new Vector2(0f, 1f));
            Graphic g;
            if (icon != null)
            {
                var raw = r.gameObject.AddComponent<RawImage>();
                raw.texture = icon;
                g = raw;
            }
            else
            {
                var img = Img(r, Wood);
                img.sprite = _rounded;
                img.type = Image.Type.Sliced;
                g = img;
                Label(r, label, 22, Color.white, Vector2.zero, new Vector2(size, size)).textWrappingMode = TextWrappingModes.Normal;
            }
            var b = r.gameObject.AddComponent<Button>();
            b.targetGraphic = g;
            ColorBlock cb = b.colors;
            cb.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            b.colors = cb;
            b.onClick.AddListener(onClick);
            b.onClick.AddListener(GameAudio.Click);
            var br = Rect("Badge", r, new Vector2(1f, 1f), new Vector2(-size * 0.12f, -size * 0.12f), new Vector2(34f, 34f), new Vector2(0.5f, 0.5f));
            var bi = Img(br, Red);
            bi.sprite = _rounded;
            bi.type = Image.Type.Sliced;
            Label(br, "!", 24, Color.white, Vector2.zero, new Vector2(34f, 34f)).alignment = TextAlignmentOptions.Center;
            badge = br.gameObject;
            badge.SetActive(false);
            return r;
        }

        // ================================================================== baú no cenário
        void BuildChest()
        {
            var hot = ArtRect("Chest", UiArt.HubChestRect);
            var hi = Img(hot, new Color(1f, 1f, 1f, 0f));   // área de toque invisível sobre o baú pintado
            var hb = hot.gameObject.AddComponent<Button>();
            hb.targetGraphic = hi;
            hb.onClick.AddListener(OpenChest);
            // balão "Recompensa diária" acima do baú
            var bubble = Rect("Bubble", hot, new Vector2(0.5f, 1f), new Vector2(0f, 24f), new Vector2(250f, 92f), new Vector2(0.5f, 0f));
            var bimg = Img(bubble, Panel);
            bimg.sprite = _rounded;
            bimg.type = Image.Type.Sliced;
            bimg.raycastTarget = false;
            var o = bubble.gameObject.AddComponent<Outline>();
            o.effectColor = PanelEdge;
            o.effectDistance = new Vector2(3f, -3f);
            _chestText = Label(bubble, "RECOMPENSA\nDIÁRIA", 26, Color.white, Vector2.zero, new Vector2(240f, 86f));
            _chestText.textWrappingMode = TextWrappingModes.Normal;
            _chestBubble = bubble.gameObject;
            var br = Rect("Badge", bubble, new Vector2(1f, 1f), new Vector2(-4f, -4f), new Vector2(34f, 34f), new Vector2(0.5f, 0.5f));
            var bi = Img(br, Red);
            bi.sprite = _rounded;
            bi.type = Image.Type.Sliced;
            Label(br, "!", 24, Color.white, Vector2.zero, new Vector2(34f, 34f)).alignment = TextAlignmentOptions.Center;
            _chestBadge = br.gameObject;
        }

        // ================================================================== barra de baixo
        void BuildBottomBar()
        {
            var bar = Rect("BottomBar", _hubRoot, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 170f), new Vector2(0.5f, 0f));
            bar.anchorMin = new Vector2(0f, 0f);
            bar.anchorMax = new Vector2(1f, 0f);
            bar.offsetMin = new Vector2(0f, 0f);
            bar.offsetMax = new Vector2(0f, 150f);
            Texture2D barTex = UiArt.Get("Hub/HUB_Bar");
            if (barTex != null)
            {
                var raw = bar.gameObject.AddComponent<RawImage>();
                raw.texture = barTex;
                raw.raycastTarget = false;
            }
            else Img(bar, new Color32(70, 88, 110, 255)).raycastTarget = false;

            BarButton("CAMPEÕES", -600f, 168f, UiArt.Get("Hub/HUB_Icon_Champions"), OpenChampions, out _);
            BarButton("HERÓIS", -320f, 168f, UiArt.Get("Hub/HUB_Icon_Heroes"), OpenHeroes, out _);
            BarButton("CONQUISTAS", 320f, 168f, UiArt.Get("Hub/HUB_Icon_Achievements"), OpenAchievements, out _achBadge);
            BarButton("CRÔNICAS", 600f, 168f, UiArt.Get("Hub/HUB_Icon_Chronicles"), OpenChronicles, out _);
            // JOGAR: maior e mais alto, no centro
            var play = BarButton("JOGAR", 0f, 236f, UiArt.Get("Hub/HUB_Play"), () => OnPlay?.Invoke(), out _, 58f);
            play.anchoredPosition += new Vector2(0f, 30f);
        }

        RectTransform BarButton(string label, float x, float size, Texture2D icon, UnityAction onClick, out GameObject badge, float labelSize = 32f)
        {
            var r = RoundButton(label, _hubRoot, new Vector2(0.5f, 0f), new Vector2(x - size * 0.5f, 34f + size), size, icon, onClick, out badge);
            var t = Label(r, label, labelSize, Color.white, Vector2.zero, new Vector2(size + 120f, labelSize + 16f));
            var tr = t.rectTransform;
            tr.anchorMin = tr.anchorMax = new Vector2(0.5f, 0f);
            tr.pivot = new Vector2(0.5f, 1f);
            tr.anchoredPosition = new Vector2(0f, labelSize * 0.35f);
            return r;
        }

        // ================================================================== janela (modal)
        RectTransform OpenModal(string title, float width = 1180f, float height = 820f)
        {
            CloseModal();
            var dim = Rect("Modal", _root, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f));
            dim.anchorMin = Vector2.zero;
            dim.anchorMax = Vector2.one;
            dim.offsetMin = dim.offsetMax = Vector2.zero;
            var di = Img(dim, Dim);
            var close = dim.gameObject.AddComponent<Button>();   // tocar fora fecha
            close.targetGraphic = di;
            close.transition = Selectable.Transition.None;
            close.onClick.AddListener(CloseModal);
            _modal = dim;

            var panel = Rect("Panel", dim, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, height), new Vector2(0.5f, 0.5f));
            var pi = Img(panel, Wood);
            pi.sprite = _rounded;
            pi.type = Image.Type.Sliced;
            // segura o toque dentro do painel: sem isso o clique subia até o fundo escuro e fechava a janela (QA 03/12)
            panel.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;
            var po = panel.gameObject.AddComponent<Outline>();
            po.effectColor = WoodDark;
            po.effectDistance = new Vector2(6f, -6f);
            var t = Label(panel, title, 50, Color.white, new Vector2(0f, height * 0.5f - 52f), new Vector2(width - 160f, 70f));
            t.alignment = TextAlignmentOptions.Center;
            var x = Rect("Close", panel, new Vector2(1f, 1f), new Vector2(-16f, -16f), new Vector2(72f, 72f), new Vector2(1f, 1f));
            var xi = Img(x, Red);
            xi.sprite = _rounded;
            xi.type = Image.Type.Sliced;
            var xb = x.gameObject.AddComponent<Button>();
            xb.targetGraphic = xi;
            xb.onClick.AddListener(CloseModal);
            Label(x, "X", 40, Color.white, Vector2.zero, new Vector2(72f, 72f)).alignment = TextAlignmentOptions.Center;
            return panel;
        }

        void CloseModal()
        {
            bool wasOpen = _modal != null;
            _refreshModal = null;
            _resetLabel = null;
            if (_modal != null) Destroy(_modal.gameObject);
            _modal = null;
            if (wasOpen) PlayerProfile.Save();   // grava ajustes feitos na janela (volume etc.)
        }

        /// <summary>Área rolável dentro do painel; devolve o conteúdo (âncora no topo) para empilhar linhas.</summary>
        RectTransform Scroll(RectTransform panel, float top, float bottom, out ScrollRect scroll)
        {
            var view = Rect("View", panel, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f));
            view.anchorMin = Vector2.zero;
            view.anchorMax = Vector2.one;
            view.offsetMin = new Vector2(28f, bottom);
            view.offsetMax = new Vector2(-28f, -top);
            Img(view, new Color(0f, 0f, 0f, 0.18f));
            view.gameObject.AddComponent<RectMask2D>();
            var content = Rect("Content", view, new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 1f));
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.offsetMin = content.offsetMax = Vector2.zero;
            scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = view;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;
            return content;
        }

        static void SetContentHeight(RectTransform content, float h) => content.sizeDelta = new Vector2(0f, h);

        RectTransform Row(RectTransform content, float y, float height, Color color)
        {
            var r = Rect("Row", content, new Vector2(0.5f, 1f), new Vector2(0f, -y), new Vector2(0f, height), new Vector2(0.5f, 1f));
            r.anchorMin = new Vector2(0f, 1f);
            r.anchorMax = new Vector2(1f, 1f);
            r.offsetMin = new Vector2(12f, -y - height);
            r.offsetMax = new Vector2(-12f, -y);
            var img = Img(r, color);
            img.sprite = _rounded;
            img.type = Image.Type.Sliced;
            return r;
        }

        Button SmallButton(RectTransform parent, string label, Color color, Vector2 anchor, Vector2 pos, Vector2 size, UnityAction onClick, out TMP_Text text)
        {
            var r = Rect(label, parent, anchor, pos, size, anchor);
            var img = Img(r, color);
            img.sprite = _rounded;
            img.type = Image.Type.Sliced;
            var b = r.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            if (onClick != null) b.onClick.AddListener(onClick);
            b.onClick.AddListener(GameAudio.Click);
            text = Label(r, label, 28, Color.white, Vector2.zero, size);
            text.alignment = TextAlignmentOptions.Center;
            return b;
        }

        // ================================================================== Campeões
        public void OpenChampions()
        {
            var p = OpenModal("Campeões da Era 1");
            var content = Scroll(p, 110f, 30f, out _);
            float y = 12f;
            for (int i = 0; i < ChampionNames.Length; i++)
            {
                var r = Row(content, y, 160f, WoodLight);
                Texture2D icon = UiArt.TowerIcon(ChampionArchetypes[i]);
                if (icon != null)
                {
                    var ir = Rect("Icon", r, new Vector2(0f, 0.5f), new Vector2(16f, 0f), new Vector2(150f * icon.width / icon.height, 150f), new Vector2(0f, 0.5f));
                    var raw = ir.gameObject.AddComponent<RawImage>();
                    raw.texture = icon;
                    raw.raycastTarget = false;
                }
                var t = Label(r, ChampionNames[i], 34, Color.white, Vector2.zero, new Vector2(700f, 44f));
                Place(t.rectTransform, new Vector2(200f, -30f));
                t.alignment = TextAlignmentOptions.Left;
                var d = Label(r, ChampionRoles[i], 24, new Color(1f, 0.92f, 0.75f), Vector2.zero, new Vector2(760f, 36f));
                Place(d.rectTransform, new Vector2(200f, -88f));
                d.alignment = TextAlignmentOptions.Left;
                y += 172f;
            }
            var note = Label(content, "Na partida: arraste o campeão da loja para o mapa e toque nele para evoluir.", 22, new Color(1f, 1f, 1f, 0.75f), Vector2.zero, new Vector2(1000f, 40f));
            Place(note.rectTransform, new Vector2(24f, -y));
            note.alignment = TextAlignmentOptions.Left;
            SetContentHeight(content, y + 60f);
        }

        // ================================================================== Crônicas (enciclopédia, sem poder)
        public void OpenChronicles()
        {
            var p = OpenModal("Crônicas do Tempo");
            var content = Scroll(p, 110f, 30f, out _);
            float y = 12f;
            for (int era = 1; era <= 5; era++)
            {
                var h = Label(content, "Era " + era + " · " + EraNames[era], 34, Gold, Vector2.zero, new Vector2(1000f, 50f));
                Place(h.rectTransform, new Vector2(20f, -y));
                h.alignment = TextAlignmentOptions.Left;
                y += 50f;
                var sum = Label(content, HeroRoster.EraSummaries[era], 22, new Color(1f, 0.92f, 0.75f), Vector2.zero, new Vector2(1060f, 34f));
                Place(sum.rectTransform, new Vector2(20f, -y));
                sum.alignment = TextAlignmentOptions.Left;
                y += 44f;
                foreach (HeroInfo hero in HeroRoster.All)
                {
                    if (hero.Era != era) continue;
                    bool open = PlayerProfile.IsHeroUnlocked(hero.Id);
                    float rowH = open ? 150f : 70f;
                    var r = Row(content, y, rowH, open ? WoodLight : Locked);
                    var t = Label(r, open ? hero.Name + ", " + hero.Title + "  ·  " + hero.RealName : "??? · resgate na fase " + hero.RescueLevel, 26, open ? Color.white : Muted, Vector2.zero, new Vector2(1040f, 40f));
                    Place(t.rectTransform, new Vector2(18f, -12f));
                    t.alignment = TextAlignmentOptions.Left;
                    if (open)
                    {
                        var c = Label(r, hero.Context, 22, new Color(1f, 0.92f, 0.75f), Vector2.zero, new Vector2(1040f, 60f));
                        Place(c.rectTransform, new Vector2(18f, -54f));
                        c.alignment = TextAlignmentOptions.TopLeft;
                        c.textWrappingMode = TextWrappingModes.Normal;
                        var ro = Label(r, "Em combate: " + hero.Role, 20, Color.white, Vector2.zero, new Vector2(1040f, 30f));
                        Place(ro.rectTransform, new Vector2(18f, -112f));
                        ro.alignment = TextAlignmentOptions.Left;
                    }
                    y += rowH + 10f;
                }
                y += 14f;
            }
            SetContentHeight(content, y);
        }

        // ================================================================== Configurações
        public void OpenSettings()
        {
            var p = OpenModal("Configurações", 900f, 1000f);
            ProfileData d = PlayerProfile.Data;
            // os sliders só mudam o valor; o perfil é gravado ao fechar a janela (não a cada quadro do arrasto)
            // Volumes separados (Bloco 4): música e efeitos vão para o GameAudio, não mais para o AudioListener inteiro
            SliderRow(p, "Música", 10f, d.Music, v => PlayerProfile.Data.Music = v);
            SliderRow(p, "Efeitos", 95f, d.Sfx, v => PlayerProfile.Data.Sfx = v);

            Label(p, "Qualidade gráfica", 32, Color.white, new Vector2(-230f, 165f), new Vector2(360f, 50f)).alignment = TextAlignmentOptions.Left;
            // os três níveis do projeto (Low / Medium / High, ligados a URP_Low/Medium/High), achados pelo nome
            for (int i = 0; i < 3; i++)
            {
                int q = QualityIndex(QualityKeys[i], i);
                if (q < 0) continue;
                string label = QualityLabels[i];
                Color c = QualitySettings.GetQualityLevel() == q ? Green : WoodLight;
                SmallButton(p, label, c, new Vector2(0.5f, 0.5f), new Vector2(20f + i * 160f, 165f), new Vector2(140f, 64f), () =>
                {
                    QualitySettings.SetQualityLevel(q, true);
                    PlayerProfile.Data.Quality = q;
                    PlayerProfile.Save();
                    OpenSettings();
                }, out _);
            }

            // Idioma (Bloco 3, 03/12): Português (padrão) ou English; recarrega a cena para remontar todos os textos
            Label(p, "Idioma", 32, Color.white, new Vector2(-230f, 75f), new Vector2(360f, 50f)).alignment = TextAlignmentOptions.Left;
            for (int i = 0; i < 2; i++)
            {
                bool english = i == 1;
                Color c = Loc.English == english ? Green : WoodLight;
                SmallButton(p, english ? "English" : "Português", c, new Vector2(0.5f, 0.5f), new Vector2(20f + i * 160f, 75f), new Vector2(150f, 64f), () =>
                {
                    if (Loc.English == english) return;
                    Loc.SetEnglish(english);
                    PlayerProfile.Save();
                    UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
                }, out _);
            }

            // Bloco 4: vibração do celular (vazamento, chefe, derrota) e números de ouro sobre os inimigos derrotados
            ToggleRow(p, "Vibração", -15f, d.Vibration, on => PlayerProfile.Data.Vibration = on);
            ToggleRow(p, "Números de ouro", -105f, d.GoldNumbers, on => PlayerProfile.Data.GoldNumbers = on);

            SmallButton(p, "Apagar progresso", Red, new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(420f, 80f), OnReset, out _resetLabel);
            if (!string.IsNullOrEmpty(GameLinks.PrivacyPolicyUrl))   // sem URL, o botão não aparece (preencher antes do AAB)
                SmallButton(p, "Política de privacidade", WoodDark, new Vector2(0.5f, 0f), new Vector2(-215f, 30f), new Vector2(380f, 64f), OpenPrivacyPolicy, out _);
            var ver = Label(p, "Versão " + Application.version, 24, new Color(1f, 1f, 1f, 0.6f), new Vector2(215f, -438f), new Vector2(380f, 40f));
            ver.alignment = TextAlignmentOptions.Center;
        }

        static readonly string[] QualityKeys = { "Low", "Medium", "High" };
        static readonly string[] QualityLabels = { "Baixa", "Média", "Alta" };

        /// <summary>Índice do nível de qualidade cujo nome contém <paramref name="key"/>; sem nenhum, a posição (se existir).</summary>
        static int QualityIndex(string key, int fallback)
        {
            string[] names = QualitySettings.names;
            for (int i = 0; i < names.Length; i++)
                if (names[i].IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0) return i;
            return fallback < names.Length ? fallback : -1;
        }

        /// <summary>Linha "Ligado / Desligado" das Configurações (y = centro, em relação ao centro do painel).</summary>
        void ToggleRow(RectTransform panel, string label, float y, bool value, System.Action<bool> set)
        {
            Label(panel, label, 32, Color.white, new Vector2(-230f, y), new Vector2(360f, 50f)).alignment = TextAlignmentOptions.Left;
            for (int i = 0; i < 2; i++)
            {
                bool on = i == 0;
                SmallButton(panel, on ? "Ligado" : "Desligado", value == on ? Green : WoodLight, new Vector2(0.5f, 0.5f),
                            new Vector2(20f + i * 160f, y), new Vector2(150f, 64f), () =>
                {
                    set(on);
                    PlayerProfile.Save();
                    OpenSettings();
                }, out _);
            }
        }

        void SliderRow(RectTransform panel, string label, float y, float value, UnityAction<float> onChange)
        {
            Label(panel, label, 32, Color.white, new Vector2(-230f, 350f - y), new Vector2(360f, 50f)).alignment = TextAlignmentOptions.Left;
            var r = Rect(label + "Slider", panel, new Vector2(0.5f, 0.5f), new Vector2(120f, 350f - y), new Vector2(420f, 40f), new Vector2(0.5f, 0.5f));
            var bg = Img(r, new Color(0f, 0f, 0f, 0.35f));
            bg.sprite = _rounded;
            bg.type = Image.Type.Sliced;
            var fillArea = Rect("Fill Area", r, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero, new Vector2(0f, 0.5f));
            fillArea.anchorMin = new Vector2(0f, 0f);
            fillArea.anchorMax = new Vector2(1f, 1f);
            fillArea.offsetMin = fillArea.offsetMax = Vector2.zero;
            var fill = Rect("Fill", fillArea, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(0f, 0.5f));
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(0f, 1f);
            fill.offsetMin = fill.offsetMax = Vector2.zero;
            var fi = Img(fill, Gold);
            fi.sprite = _rounded;
            fi.type = Image.Type.Sliced;
            var handleArea = Rect("Handle Slide Area", r, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f));
            handleArea.anchorMin = Vector2.zero;
            handleArea.anchorMax = Vector2.one;
            handleArea.offsetMin = handleArea.offsetMax = Vector2.zero;
            var handle = Rect("Handle", handleArea, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(48f, 56f), new Vector2(0.5f, 0.5f));
            var hi = Img(handle, Color.white);
            hi.sprite = _rounded;
            hi.type = Image.Type.Sliced;
            var s = r.gameObject.AddComponent<Slider>();
            s.fillRect = fill;
            s.handleRect = handle;
            s.targetGraphic = hi;
            s.direction = Slider.Direction.LeftToRight;
            s.minValue = 0f;
            s.maxValue = 1f;
            s.value = value;
            s.onValueChanged.AddListener(onChange);
        }

        /// <summary>Abre a política de privacidade hospedada (GameLinks.PrivacyPolicyUrl; replica/POLITICA_PRIVACIDADE.md).</summary>
        static void OpenPrivacyPolicy()
        {
            if (string.IsNullOrEmpty(GameLinks.PrivacyPolicyUrl))
            {
                Debug.LogWarning("[Menu] " + Loc.Tr("Link da política ainda não configurado") + " (GameLinks.PrivacyPolicyUrl)");
                return;
            }
            Application.OpenURL(GameLinks.PrivacyPolicyUrl);
        }

        void OnReset()
        {
            if (_resetArmedUntil <= 0f)
            {
                _resetArmedUntil = Time.unscaledTime + 3f;
                if (_resetLabel != null) _resetLabel.text = Loc.Tr("Toque de novo para confirmar");
                return;
            }
            _resetArmedUntil = 0f;
            ResetStars?.Invoke();
            PlayerProfile.ResetAll();
            CloseModal();
        }

        // ================================================================== Salão dos Heróis (tela cheia, 07/12)
        // Esquerda: lista de heróis por era. Direita: o herói escolhido na lista em 3D animado (mesma câmera da praça),
        // com nome, história, papel em combate e o botão de escolher / liberar com Gemas. "Voltar" retorna à praça.
        int _heroConfirm;          // herói tocado uma vez para comprar com Gemas (o segundo toque confirma)
        int _hallPreview;          // herói mostrado à direita
        RectTransform _hall, _hallList, _hallDetail;
        HubHeroView _hallView;
        HeroDataSO _hallViewHero;

        public void OpenHeroes()
        {
            CloseModal();
            if (_hall != null) Destroy(_hall.gameObject);
            _hallPreview = PlayerProfile.Data.SelectedHero;
            _heroConfirm = 0;
            SetVisible(false);   // esconde a praça (e o herói dela), como o JOGAR faz com o mapa da saga

            _hall = Rect("HeroHall", _root, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f));
            Stretch(_hall);
            Img(_hall, WoodDark);
            var glow = Rect("Stage", _hall, new Vector2(1f, 0.5f), new Vector2(-40f, 40f), new Vector2(1000f, 980f), new Vector2(1f, 0.5f));
            var gi = Img(glow, new Color32(110, 72, 38, 255));
            gi.sprite = _rounded;
            gi.type = Image.Type.Sliced;

            var title = Label(_hall, "Salão dos Heróis", 56, Gold, Vector2.zero, new Vector2(900f, 80f));
            Place(title.rectTransform, new Vector2(240f, -18f));
            title.rectTransform.anchorMin = title.rectTransform.anchorMax = new Vector2(0f, 1f);
            title.alignment = TextAlignmentOptions.Left;
            SmallButton(_hall, "‹ Voltar", Red, new Vector2(0f, 1f), new Vector2(24f, -20f), new Vector2(190f, 76f), CloseHall, out _);

            // lista (coluna da esquerda)
            var listPanel = Rect("List", _hall, new Vector2(0f, 0.5f), new Vector2(24f, -40f), new Vector2(820f, 940f), new Vector2(0f, 0.5f));
            var lp = Img(listPanel, Wood);
            lp.sprite = _rounded;
            lp.type = Image.Type.Sliced;
            _hallList = Scroll(listPanel, 16f, 16f, out _);

            _hallDetail = Rect("Detail", _hall, new Vector2(1f, 0.5f), new Vector2(-40f, 40f), new Vector2(1000f, 980f), new Vector2(1f, 0.5f));
            BuildHallList();
            ShowHallHero(_hallPreview);
        }

        void CloseHall()
        {
            if (_hallView != null) Destroy(_hallView.gameObject);
            _hallView = null;
            _hallViewHero = null;
            if (_hall != null) Destroy(_hall.gameObject);
            _hall = null;
            SetVisible(true);
        }

        void BuildHallList()
        {
            for (int i = _hallList.childCount - 1; i >= 0; i--) Destroy(_hallList.GetChild(i).gameObject);
            float y = 10f;
            for (int era = 1; era <= 5; era++)
            {
                var h = Label(_hallList, "Era " + era + " · " + EraNames[era], 32, Gold, Vector2.zero, new Vector2(740f, 46f));
                var hr = h.rectTransform;
                hr.anchorMin = hr.anchorMax = hr.pivot = new Vector2(0f, 1f);
                hr.anchoredPosition = new Vector2(16f, -y);
                h.alignment = TextAlignmentOptions.Left;
                y += 52f;
                int col = 0;
                foreach (HeroInfo hero in HeroRoster.All)
                {
                    if (hero.Era != era) continue;
                    HallCard(hero, col, y);
                    col++;
                    if (col == 2) { col = 0; y += 132f; }
                }
                if (col != 0) y += 132f;
                y += 8f;
            }
            SetContentHeight(_hallList, y);
        }

        void HallCard(HeroInfo hero, int col, float y)
        {
            bool unlocked = PlayerProfile.IsHeroUnlocked(hero.Id);
            bool selected = unlocked && PlayerProfile.Data.SelectedHero == hero.Id;
            bool preview = _hallPreview == hero.Id;
            var r = Rect("Hero" + hero.Id, _hallList, new Vector2(0f, 1f), new Vector2(12f + col * 376f, -y), new Vector2(364f, 122f), new Vector2(0f, 1f));
            var img = Img(r, selected ? Chosen : unlocked ? WoodLight : Locked);
            img.sprite = _rounded;
            img.type = Image.Type.Sliced;
            if (preview)
            {
                var o = r.gameObject.AddComponent<Outline>();
                o.effectColor = Gold;
                o.effectDistance = new Vector2(4f, -4f);
            }
            var face = Rect("Face", r, new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(100f, 100f), new Vector2(0f, 0.5f));
            var fi = Img(face, unlocked ? new Color32(240, 210, 150, 255) : new Color32(35, 30, 25, 255));
            fi.sprite = _rounded;
            fi.type = Image.Type.Sliced;
            var photo = Rect("Photo", face, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(92f, 92f), new Vector2(0.5f, 0.5f));
            var raw = photo.gameObject.AddComponent<RawImage>();
            raw.texture = ArtLibrary.MenuPortrait(hero.Id);
            raw.color = unlocked ? Color.white : new Color(0.25f, 0.22f, 0.2f, 1f);   // trancado: silhueta escura
            var name = Label(r, hero.Name, 28, unlocked ? Color.white : Muted, Vector2.zero, new Vector2(236f, 40f));
            Place(name.rectTransform, new Vector2(120f, -14f));
            name.alignment = TextAlignmentOptions.Left;
            name.enableAutoSizing = true;
            name.fontSizeMin = 18f;
            name.fontSizeMax = 28f;
            string status = selected ? "Escolhido" : unlocked ? "Liberado" : PlayerProfile.CanBuyHero(hero) ? StoreRules.HeroGemPrice + " Gemas" : "Fase " + hero.RescueLevel;
            var st = Label(r, status, 20, selected ? Gold : unlocked ? new Color(1f, 0.92f, 0.75f) : Muted, Vector2.zero, new Vector2(236f, 30f));
            Place(st.rectTransform, new Vector2(120f, -70f));
            st.alignment = TextAlignmentOptions.Left;
            var b = r.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            int id = hero.Id;
            b.onClick.AddListener(() => { if (_hallPreview == id) return; _heroConfirm = 0; ShowHallHero(id); BuildHallList(); });
            b.onClick.AddListener(GameAudio.Click);
        }

        void ShowHallHero(int id)
        {
            _hallPreview = id;
            HeroInfo hero = HeroRoster.Get(id);
            for (int i = _hallDetail.childCount - 1; i >= 0; i--) Destroy(_hallDetail.GetChild(i).gameObject);
            if (hero == null) return;
            bool unlocked = PlayerProfile.IsHeroUnlocked(hero.Id);
            bool selected = unlocked && PlayerProfile.Data.SelectedHero == hero.Id;

            // 3D animado (só heróis com modelo); sem modelo: o retrato grande
            HeroDataSO data = HeroLookup != null ? HeroLookup(id) : null;
            bool has3D = data != null && data.Id == id && data.ViewPrefab != null && data.ViewPrefab.RuntimeKeyIsValid();
            var stage = Rect("View", _hallDetail, new Vector2(0f, 0.5f), new Vector2(20f, 60f), new Vector2(460f, 640f), new Vector2(0f, 0.5f));
            if (has3D)
            {
                if (_hallViewHero != data)
                {
                    if (_hallView != null) Destroy(_hallView.gameObject);
                    var go = new GameObject("HallHero");
                    go.transform.SetParent(transform, false);
                    _hallView = go.AddComponent<HubHeroView>();
                    _hallView.Begin(data);
                    _hallViewHero = data;
                }
                var raw = stage.gameObject.AddComponent<RawImage>();
                raw.texture = _hallView.Texture;
                raw.color = unlocked ? Color.white : new Color(0.15f, 0.12f, 0.1f, 1f);   // trancado: silhueta
                var fit = stage.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                fit.aspectRatio = 640f / 900f;
                var poke = stage.gameObject.AddComponent<Button>();   // tocar: ele ataca
                poke.targetGraphic = raw;
                poke.transition = Selectable.Transition.None;
                HubHeroView v = _hallView;
                poke.onClick.AddListener(() => { if (v != null) v.Poke(); });
            }
            else
            {
                if (_hallView != null) Destroy(_hallView.gameObject);
                _hallView = null;
                _hallViewHero = null;
                var pic = Rect("Portrait", stage, new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(360f, 360f), new Vector2(0.5f, 0.5f));
                var raw = pic.gameObject.AddComponent<RawImage>();
                raw.texture = ArtLibrary.MenuPortrait(id);
                raw.color = unlocked ? Color.white : new Color(0.25f, 0.22f, 0.2f, 1f);
                Label(stage, "Modelo 3D em breve", 26, Muted, new Vector2(0f, -170f), new Vector2(440f, 40f));
            }

            // texto à direita do herói (rolável: história, habilidade e níveis)
            var infoPanel = Rect("Info", _hallDetail, new Vector2(1f, 0.5f), new Vector2(-24f, 40f), new Vector2(500f, 780f), new Vector2(1f, 0.5f));
            var info = Scroll(infoPanel, 0f, 0f, out _);
            float y = 6f;
            TMP_Text Line(string text, float size, Color color, float height, bool wrap = false)
            {
                var t = Label(info, text, size, color, Vector2.zero, new Vector2(440f, height));
                var rt = t.rectTransform;
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(8f, -y);
                t.alignment = TextAlignmentOptions.TopLeft;
                if (wrap)
                {
                    t.textWrappingMode = TextWrappingModes.Normal;
                    t.richText = true;
                    height = t.GetPreferredValues(t.text, 440f, 0f).y + 8f;   // altura do texto quebrado em linhas
                    rt.sizeDelta = new Vector2(440f, height);
                }
                y += height;
                return t;
            }
            Line(hero.Name, 54, Color.white, 70f);
            Line(hero.Title, 30, new Color(1f, 0.92f, 0.75f), 48f, true);
            Line("Era " + hero.Era + " · " + EraNames[hero.Era], 24, Gold, 38f);
            if (!string.IsNullOrEmpty(hero.RealName)) Line(hero.RealName, 24, new Color(0.85f, 0.85f, 0.85f), 38f, true);
            y += 10f;
            if (!string.IsNullOrEmpty(hero.Role)) { Line("Em combate", 26, Gold, 36f); Line(hero.Role, 23, Color.white, 30f, true); y += 8f; }
            Line("Habilidade: " + HeroTexts.SkillName(id), 26, Gold, 36f, true);
            Line(HeroTexts.SkillDescription(data != null && data.Id == id ? data : null), 22, Color.white, 30f, true);
            y += 8f;
            Line("Níveis", 26, Gold, 36f);
            Line(HeroTexts.Levels(id), 22, Color.white, 30f, true);
            y += 8f;
            if (!string.IsNullOrEmpty(hero.Context)) { Line("História", 26, Gold, 36f); Line(hero.Context, 22, new Color(0.9f, 0.9f, 0.9f), 30f, true); }
            SetContentHeight(info, y + 10f);

            // ação
            var at = new Vector2(-24f, -400f);
            if (selected)
                SmallButton(_hallDetail, "Escolhido", Chosen, new Vector2(1f, 0.5f), at, new Vector2(480f, 90f), null, out _);
            else if (unlocked)
                SmallButton(_hallDetail, "Escolher", Green, new Vector2(1f, 0.5f), at, new Vector2(480f, 90f),
                    () => { PlayerProfile.SelectHero(id); ShowHallHero(id); BuildHallList(); }, out _);
            else if (PlayerProfile.CanBuyHero(hero))
            {
                int missing = StoreRules.HeroGemPrice - PlayerProfile.Data.Gems;
                string label = missing > 0 ? "Faltam " + missing + " Gemas"
                    : _heroConfirm == id ? "Toque de novo para liberar" : "Liberar agora · " + StoreRules.HeroGemPrice + " Gemas";
                SmallButton(_hallDetail, label, missing > 0 ? Disabled : new Color32(150, 80, 200, 255), new Vector2(1f, 0.5f), at, new Vector2(480f, 90f), () =>
                {
                    if (_heroConfirm == id && PlayerProfile.TryBuyHero(hero)) { _heroConfirm = 0; PlayerProfile.SelectHero(id); }
                    else if (PlayerProfile.Data.Gems >= StoreRules.HeroGemPrice) _heroConfirm = id;
                    ShowHallHero(id);
                    BuildHallList();
                }, out _);
                Label(_hallDetail, "Ou de graça: resgate na fase " + hero.RescueLevel, 22, new Color(0.85f, 0.85f, 0.85f), new Vector2(230f, -470f), new Vector2(480f, 36f));
            }
            else
                SmallButton(_hallDetail, "Resgate na fase " + hero.RescueLevel, Disabled, new Vector2(1f, 0.5f), at, new Vector2(480f, 90f), null, out _);
        }

        static void Place(RectTransform r, Vector2 topLeft)
        {
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);
            r.anchoredPosition = topLeft;
        }

        // ================================================================== Conquistas
        public void OpenAchievements()
        {
            var p = OpenModal("Conquistas");
            var content = Scroll(p, 110f, 30f, out _);
            float y = 12f;
            ProfileData d = PlayerProfile.Data;
            foreach (Achievement a in Achievements.All)
            {
                bool claimed = PlayerProfile.IsClaimed(a.Id);
                int progress = a.Progress(d);
                bool done = progress >= a.Goal;
                var r = Row(content, y, 120f, claimed ? Locked : WoodLight);
                var t = Label(r, a.Title, 30, Color.white, Vector2.zero, new Vector2(560f, 40f));
                Place(t.rectTransform, new Vector2(20f, -12f));
                var ds = Label(r, a.Description + "   " + progress + "/" + a.Goal, 22, new Color(1f, 0.92f, 0.75f), Vector2.zero, new Vector2(600f, 34f));
                Place(ds.rectTransform, new Vector2(20f, -60f));
                string reward = a.Gems > 0 ? a.Gems + " Gemas" : a.Gold + " Ouro";
                Achievement ach = a;
                if (claimed)
                {
                    var c = Label(r, "Resgatado", 26, Muted, Vector2.zero, new Vector2(260f, 60f));
                    c.rectTransform.anchorMin = c.rectTransform.anchorMax = c.rectTransform.pivot = new Vector2(1f, 0.5f);
                    c.rectTransform.anchoredPosition = new Vector2(-24f, 0f);
                    c.alignment = TextAlignmentOptions.Right;
                }
                else
                {
                    var b = SmallButton(r, done ? "Resgatar " + reward : reward, done ? Green : Disabled,
                        new Vector2(1f, 0.5f), new Vector2(-24f, 0f), new Vector2(280f, 72f), () => { if (PlayerProfile.TryClaim(ach)) OpenAchievements(); }, out _);
                    b.interactable = done;
                }
                y += 132f;
            }
            SetContentHeight(content, y);
        }

        // ================================================================== Loja
        public void OpenShop()
        {
            var p = OpenModal("Loja");
            var note = Label(p, "Só itens visuais: nada aqui deixa você mais forte na partida.", 24, new Color(1f, 0.92f, 0.75f), new Vector2(0f, 410f - 130f), new Vector2(1000f, 36f));
            note.alignment = TextAlignmentOptions.Center;
            var content = Scroll(p, 160f, 30f, out _);
            float y = 12f;
            foreach (ShopItem item in ShopCatalog.Items)
            {
                bool owned = ShopCatalog.Owns(item.Id);
                var r = Row(content, y, 120f, owned ? Locked : WoodLight);
                var t = Label(r, item.Name, 30, Color.white, Vector2.zero, new Vector2(620f, 40f));
                Place(t.rectTransform, new Vector2(20f, -12f));
                var ds = Label(r, item.Description, 22, new Color(1f, 0.92f, 0.75f), Vector2.zero, new Vector2(640f, 34f));
                Place(ds.rectTransform, new Vector2(20f, -60f));
                ShopItem it = item;
                if (owned)
                {
                    var c = Label(r, "Comprado", 26, Muted, Vector2.zero, new Vector2(260f, 60f));
                    c.rectTransform.anchorMin = c.rectTransform.anchorMax = c.rectTransform.pivot = new Vector2(1f, 0.5f);
                    c.rectTransform.anchoredPosition = new Vector2(-24f, 0f);
                    c.alignment = TextAlignmentOptions.Right;
                }
                else if (ShopCatalog.CosmeticsReady && (item.PriceGems > 0 || item.PriceGold > 0))
                {
                    bool gems = item.PriceGems > 0;
                    int price = gems ? item.PriceGems : item.PriceGold;
                    bool afford = gems ? PlayerProfile.Data.Gems >= price : PlayerProfile.Data.Gold >= price;
                    var b = SmallButton(r, price + (gems ? " Gemas" : " Ouro"), afford ? Green : Disabled,
                        new Vector2(1f, 0.5f), new Vector2(-24f, 0f), new Vector2(280f, 72f), () => { if (ShopCatalog.TryBuyWithCurrency(it, gems)) OpenShop(); }, out _);
                    b.interactable = afford;
                }
                else
                {
                    string price = it.RealPrice.Length > 0 ? it.RealPrice : it.PriceGems > 0 ? it.PriceGems + " Gemas" : it.PriceGold + " Ouro";
                    var b = SmallButton(r, price + " · em breve", Disabled,
                        new Vector2(1f, 0.5f), new Vector2(-24f, 0f), new Vector2(280f, 72f), () => { if (ShopCatalog.Backend.Available) ShopCatalog.Backend.Purchase(it); }, out _);
                    b.interactable = ShopCatalog.Backend.Available;
                }
                y += 132f;
            }
            SetContentHeight(content, y);
        }

        // ================================================================== Saber Ancestral (BTD6: Monkey Knowledge)
        static bool HasAffordableKnowledge()
        {
            foreach (KnowledgeNode n in KnowledgeTree.All) if (PlayerProfile.CanBuyKnowledge(n)) return true;
            return false;
        }

        public void OpenKnowledge()
        {
            var p = OpenModal("Saber Ancestral", 1500f, 900f);
            int points = PlayerProfile.KnowledgePoints();
            var info = Label(p, "Pontos: " + points + "   ·   1 ponto por nível da conta   ·   não vale no Desafio Puro",
                             28, Gold, new Vector2(0f, 340f), new Vector2(1300f, 40f));
            info.alignment = TextAlignmentOptions.Center;

            // 3 colunas: Caça · Fogo · Tribo
            for (int b = 0; b < KnowledgeTree.BranchNames.Length; b++)
            {
                float x = (b - 1) * 470f;
                var head = Label(p, KnowledgeTree.BranchNames[b], 40, Color.white, new Vector2(x, 280f), new Vector2(440f, 54f));
                head.alignment = TextAlignmentOptions.Center;
                float y = 200f;
                foreach (KnowledgeNode n in KnowledgeTree.All)
                {
                    if ((int)n.Branch != b) continue;
                    bool owned = PlayerProfile.HasKnowledge(n.Id);
                    bool can = PlayerProfile.CanBuyKnowledge(n);
                    bool reqOk = string.IsNullOrEmpty(n.Requires) || PlayerProfile.HasKnowledge(n.Requires);
                    var card = Rect(n.Id, p, new Vector2(0.5f, 0.5f), new Vector2(x, y), new Vector2(440f, 104f), new Vector2(0.5f, 1f));
                    var ci = Img(card, owned ? Chosen : can ? WoodLight : Locked);
                    ci.sprite = _rounded;
                    ci.type = Image.Type.Sliced;
                    var title = Label(card, n.Name, 28, Color.white, Vector2.zero, new Vector2(300f, 36f));
                    Place(title.rectTransform, new Vector2(16f, -8f));
                    title.alignment = TextAlignmentOptions.Left;
                    var desc = Label(card, reqOk ? n.Description : "Precisa de: " + KnowledgeTree.Find(n.Requires).Name, 20,
                                     new Color(1f, 0.92f, 0.75f), Vector2.zero, new Vector2(300f, 54f));
                    Place(desc.rectTransform, new Vector2(16f, -44f));
                    desc.alignment = TextAlignmentOptions.Left;
                    desc.textWrappingMode = TextWrappingModes.Normal;
                    KnowledgeNode node = n;
                    var buy = SmallButton(card, owned ? "Feito" : n.Cost + (n.Cost == 1 ? " ponto" : " pontos"), owned ? Chosen : can ? Green : Disabled,
                                          new Vector2(1f, 0.5f), new Vector2(-10f, 0f), new Vector2(110f, 76f),
                                          () => { if (PlayerProfile.TryBuyKnowledge(node)) OpenKnowledge(); }, out TMP_Text bt);
                    bt.fontSize = 22;
                    buy.interactable = can;
                    y -= 104f;   // 6 nós na Tribo cabem no painel de 900 (antes o último saía 44 px — QA 03/12)
                }
            }

            var reset = SmallButton(p, "Devolver pontos", Red, new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(320f, 70f),
                                    () => { PlayerProfile.ResetKnowledge(); OpenKnowledge(); }, out _);
            reset.interactable = PlayerProfile.Data.Knowledge.Count > 0;
        }

        // ================================================================== Missões com história (BTD6 Quests)
        static bool HasOpenQuest()
        {
            foreach (QuestDef q in Quests.All) if (PlayerProfile.IsQuestUnlocked(q.Id) && !PlayerProfile.IsQuestDone(q.Id)) return true;
            return false;
        }

        public void OpenQuests()
        {
            var p = OpenModal("Missões da Tribo");
            var content = Scroll(p, 110f, 30f, out _);
            float y = 12f;
            for (int i = 0; i < Quests.All.Length; i++)
            {
                QuestDef q = Quests.All[i];
                bool done = PlayerProfile.IsQuestDone(q.Id), open = PlayerProfile.IsQuestUnlocked(q.Id);
                var r = Row(content, y, 120f, done ? Chosen : open ? WoodLight : Locked);
                var t = Label(r, (i + 1) + ". " + q.Title + "   ·   Fase " + (q.LevelIndex + 1), 30, Color.white, Vector2.zero, new Vector2(640f, 40f));
                Place(t.rectTransform, new Vector2(20f, -12f));
                t.alignment = TextAlignmentOptions.Left;
                var ds = Label(r, open ? q.RuleText : "Cumpra a missão anterior para abrir", 22, new Color(1f, 0.92f, 0.75f), Vector2.zero, new Vector2(680f, 34f));
                Place(ds.rectTransform, new Vector2(20f, -62f));
                ds.alignment = TextAlignmentOptions.Left;
                var b = SmallButton(r, done ? "Jogar de novo" : open ? "Ver história" : "Trancada", open ? Green : Disabled,
                    new Vector2(1f, 0.5f), new Vector2(-24f, 0f), new Vector2(260f, 72f), () => OpenQuestStory(q), out _);
                b.interactable = open;
                y += 132f;
            }
            SetContentHeight(content, y);
        }

        void OpenQuestStory(QuestDef q)
        {
            var p = OpenModal(q.Title, 1100f, 720f);
            var intro = Label(p, q.Intro, 32, Color.white, new Vector2(0f, 120f), new Vector2(940f, 220f));
            intro.alignment = TextAlignmentOptions.Center;
            intro.textWrappingMode = TextWrappingModes.Normal;
            intro.fontStyle = FontStyles.Italic;
            var rules = Label(p, "Fase " + (q.LevelIndex + 1) + "  ·  " + MatchRules.Name(q.Difficulty) + "  ·  " + q.RuleText,
                              28, Gold, new Vector2(0f, -40f), new Vector2(980f, 44f));
            rules.alignment = TextAlignmentOptions.Center;
            bool done = PlayerProfile.IsQuestDone(q.Id);
            var reward = Label(p, done ? "Já cumprida (sem prêmio de novo)" : "Prêmio: +" + q.RewardGold + " Ouro do Tempo e +" + q.RewardGems + " Gemas",
                               26, Color.white, new Vector2(0f, -100f), new Vector2(980f, 40f));
            reward.alignment = TextAlignmentOptions.Center;
            var go = SmallButton(p, "Começar", Green, new Vector2(0.5f, 0f), new Vector2(0f, 50f), new Vector2(360f, 100f), () =>
            {
                GameSession.ClearSpecialModes();
                GameSession.QuestId = q.Id;
                GameSession.SelectedDifficulty = q.Difficulty;
                GameSession.SelectedMode = q.Mode;
                GameSession.ResumeSave = null;
                CloseModal();
                OnPlayDaily?.Invoke(q.LevelIndex);
            }, out TMP_Text gt);
            gt.fontSize = 44;
            go.interactable = OnPlayDaily != null;
        }

        // ================================================================== Odisseia (BTD6 Odyssey)
        public void OpenOdyssey()
        {
            DateTime now = DateTime.UtcNow;
            OdysseyDef d = OdysseyCatalog.For(now);
            bool done = PlayerProfile.OdysseyDone(d.WeekKey);
            var p = OpenModal("Odisseia da Semana", 1100f, 760f);
            var islands = Label(p, "Ilhas: Fase " + (d.Island0 + 1) + "  →  Fase " + (d.Island1 + 1) + "  →  Fase " + (d.Island2 + 1),
                                40, Gold, new Vector2(0f, 220f), new Vector2(1000f, 56f));
            islands.alignment = TextAlignmentOptions.Center;
            var crew = Label(p, "Tripulação por ilha: " + d.CrewText, 28, Color.white, new Vector2(0f, 140f), new Vector2(1000f, 44f));
            crew.alignment = TextAlignmentOptions.Center;
            var rules = Label(p, "Médio · " + d.StartLives + " vidas para as 3 ilhas (as que sobram passam para a próxima) · sem continuar",
                              24, new Color(1f, 0.92f, 0.75f), new Vector2(0f, 80f), new Vector2(1000f, 40f));
            rules.alignment = TextAlignmentOptions.Center;
            int days = ((int)DayOfWeek.Monday - (int)now.DayOfWeek + 7) % 7;
            if (days == 0) days = 7;
            TimeSpan left = now.Date.AddDays(days) - now;
            var reward = Label(p, done ? "Completa nesta semana! Nova odisseia em " + (int)left.TotalDays + " d " + left.Hours + " h"
                                       : "Prêmio ao vencer as 3: +" + d.RewardGold + " Ouro do Tempo e +" + d.RewardGems + " Gemas",
                               28, done ? Color.white : Gold, new Vector2(0f, 0f), new Vector2(1000f, 44f));
            reward.alignment = TextAlignmentOptions.Center;
            var go = SmallButton(p, done ? "Jogar de novo" : "Zarpar", Green, new Vector2(0.5f, 0f), new Vector2(0f, 50f), new Vector2(360f, 100f), () =>
            {
                GameSession.ClearSpecialModes();
                GameSession.Odyssey = new OdysseyRun { Def = d, Island = 0, Lives = d.StartLives };
                GameSession.ResumeSave = null;
                GameSession.SelectedDifficulty = Difficulty.Medium;
                GameSession.SelectedMode = GameMode.Standard;
                CloseModal();
                OnPlayDaily?.Invoke(d.Island0);
            }, out TMP_Text gt);
            gt.fontSize = 44;
            go.interactable = OnPlayDaily != null;
        }

        // ================================================================== Poderes (BTD6 Powers)
        public void OpenPowers()
        {
            var p = OpenModal("Poderes", 1180f, 860f);
            var info = Label(p, "Use durante a partida pelos botões no canto de baixo. Ouro do Tempo: " + PlayerProfile.Data.Gold,
                             26, Gold, new Vector2(0f, 330f), new Vector2(1080f, 40f));
            info.alignment = TextAlignmentOptions.Center;
            var content = Scroll(p, 150f, 30f, out _);
            float y = 12f;
            for (int i = 0; i < Powers.Count; i++)
            {
                var id = (PowerId)i;
                var r = Row(content, y, 120f, WoodLight);
                var t = Label(r, Powers.Name(id) + "   ×" + PlayerProfile.PowerCount(id), 32, Color.white, Vector2.zero, new Vector2(640f, 42f));
                Place(t.rectTransform, new Vector2(20f, -12f));
                t.alignment = TextAlignmentOptions.Left;
                var ds = Label(r, Powers.Description(id), 22, new Color(1f, 0.92f, 0.75f), Vector2.zero, new Vector2(700f, 34f));
                Place(ds.rectTransform, new Vector2(20f, -64f));
                ds.alignment = TextAlignmentOptions.Left;
                bool afford = PlayerProfile.Data.Gold >= Powers.Price(id);
                var b = SmallButton(r, "Comprar " + Powers.Price(id) + " Ouro", afford ? Green : Disabled,
                    new Vector2(1f, 0.5f), new Vector2(-24f, 0f), new Vector2(300f, 72f), () => { if (PlayerProfile.TryBuyPower(id)) OpenPowers(); }, out _);
                b.interactable = afford;
                y += 132f;
            }
            SetContentHeight(content, y);
        }

        // ================================================================== Desafio do Dia
        public void OpenDaily()
        {
            DateTime now = DateTime.UtcNow;
            DailyInfo d = DailyChallenge.For(now);
            bool done = PlayerProfile.DailyDone(d.DayKey);
            var p = OpenModal("Desafio do Dia", 900f, 640f);
            var lvl = Label(p, "Fase " + (d.LevelIndex + 1), 54, Gold, new Vector2(0f, 170f), new Vector2(800f, 70f));
            lvl.alignment = TextAlignmentOptions.Center;
            var rules = Label(p, MatchRules.Name(d.Difficulty) + " · " + MatchRules.Name(d.Mode), 40, Color.white, new Vector2(0f, 100f), new Vector2(800f, 56f));
            rules.alignment = TextAlignmentOptions.Center;
            var desc = Label(p, MatchRules.Description(d.Mode), 26, new Color(1f, 0.92f, 0.75f), new Vector2(0f, 40f), new Vector2(800f, 70f));
            desc.alignment = TextAlignmentOptions.Center;
            desc.textWrappingMode = TextWrappingModes.Normal;
            TimeSpan left = now.Date.AddDays(1) - now;
            var reward = Label(p, done ? "Vencido hoje! Novo desafio em " + (int)left.TotalHours + " h " + left.Minutes + " min"
                                       : "Prêmio: +" + d.Gold + " Ouro do Tempo e +" + d.Gems + " Gemas (uma vez por dia)",
                               28, done ? Color.white : Gold, new Vector2(0f, -50f), new Vector2(820f, 44f));
            reward.alignment = TextAlignmentOptions.Center;
            var play = SmallButton(p, done ? "Jogar de novo" : "JOGAR", Green, new Vector2(0.5f, 0f), new Vector2(0f, 50f), new Vector2(360f, 100f), () =>
            {
                GameSession.SelectedDifficulty = d.Difficulty;
                GameSession.SelectedMode = d.Mode;
                GameSession.ResumeSave = null;
                GameSession.ClearSpecialModes();
                GameSession.DailyKey = d.DayKey;
                CloseModal();
                OnPlayDaily?.Invoke(d.LevelIndex);
            }, out TMP_Text pt);
            pt.fontSize = 44;
            play.interactable = OnPlayDaily != null;
        }

        // ================================================================== Baú diário
        public void OpenChest()
        {
            var p = OpenModal("Baú diário", 760f, 520f);
            DateTime now = DateTime.UtcNow;
            string text;
            if (PlayerProfile.TryOpenChest(now, out int gold, out int gems))
                text = gems > 0 ? "+" + gold + " Ouro do Tempo\n+" + gems + " Gemas" : "+" + gold + " Ouro do Tempo";
            else
            {
                DateTime tomorrow = now.Date.AddDays(1);
                TimeSpan left = tomorrow - now;
                text = "Volte em " + (int)left.TotalHours + " h " + left.Minutes + " min";
            }
            int day = (PlayerProfile.Data.ChestsOpened - 1) % 7 + 1;
            var t = Label(p, text, 46, Gold, new Vector2(0f, 10f), new Vector2(680f, 150f));
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.Normal;
            var s = Label(p, PlayerProfile.Data.ChestsOpened > 0 ? "Dia " + day + " de 7 · o 7º dia dá Gemas" : "O 7º dia dá Gemas", 26, Color.white, new Vector2(0f, -130f), new Vector2(680f, 40f));
            s.alignment = TextAlignmentOptions.Center;
        }

        // ================================================================== helpers
        static RectTransform Rect(string name, RectTransform parent, Vector2 anchor, Vector2 pos, Vector2 size, Vector2 pivot)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent, false);
            r.anchorMin = r.anchorMax = anchor;
            r.pivot = pivot;
            r.sizeDelta = size;
            r.anchoredPosition = pos;
            return r;
        }

        static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        static Image Img(RectTransform r, Color c)
        {
            var img = r.gameObject.AddComponent<Image>();
            img.color = c;
            return img;
        }

        /// <summary>Texto centrado em <paramref name="pos"/> (em relação ao centro do pai).</summary>
        TMP_Text Label(RectTransform parent, string text, float size, Color color, Vector2 pos, Vector2 box)
        {
            var r = Rect("Text", parent, new Vector2(0.5f, 0.5f), pos, box, new Vector2(0.5f, 0.5f));
            var t = r.gameObject.AddComponent<TextMeshProUGUI>();
            if (_font != null) t.font = _font;
            t.text = Loc.TrAll(text);
            t.fontSize = size;
            t.fontStyle = FontStyles.Bold;
            t.color = color;
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.outlineWidth = 0.25f;
            t.outlineColor = Ink;
            t.raycastTarget = false;
            return t;
        }
    }
}

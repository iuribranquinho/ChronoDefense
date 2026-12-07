// HUD de combate no estilo do Bloons TD 6 (Referencia_BTD6.md, Fase B), construído em código com uGUI + TMP.
//  - Por cima do mapa, sem painéis: vidas e ouro (sup. esquerda), onda e pausa (sup. direita do mapa).
//  - Coluna da loja à direita (CameraRig.ShopFraction), moldura de madeira: cartão do herói e cartões das torres
//    (retrato + preço). Toca o cartão → toca o chão fora do caminho → a unidade aparece (TowerPlacer).
//  - Canto inferior direito: raio amarelo (habilidade do herói) e botão verde (iniciar onda / acelerar).
//  - Painel de melhorias à esquerda ao tocar numa unidade: 3 caminhos, alvo e vender.
// Zero-GC no loop: valores só são reescritos quando mudam, sempre via TMP_Text.SetText("{0}", v).
// Textos fixos em PT-BR até as tabelas de Localization existirem.
using ChronoDefense.Core;
using ChronoDefense.Data;
using ChronoDefense.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChronoDefense.UI
{
    public sealed class HudController : MonoBehaviour
    {
        public static readonly int[] Speeds = { 1, 3 };   // BTD6: um botão alterna normal ↔ rápido
        public const int FastSpeed = 3;

        // Paleta da interface (madeira, verde de ação, amarelo de destaque — leitura do BTD6 com a nossa arte)
        static readonly Color Wood = new Color32(139, 90, 43, 255), WoodDark = new Color32(92, 56, 24, 255);
        static readonly Color CardColor = new Color32(110, 70, 34, 255), CardHot = new Color32(255, 205, 60, 255);
        static readonly Color CardOff = new Color32(80, 64, 52, 255);
        static readonly Color Green = new Color32(76, 187, 23, 255), GreenDark = new Color32(36, 110, 10, 255);
        static readonly Color Blue = new Color32(43, 108, 176, 255), Red = new Color32(214, 64, 52, 255);
        static readonly Color Yellow = new Color32(255, 196, 30, 255);
        static readonly Color PanelBlue = new Color32(38, 86, 140, 235);
        static readonly Color CostOk = Color.white;
        static readonly Color CostBad = new Color(1f, 0.42f, 0.36f);
        static readonly Color Ink = new Color32(18, 14, 10, 255);

        static readonly string[] ArchetypeNames = { "Atirador", "Lançador", "Alquimista", "Guarda" };
        // Nomes dos campeões da Era 1 (modelos TWR_E1_*: caçador de lanças, catapulta, xamã e o Acampamento do Clã, a base de onde saem os guerreiros).
        static readonly string[] ChampionNames = { "Caçador", "Catapulta de Pedra", "Xamã", "Acampamento do Clã" };
        /// <summary>Nome dos 4 campeões em cada era (GDD §7.1: lança/arco/mosquete/rifle, pedra/catapulta/canhão/artilharia…).</summary>
        static readonly string[][] ChampionNamesByEra =
        {
            ChampionNames,
            new[] { "Arqueiro", "Catapulta", "Sacerdote", "Hoplitas" },
            new[] { "Besteiro", "Trabuco", "Sacerdote", "Cavaleiros" },
            new[] { "Mosqueteiro", "Canhão", "Alquimista", "Soldados" },
            new[] { "Atirador de Elite", "Artilharia", "Torre Tesla", "Esquadrão" },
        };
        string[] _champNames = ChampionNames;
        // Nomes do herói da partida (Krog ou Gara…), montados no Init: fora do combate, sem alocar depois
        string _heroShort = "Krog", _heroName = "Krog, o Primordial", _heroLevelTitle = "Krog · Nível {0}";
        string[] _heroLevelToasts;   // "Krog subiu para o nível N!" montadas no Init (zero-GC no combate)
        bool[] _heroMilestone;       // níveis com marco (aviso mais longo)
        string _rescueToast = "Krog foi libertado e se juntou a você!";
        string _skillToast = "";   // nome da habilidade do herói da partida (aviso ao lançar)
        int _heroId = 1;           // herói da partida (foto provisória sem modelo 3D)
        static readonly string[] SkillNames =
            { "", "Caça Coordenada de Fogo!", "Raízes do Sedentarismo!", "Código Retributivo!", "Dilema Socrático!",
              "Falange de Sarissas!", "Veni, Vidi, Vici!", "Purificação Radiante!",
              "Tempestade Unificadora!", "Carga dos Doze Paladinos!", "Horda dos Arqueiros Nômades!", "Estandarte da Fúria Divina!",
              "Prensa de Tipos de Chumbo!", "Salva Lateral das Caravelas!", "Tanque Giratório & Ornitóptero!", "Impacto das 95 Teses!",
              "Singularidade Gravitacional!", "Grande Bateria Imperial!", "União Proletária!", "Dilatação Temporal!",
              "Resistência Pacífica!", "Overclock Algorítmico!", "Um Pequeno Passo!" };
        int _heroLevelShown = -1;
        static readonly string[] ArchetypeSubtitles = { "Atirador · longo alcance", "Lançador · dano em área", "Alquimista · magia", "Guarda · bloqueia o caminho" };
        static readonly string[,] PathNames =
        {
            { "Precisão", "Rajada", "Batedor" },
            { "Impacto", "Incendiário", "Concussão" },
            { "Arcano", "Corrosão", "Transmutação" },
            { "Veteranos", "Fúria", "Formação" },
        };
        static readonly string[] PriorityNames = { "Alvo: Primeiro", "Alvo: Último", "Alvo: Mais forte", "Alvo: Mais perto" };

        string _bossToast = "";   // montada uma vez na construção do HUD (zero-GC no combate)

        /// <summary>Nome de exibição do chefe a partir do nome do asset (PROV até haver LocalizedString no BossDataSO).</summary>
        static string BossDisplayName(string asset) =>
            asset.Contains("Mammoth") ? "Mamute-Lanudo Alfa" : asset.Contains("Krog") ? "Krog Corrompido" : asset;

        GameBootstrap _game;
        CombatSimulation _sim;
        TowerPlacer _placer;
        ArtLibrary _art;
        TMP_FontAsset _font;

        RectTransform _safe;
        Rect _lastSafeArea;

        TMP_Text _gold, _lives, _wave, _toast, _hint, _endTitle, _endStars, _endReward, _nextInfo;
        GameObject _bossBar, _endPanel, _hintGo, _pausePanel;
        // Fim de partida estilo BTD6: Modo Livre depois da vitória, Continuar depois da derrota
        Button _endPrimary;
        Image _endPrimaryBg;
        TMP_Text _endPrimaryLabel;
        bool _victoryRecorded, _pendingDefeat, _shownFree;
        // Poderes de uso único (BTD6): estoque copiado da conta no Init e gravado no fim/pausa (zero-GC no combate)
        readonly int[] _powerCount = new int[Powers.Count];
        readonly int[] _powerShown = new int[Powers.Count];
        Button[] _powerButtons;
        Image[] _powerBg;
        TMP_Text[] _powerCountLabel;
        string[] _powerToasts;
        string[] _powerInfoText;      // "Nome — o que faz", montado no carregamento (zero-GC)
        GameObject _powerInfo;
        TMP_Text _powerInfoLabel;
        int _powerInfoShown = -1;
        float _powerInfoTimer;
        Image _screenTint;            // tela azulada (Era do Gelo) ou clarão (outros poderes)
        Color _tintColor;
        float _tintTime, _tintHold, _tintFade;
        bool _powersDirty;
        Image _bossFill, _playBg, _playIcon, _pauseBg;

        // Loja
        TMP_Text _shopTitle, _shopSubtitle;
        int _shownShopSel = int.MinValue;
        RawImage _unitPhoto;
        Image[] _cardBg;
        RawImage[] _cardIcon;        // arte do usuário (UiArt.TowerIcon); null = cartão procedural
        TMP_Text[] _cardCost;
        Image _heroCardBg;
        TMP_Text _heroCardCost;
        GameObject _heroCard;

        // Habilidade do herói
        GameObject _skillButton;
        Image _skillBg, _skillCooldown;
        RawImage _skillArt, _skillGlow;   // arte do usuário (UiArt.SkillReady/Glow); null = botão procedural
        TMP_Text _skillCdText;
        int _skillCdShown = -1;
        float _skillFlash;
        bool _heroLocked;

        // Painel de melhorias
        GameObject _unitPanel;
        TMP_Text _unitTitle, _sellLabel, _priorityLabel;
        GameObject _sellButton;
        Button[] _pathButtons;
        Image[] _pathBg;
        TMP_Text[] _pathName, _pathInfo;
        // Botão "!" de cada caminho: cartão com o que cada nível dá (UpgradeInfoText, montado no carregamento)
        GameObject _upgradeInfo;
        TMP_Text _upgradeInfoText;
        string[,,] _upgradeInfoCache;   // [torre, caminho, níveis comprados 0..5]
        int _infoPath = -1;
        GameObject[] _pathRows;
        GameObject[] _pathInfoBtn;   // "!" das melhorias (escondido no herói)
        bool _metaLevels = true;     // Ouro do Tempo/Gemas sobem o herói (desligado no Desafio do Dia e na Odisseia)

        int _shownGold = int.MinValue, _shownLives = int.MinValue, _shownWave = -1, _shownCountdown = -1, _shownBonus = -1;
        int _shownHint = -1, _heroCardState = -1;
        float _toastTimer;
        int _contextPedestal = -1;

        public void Init(GameBootstrap game, CombatSimulation sim, TowerPlacer placer, ArtLibrary art, bool heroUnlocked)
        {
            _game = game;
            _sim = sim;
            _placer = placer;
            _art = art;
            _font = TMP_Settings.defaultFontAsset;
            _heroLocked = !heroUnlocked;
            int heroId = sim.Loadout != null && sim.Loadout.Length > 0 && sim.Loadout[0] != null ? sim.Loadout[0].Id : 1;
            _heroId = heroId;
            int era = sim.Level != null ? BalanceFormulas.EraOf(sim.Level.GlobalIndex) : 1;
            _champNames = ChampionNamesByEra[Mathf.Clamp(era, 1, ChampionNamesByEra.Length) - 1];
            HeroInfo info = HeroRoster.Get(heroId);
            if (heroId > 0 && heroId < SkillNames.Length) _skillToast = Loc.Tr(SkillNames[heroId]);
            if (info != null)
            {
                _heroShort = info.Name;
                _heroName = info.Name + ", " + Loc.Tr(info.Title);
                _heroLevelTitle = info.Name + Loc.Tr(" · Nível {0}");
            }
            HeroInfo rescued = sim.Level != null && sim.Level.UnlocksHero != null ? HeroRoster.Get(sim.Level.UnlocksHero.Id) : null;
            if (rescued != null) _rescueToast = rescued.Name + Loc.Tr(" se libertou e se juntou a você!");
            _heroLevelToasts = new string[HeroLeveling.MaxLevel + 1];
            for (int i = 2; i <= HeroLeveling.MaxLevel; i++) _heroLevelToasts[i] = _heroShort + Loc.Tr(" subiu para o nível ") + i + "!";
            _heroMilestone = new bool[HeroLeveling.MaxLevel + 1];
            // Marcos de nível (HeroMilestones): o aviso diz o que o herói ganhou. Montado aqui, fora do combate.
            // A aura do nível 15 só é anunciada numa fase da era do herói (fora dela não vale).
            HeroMilestone[] milestones = HeroMilestones.For(heroId);
            for (int i = 0; i < milestones.Length; i++)
            {
                if (milestones[i].IsAura && (sim.Loadout == null || sim.Loadout.Length == 0 || sim.Loadout[0] == null || sim.Loadout[0].Era != era)) continue;
                string text = HeroMilestones.Text(milestones[i]);
                AddMilestone(milestones[i].Level, char.ToUpper(text[0]) + text.Substring(1) + "!");
            }
            BuildLayout();
            ShowContext(-1);
        }

        void AddMilestone(int level, string text)
        {
            if (level < 2 || level >= _heroLevelToasts.Length) return;
            _heroLevelToasts[level] += "\n" + Loc.Tr(text);
            _heroMilestone[level] = true;
        }

        // ================================================================== construção (carregamento)
        void BuildLayout()
        {
            var canvasGo = new GameObject("HUD", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 1f;   // altura manda: botões do mesmo tamanho em 16:9 e 20:9
            canvasGo.AddComponent<GraphicRaycaster>();

            _safe = NewRect("SafeArea", canvasGo.transform);
            Stretch(_safe);
            ApplySafeArea();

            // Área do mapa (tudo menos a loja) e coluna da loja, com as mesmas frações da câmera.
            var map = NewRect("MapArea", _safe);
            map.anchorMin = Vector2.zero;
            map.anchorMax = new Vector2(1f - CameraRig.ShopFraction, 1f);
            map.offsetMin = map.offsetMax = Vector2.zero;

            // ---- Superior esquerda: vidas e ouro, por cima do mapa (sem painel)
            Icon(map, _art.Heart, Anchor.TopLeft, new Vector2(22, -18), 70);
            _lives = Label(map, "20", 60, TextAlignmentOptions.Left, Anchor.TopLeft, new Vector2(100, -14), new Vector2(170, 80));
            Icon(map, _art.Coin, Anchor.TopLeft, new Vector2(270, -18), 70);
            _gold = Label(map, "0", 60, TextAlignmentOptions.Left, Anchor.TopLeft, new Vector2(348, -14), new Vector2(260, 80));

            // ---- Superior direita do mapa: onda e pausa
            _wave = Label(map, "Onda 0/0", 48, TextAlignmentOptions.Right, Anchor.TopRight, new Vector2(-120, -14), new Vector2(360, 60));
            _nextInfo = Label(map, "", 28, TextAlignmentOptions.Right, Anchor.TopRight, new Vector2(-120, -72), new Vector2(420, 40));
            QuestDef quest = GameSession.ActiveQuest;
            OdysseyRun odyssey = GameSession.Odyssey;
            string rulesText = odyssey != null ? "Odisseia · ilha " + (odyssey.Island + 1) + "/" + OdysseyDef.IslandCount + "  ·  " + odyssey.Def.CrewText
                             : quest != null ? "Missão: " + quest.Title + "  ·  " + quest.RuleText : _sim.Rules.Label;
            var rulesLabel = Label(map, rulesText, 26, TextAlignmentOptions.Right, Anchor.TopRight, new Vector2(-120, -114), new Vector2(420, 36));
            rulesLabel.color = new Color(1f, 0.9f, 0.6f);
            var pause = RoundButton(map, "Pause", Anchor.TopRight, new Vector2(-106, -16), 88, Blue, TogglePause, out _pauseBg);
            ButtonText(pause, "II", 40);

            // ---- Barra do chefe (topo, centro do mapa)
            var boss = Panel("BossBar", map, Anchor.Top, new Vector2(-330, -16), new Vector2(660, 92), PanelBlue);
            _bossBar = boss.gameObject;
            var portrait = Icon(boss, _art.BossBadge(_sim.Level.Boss, out bool tintBadge), Anchor.Left, new Vector2(12, 0), 70);
            portrait.color = tintBadge ? new Color(0.75f, 0.5f, 0.95f) : Color.white;
            string bossDisplay = _sim.Level.Boss == null ? ""
                : !string.IsNullOrEmpty(_sim.Level.Boss.Title) ? _sim.Level.Boss.Title : BossDisplayName(_sim.Level.Boss.name);
            Label(boss, bossDisplay, 30, TextAlignmentOptions.Left, Anchor.Left, new Vector2(92, 18), new Vector2(550, 40));
            _bossToast = Loc.TrAll(_sim.Level.GlobalIndex == 10 ? $"O {bossDisplay} sai da caverna do Krog!" : $"Chefe à vista: {bossDisplay}!");
            var track = Box("Track", boss, Anchor.Left, new Vector2(92, -20), new Vector2(550, 26), new Color(0.15f, 0.05f, 0.08f, 1f));
            _bossFill = Box("Fill", track.rectTransform, Anchor.Left, Vector2.zero, new Vector2(550, 26), ArtLibrary.BossRed);
            _bossFill.type = Image.Type.Filled;
            _bossFill.fillMethod = Image.FillMethod.Horizontal;
            _bossBar.SetActive(false);

            BuildShop();
            BuildUnitPanel(map);

            BuildPowerBar(map);

            // ---- Dica de posicionamento, aviso e fim de partida
            var hintRect = Panel("Hint", map, Anchor.Bottom, new Vector2(-430, 120), new Vector2(860, 70), new Color(0f, 0f, 0f, 0.55f));
            _hintGo = hintRect.gameObject;
            var hintImg = hintRect.GetComponent<Image>();
            if (hintImg != null) hintImg.raycastTarget = false;   // a dica não bloqueia o toque/arrasto no chão embaixo dela
            _hint = AddText(Fill(hintRect), "", 30, TextAlignmentOptions.Center, Color.white);
            _hintGo.SetActive(false);

            var toastRect = NewRect("Toast", map);
            toastRect.anchorMin = toastRect.anchorMax = new Vector2(0.5f, 0.74f);
            toastRect.sizeDelta = new Vector2(1200, 90);
            _toast = AddText(toastRect.gameObject, "", 52, TextAlignmentOptions.Center, Color.white);
            _toast.gameObject.SetActive(false);

            var end = Panel("EndPanel", map, Anchor.Center, new Vector2(-380, 200), new Vector2(760, 400), PanelBlue);
            _endPanel = end.gameObject;
            _endTitle = Label(end, "", 80, TextAlignmentOptions.Center, Anchor.Top, new Vector2(-380, -20), new Vector2(760, 110));
            _endStars = Label(end, "", 40, TextAlignmentOptions.Center, Anchor.Top, new Vector2(-380, -140), new Vector2(760, 60));
            _endReward = Label(end, "", 30, TextAlignmentOptions.Center, Anchor.Top, new Vector2(-380, -200), new Vector2(760, 50));
            _endReward.color = Yellow;
            _endPrimary = PillButton(end, "Primary", Anchor.Bottom, new Vector2(-358, 40), new Vector2(232, 100), Green, OnEndPrimary, out _endPrimaryBg);
            _endPrimaryLabel = ButtonText(_endPrimary, "", 32);
            var again = PillButton(end, "Restart", Anchor.Bottom, new Vector2(-116, 40), new Vector2(232, 100), Blue, EndRestart, out _);
            ButtonText(again, "Jogar de novo", 30);
            var toMenu = PillButton(end, "Menu", Anchor.Bottom, new Vector2(126, 40), new Vector2(232, 100), Red, EndMenu, out _);
            ButtonText(toMenu, "Menu", 32);
            _endPanel.SetActive(false);

            // ---- Pausa: Continuar · Reiniciar · Menu · volumes (07/12: os mesmos das Configurações do menu)
            var pausePanel = Panel("PausePanel", map, Anchor.Center, new Vector2(-300, 340), new Vector2(600, 680), PanelBlue);
            _pausePanel = pausePanel.gameObject;
            Label(pausePanel, "PAUSA", 72, TextAlignmentOptions.Center, Anchor.Top, new Vector2(-300, -20), new Vector2(600, 100));
            var resume = PillButton(pausePanel, "Resume", Anchor.Top, new Vector2(-200, -140), new Vector2(400, 90), Green, TogglePause, out _);
            ButtonText(resume, "Continuar", 36);
            var restart = PillButton(pausePanel, "Restart", Anchor.Top, new Vector2(-200, -245), new Vector2(400, 90), Blue, PauseRestart, out _);
            ButtonText(restart, "Reiniciar", 36);
            var menu = PillButton(pausePanel, "Menu", Anchor.Top, new Vector2(-200, -350), new Vector2(400, 90), Red, PauseToMenu, out _);
            ButtonText(menu, "Menu", 36);
            VolumeRow(pausePanel, "Música", -475f, PlayerProfile.Data.Music, v => PlayerProfile.Data.Music = v);
            VolumeRow(pausePanel, "Efeitos", -565f, PlayerProfile.Data.Sfx, v => PlayerProfile.Data.Sfx = v);
            _pausePanel.SetActive(false);
        }

        void BuildShop()
        {
            // Coluna inteira com moldura de madeira
            var shop = NewRect("Shop", _safe);
            shop.anchorMin = new Vector2(1f - CameraRig.ShopFraction, 0f);
            shop.anchorMax = Vector2.one;
            shop.offsetMin = shop.offsetMax = Vector2.zero;
            var bg = shop.gameObject.AddComponent<Image>();
            bg.sprite = _art.Rounded;
            bg.type = Image.Type.Sliced;
            bg.color = Wood;
            var frame = shop.gameObject.AddComponent<Outline>();
            frame.effectColor = WoodDark;
            frame.effectDistance = new Vector2(6, -6);

            // Cabeçalho: nome do campeão escolhido (como o "QUINCY" no topo da loja do BTD6)
            var header = NewRect("Header", shop);
            header.anchorMin = new Vector2(0.04f, 1f);
            header.anchorMax = new Vector2(0.96f, 1f);
            header.pivot = new Vector2(0.5f, 1f);
            header.anchoredPosition = new Vector2(0f, -10f);
            header.sizeDelta = new Vector2(0f, 84f);
            var hbg = header.gameObject.AddComponent<Image>();
            hbg.sprite = _art.Rounded;
            hbg.type = Image.Type.Sliced;
            hbg.color = WoodDark;
            var titleRect = NewRect("Title", header);
            titleRect.anchorMin = new Vector2(0f, 0.42f); titleRect.anchorMax = Vector2.one;
            titleRect.offsetMin = titleRect.offsetMax = Vector2.zero;
            _shopTitle = AddText(titleRect.gameObject, "Loja", 34, TextAlignmentOptions.Center, Color.white);
            _shopTitle.textWrappingMode = TextWrappingModes.Normal;
            _shopTitle.enableAutoSizing = true;
            _shopTitle.fontSizeMin = 18;
            _shopTitle.fontSizeMax = 34;
            var subRect = NewRect("Subtitle", header);
            subRect.anchorMin = Vector2.zero; subRect.anchorMax = new Vector2(1f, 0.42f);
            subRect.offsetMin = subRect.offsetMax = Vector2.zero;
            _shopSubtitle = AddText(subRect.gameObject, "Toque num campeão", 22, TextAlignmentOptions.Center, new Color(1f, 0.9f, 0.6f));

            // Cartões: 2 colunas, largura relativa à coluna (anchors), altura fixa.
            const float cardH = 150f, top = 106f, gap = 12f;
            int row = 0;
            if (_sim.Loadout.Length > 0)
            {
                // Herói ocupa a linha inteira (como o cartão do herói no topo da loja do BTD6)
                var hc = Card(shop, "HeroCard", 0, row, true, cardH, top, gap, OnHeroCard, out _heroCardBg);
                _heroCard = hc.gameObject;
                var heroDrag = hc.gameObject.AddComponent<ShopDragSource>();
                heroDrag.Placer = _placer;
                heroDrag.Begin = () => { if (_placer.CurrentMode != TowerPlacer.Mode.PlaceHero) OnHeroCard(); };
                Photo(hc, HeroPhoto(), Anchor.Left, new Vector2(10, 0), 112);
                Label(hc, _heroShort, 30, TextAlignmentOptions.Left, Anchor.Left, new Vector2(128, 26), new Vector2(100, 44));
                _heroCardCost = Label(hc, "", 26, TextAlignmentOptions.Left, Anchor.Left, new Vector2(128, -22), new Vector2(100, 44));
                row++;
            }
            int defs = _sim.TowerDefs.Length;
            _cardBg = new Image[defs];
            _cardCost = new TMP_Text[defs];
            _cardIcon = new RawImage[defs];
            for (int i = 0; i < defs; i++)
            {
                int def = i;
                TowerArchetype arch = _sim.TowerDefs[i].Archetype;
                var c = Card(shop, "Tower" + i, i % 2, row + i / 2, false, cardH, top, gap, () => _placer.BeginTowerPlacement(def), out _cardBg[i]);
                var drag = c.gameObject.AddComponent<ShopDragSource>();   // arrastar o cartão até o mapa (estilo BTD6)
                drag.Placer = _placer;
                drag.Begin = () => _placer.EnsureTowerPlacement(def);
                Texture2D icon = UiArt.TowerIcon(arch);
                if (icon != null)
                {
                    // Ícone pintado (moldura de presas + plaquinha com moeda); o preço real vai escrito na plaquinha.
                    _cardBg[i].color = Color.clear;
                    var outline = c.GetComponent<Outline>();
                    if (outline != null) outline.enabled = false;
                    var ir = NewRect("Icon", c);
                    Stretch(ir);
                    var raw = ir.gameObject.AddComponent<RawImage>();
                    raw.texture = icon;
                    raw.raycastTarget = false;
                    var fit = ir.gameObject.AddComponent<AspectRatioFitter>();
                    fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                    fit.aspectRatio = (float)icon.width / icon.height;
                    _cardIcon[i] = raw;
                    var pr = NewRect("Price", ir);
                    pr.anchorMin = UiArt.PricePlate.min;
                    pr.anchorMax = UiArt.PricePlate.max;
                    pr.offsetMin = pr.offsetMax = Vector2.zero;
                    _cardCost[i] = AddText(pr.gameObject, "", 26, TextAlignmentOptions.Center, Color.white);
                    _cardCost[i].enableAutoSizing = true;
                    _cardCost[i].fontSizeMin = 12;
                    _cardCost[i].fontSizeMax = 26;
                }
                else
                {
                    Photo(c, TowerPhoto((int)arch), Anchor.Top, new Vector2(-50, -8), 100);
                    _cardCost[i] = Label(c, "", 28, TextAlignmentOptions.Center, Anchor.Bottom, new Vector2(-80, 6), new Vector2(160, 40));
                }
                if (_sim.IsArchetypeAllowed(_sim.TowerDefs[i])) _cardCost[i].SetText(Loc.Tr("{0}"), _sim.TowerCost(i));
                else _cardCost[i].SetText(Loc.Tr("Trava"));
            }

            // Inferior: habilidade à esquerda e iniciar/acelerar (verde) à direita
            Texture2D skillReady = _sim.Loadout.Length > 0 ? UiArt.SkillReady(_sim.Loadout[0].Id) : null;
            if (skillReady != null) BuildSkillArtButton(shop, skillReady, UiArt.SkillGlow(_sim.Loadout[0].Id));
            else
            {
                _skillButton = RoundButton(shop, "Skill", Anchor.BottomLeft, new Vector2(10, 22 + 104), 104, Yellow, OnSkillButton, out _skillBg).gameObject;
                Icon((RectTransform)_skillButton.transform, _art.BoltIcon, Anchor.Center, new Vector2(-36, 0), 72).raycastTarget = false;
                _skillCooldown = Box("Cooldown", (RectTransform)_skillButton.transform, Anchor.Center, new Vector2(-52, 0), new Vector2(104, 104), new Color(0f, 0f, 0f, 0.55f));
            }
            _skillCooldown.sprite = _art.Circle;
            _skillCooldown.type = Image.Type.Filled;
            _skillCooldown.fillMethod = Image.FillMethod.Radial360;
            _skillCooldown.fillOrigin = (int)Image.Origin360.Top;
            _skillCooldown.fillClockwise = false;
            _skillCooldown.raycastTarget = false;

            var play = RoundButton(shop, "Play", Anchor.BottomRight, new Vector2(-8 - 120, 18 + 120), 120, Green, OnPlayButton, out _playBg);
            _playIcon = Icon((RectTransform)play.transform, _art.PlayIcon, Anchor.Center, new Vector2(-44, 0), 88);
            _playIcon.raycastTarget = false;
        }

        /// <summary>
        /// Botão da habilidade com a arte do herói: pronto (pintura acesa), recarga (pintura escurecida + setor escuro
        /// girando + segundos) e brilho pulsando quando pronta; ao lançar, o brilho estoura.
        /// </summary>
        void BuildSkillArtButton(RectTransform shop, Texture2D ready, Texture2D glow)
        {
            const float w = 124f;
            float h = w * ready.height / ready.width;
            var r = NewRect("Skill", shop);
            Place(r, Anchor.BottomLeft, new Vector2(8, 16 + h), new Vector2(w, h));
            _skillButton = r.gameObject;
            _skillBg = r.gameObject.AddComponent<Image>();   // alvo do toque (transparente)
            _skillBg.color = Color.clear;
            var b = r.gameObject.AddComponent<Button>();
            b.targetGraphic = _skillBg;
            b.onClick.AddListener(OnSkillButton);

            if (glow != null)
            {
                var gr = NewRect("Glow", r);
                gr.anchorMin = gr.anchorMax = new Vector2(0.5f, 0.5f);
                gr.sizeDelta = new Vector2(w * glow.width / ready.width, h * glow.height / ready.height);
                _skillGlow = gr.gameObject.AddComponent<RawImage>();
                _skillGlow.texture = glow;
                _skillGlow.raycastTarget = false;
                _skillGlow.color = new Color(1f, 1f, 1f, 0f);
            }
            var ar = NewRect("Art", r);
            Stretch(ar);
            _skillArt = ar.gameObject.AddComponent<RawImage>();
            _skillArt.texture = ready;
            _skillArt.raycastTarget = false;

            var cr = NewRect("Cooldown", r);
            cr.anchorMin = cr.anchorMax = new Vector2(0.5f, 0.5f);
            cr.anchoredPosition = new Vector2(0f, -h * 0.03f);
            cr.sizeDelta = new Vector2(w * UiArt.SkillInnerDisc, w * UiArt.SkillInnerDisc);
            _skillCooldown = cr.gameObject.AddComponent<Image>();
            _skillCooldown.color = new Color(0f, 0f, 0f, 0.55f);

            var tr = NewRect("Seconds", cr);
            Stretch(tr);
            _skillCdText = AddText(tr.gameObject, "", 34, TextAlignmentOptions.Center, new Color(1f, 0.86f, 0.45f));
        }

        /// <summary>Cartão da loja em coluna <paramref name="col"/> (0/1) e linha <paramref name="row"/>; full = linha inteira.</summary>
        RectTransform Card(RectTransform shop, string name, int col, int row, bool full, float h, float top, float gap,
                           UnityAction onClick, out Image bg)
        {
            var r = NewRect(name, shop);
            r.anchorMin = new Vector2(full ? 0.06f : col == 0 ? 0.06f : 0.52f, 1f);
            r.anchorMax = new Vector2(full ? 0.94f : col == 0 ? 0.48f : 0.94f, 1f);
            r.pivot = new Vector2(0.5f, 1f);
            r.anchoredPosition = new Vector2(0f, -(top + row * (h + gap)));
            r.sizeDelta = new Vector2(0f, h);
            bg = r.gameObject.AddComponent<Image>();
            bg.sprite = _art.Rounded;
            bg.type = Image.Type.Sliced;
            bg.color = CardColor;
            var o = r.gameObject.AddComponent<Outline>();
            o.effectColor = WoodDark;
            o.effectDistance = new Vector2(3, -3);
            var b = r.gameObject.AddComponent<Button>();
            b.targetGraphic = bg;
            b.onClick.AddListener(onClick);
            b.onClick.AddListener(GameAudio.Click);
            return r;
        }

        void BuildUnitPanel(RectTransform map)
        {
            var unit = Panel("UnitPanel", map, Anchor.Left, new Vector2(16, 350), new Vector2(440, 740), PanelBlue);
            _unitPanel = unit.gameObject;
            _unitPhoto = Photo(unit, null, Anchor.TopLeft, new Vector2(14, -14), 120);
            _unitTitle = Label(unit, "", 34, TextAlignmentOptions.Left, Anchor.TopLeft, new Vector2(146, -40), new Vector2(280, 70));
            _unitTitle.textWrappingMode = TextWrappingModes.Normal;
            var prio = PillButton(unit, "Priority", Anchor.Top, new Vector2(-190, -150), new Vector2(380, 64), Blue, () => _placer.CyclePriority(), out _);
            _priorityLabel = ButtonText(prio, "", 28);

            _pathButtons = new Button[3];
            _pathBg = new Image[3];
            _pathName = new TMP_Text[3];
            _pathInfo = new TMP_Text[3];
            _pathRows = new GameObject[3];
            _pathInfoBtn = new GameObject[3];
            _metaLevels = GameSession.Odyssey == null && string.IsNullOrEmpty(GameSession.DailyKey);
            for (int p = 0; p < 3; p++)
            {
                int path = p;
                var rowRect = Panel("Path" + p, unit, Anchor.Top, new Vector2(-205, -228 - p * 128), new Vector2(410, 116), new Color(0f, 0f, 0f, 0.28f));
                _pathRows[p] = rowRect.gameObject;
                _pathName[p] = Label(rowRect, "", 30, TextAlignmentOptions.Left, Anchor.Left, new Vector2(14, 24), new Vector2(196, 44));
                _pathName[p].enableAutoSizing = true;   // "Transmutação" cabe ao lado do "!"
                _pathName[p].fontSizeMin = 20f;
                _pathName[p].fontSizeMax = 30f;
                var info = RoundButton(rowRect, "Info", Anchor.Right, new Vector2(-202, 52), 56, Yellow, () => ToggleUpgradeInfo(path), out _);
                ButtonText(info, "!", 38);
                _pathInfoBtn[p] = info.gameObject;
                _pathInfo[p] = Label(rowRect, "", 22, TextAlignmentOptions.Left, Anchor.Left, new Vector2(14, -24), new Vector2(240, 44));
                var b = PillButton(rowRect, "Buy", Anchor.Right, new Vector2(-140, 0), new Vector2(128, 92), Green, () => OnPathButton(path), out _pathBg[p]);
                ButtonText(b, "+", 54);
                _pathButtons[p] = b;
            }
            var sell = PillButton(unit, "Sell", Anchor.Bottom, new Vector2(-190, 18), new Vector2(380, 76), Red, () => _placer.Sell(), out _);
            _sellButton = sell.gameObject;
            _sellLabel = ButtonText(sell, "", 30);
            BuildUpgradeInfo(map);
        }

        /// <summary>Cartão ao lado do painel do campeão: o que cada nível do caminho dá. Toque fecha.</summary>
        void BuildUpgradeInfo(RectTransform map)
        {
            var card = Panel("UpgradeInfo", map, Anchor.Left, new Vector2(470, 350), new Vector2(560, 740), PanelBlue);
            var o = card.gameObject.AddComponent<Outline>();
            o.effectColor = Ink;
            o.effectDistance = new Vector2(4, -4);
            var close = card.gameObject.AddComponent<Button>();      // tocar no cartão fecha
            close.transition = Selectable.Transition.None;
            close.onClick.AddListener(HideUpgradeInfo);
            _upgradeInfoText = Label(card, "", 26, TextAlignmentOptions.TopLeft, Anchor.TopLeft, new Vector2(24, -20), new Vector2(500, 700));
            _upgradeInfoText.textWrappingMode = TextWrappingModes.Normal;
            _upgradeInfoText.enableAutoSizing = true;   // caminhos com muitos efeitos ainda cabem
            _upgradeInfoText.fontSizeMin = 16f;
            _upgradeInfoText.fontSizeMax = 26f;
            var x = RoundButton(card, "Close", Anchor.TopRight, new Vector2(-66, -10), 56, Red, HideUpgradeInfo, out _);
            ButtonText(x, "X", 32);
            _upgradeInfo = card.gameObject;
            _upgradeInfo.SetActive(false);

            // todos os textos de uma vez (zero-GC no combate): torre × caminho × níveis já comprados
            TowerDataSO[] defs = _sim.TowerDefs;
            int n = defs != null ? defs.Length : 0;
            _upgradeInfoCache = new string[n, 3, UpgradeState.MaxTier + 1];
            for (int d = 0; d < n; d++)
            {
                if (defs[d] == null) continue;
                int arch = (int)defs[d].Archetype;
                for (int p = 0; p < 3; p++)
                    for (int b = 0; b <= UpgradeState.MaxTier; b++)
                        _upgradeInfoCache[d, p, b] = Loc.TrAll(UpgradeInfoText.Build(defs[d], p, b, Loc.Tr(PathNames[arch, p]), _sim.MaxTier));
            }
        }

        void ToggleUpgradeInfo(int path)
        {
            if (_upgradeInfo.activeSelf && _infoPath == path) { HideUpgradeInfo(); return; }
            _infoPath = path;
            RefreshUpgradeInfo();
        }

        void HideUpgradeInfo()
        {
            _infoPath = -1;
            if (_upgradeInfo != null) _upgradeInfo.SetActive(false);
        }

        /// <summary>Mostra o texto pronto do caminho aberto (o destaque acompanha o nível comprado).</summary>
        void RefreshUpgradeInfo()
        {
            if (_infoPath < 0 || _upgradeInfoCache == null) return;
            int unit = _contextPedestal >= 0 ? _sim.PedestalUnit[_contextPedestal] : -1;
            if (unit < 0 || _sim.Units[unit].Kind != UnitKind.Tower) { HideUpgradeInfo(); return; }
            int def = _sim.Units[unit].DefIndex;
            if (def < 0 || def >= _upgradeInfoCache.GetLength(0)) { HideUpgradeInfo(); return; }
            int bought = Mathf.Clamp(_sim.Upgrades[unit].Get(_infoPath), 0, UpgradeState.MaxTier);
            _upgradeInfoText.SetText(Loc.Tr(_upgradeInfoCache[def, _infoPath, bought]));
            if (!_upgradeInfo.activeSelf) _upgradeInfo.SetActive(true);
        }

        // ================================================================== loop (zero-GC)
        void Update()
        {
            if (_sim == null) return;
            if (Screen.safeArea != _lastSafeArea) ApplySafeArea();
            UpdatePowerFx(Time.unscaledDeltaTime);

            if (_sim.Gold != _shownGold) { _shownGold = _sim.Gold; _gold.SetText(Loc.Tr("{0}"), _shownGold); }
            if (_sim.Lives != _shownLives) { _shownLives = _sim.Lives; _lives.SetText(Loc.Tr("{0}"), _shownLives); }
            if (_sim.WaveNumber != _shownWave || _sim.FreePlay != _shownFree)
            {
                _shownWave = _sim.WaveNumber;
                _shownFree = _sim.FreePlay;
                if (_shownFree) _wave.SetText(Loc.Tr("Onda {0} · Livre"), (float)_shownWave);
                else _wave.SetText(Loc.Tr("Onda {0}/{1}"), (float)_shownWave, (float)_sim.WaveCount);
            }

            // Chefe
            bool bossOn = _sim.BossActive;
            if (_bossBar.activeSelf != bossOn) _bossBar.SetActive(bossOn);
            if (bossOn) _bossFill.fillAmount = _sim.BossHpFraction;

            // Botão verde: ▶ entre ondas (com bônus de §8.5) · ▶▶ durante a onda (amarelo quando rápido)
            bool canCall = (_sim.Phase == SimPhase.Building || _sim.Phase == SimPhase.Intermission) && (_sim.WaveNumber < _sim.WaveCount || _sim.FreePlay);
            Sprite icon = canCall ? _art.PlayIcon : _art.FastIcon;
            if (_playIcon.sprite != icon) _playIcon.sprite = icon;
            _playBg.color = !canCall && _game.Speed >= FastSpeed ? Yellow : Green;
            _pauseBg.color = _game.Paused ? Yellow : Blue;
            if (canCall)
            {
                int countdown = Mathf.CeilToInt(_sim.PhaseTimer);
                int bonus = _sim.EarlyCallBonus;
                if (countdown != _shownCountdown || bonus != _shownBonus)
                {
                    _shownCountdown = countdown;
                    _shownBonus = bonus;
                    _nextInfo.SetText(Loc.Tr("Próxima onda em {0}s (adiantar: +{1} ouro)"), (float)countdown, (float)bonus);
                }
            }
            else if (_shownCountdown != -1) { _shownCountdown = -1; _nextInfo.SetText(Loc.Tr("")); }

            UpdatePowers();
            UpdateShop();
            UpdateHero();
            UpdateHint();
            UpdateContextAffordability();

            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f) _toast.gameObject.SetActive(false);
            }
        }

        void UpdateShop()
        {
            // Cabeçalho: nome e função do campeão escolhido (só reescreve quando muda)
            int sel = _placer.CurrentMode == TowerPlacer.Mode.PlaceTower ? _placer.ModeTower
                    : _placer.CurrentMode == TowerPlacer.Mode.PlaceHero ? 100 : -1;
            if (sel != _shownShopSel)
            {
                _shownShopSel = sel;
                if (sel == 100) { _shopTitle.SetText(Loc.Tr(_heroName)); _shopSubtitle.SetText(Loc.Tr("Herói · {0} ouro"), _sim.HeroCost(0)); }
                else if (sel >= 0)
                {
                    int a = (int)_sim.TowerDefs[sel].Archetype;
                    _shopTitle.SetText(Loc.Tr(_champNames[a]));
                    _shopSubtitle.SetText(Loc.Tr(ArchetypeSubtitles[a]));
                }
                else { _shopTitle.SetText(Loc.Tr("Loja")); _shopSubtitle.SetText(Loc.Tr("Toque num campeão")); }
            }

            for (int i = 0; i < _cardBg.Length; i++)
            {
                TowerDataSO def = _sim.TowerDefs[i];
                bool allowed = _sim.IsArchetypeAllowed(def);
                bool afford = _sim.Gold >= _sim.TowerCost(i) && _sim.CanAddTower(i);
                bool active = _placer.CurrentMode == TowerPlacer.Mode.PlaceTower && _placer.ModeTower == i;
                _cardCost[i].color = allowed && afford ? CostOk : CostBad;
                if (_cardIcon[i] != null)
                {
                    // arte pintada: escurece se não dá para comprar; o escolhido ganha halo amarelo e cresce
                    _cardIcon[i].color = active || (allowed && afford) ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1f);
                    _cardBg[i].color = active ? new Color(CardHot.r, CardHot.g, CardHot.b, 0.85f) : Color.clear;
                    float k = active ? 1.08f : 1f;
                    _cardIcon[i].rectTransform.localScale = new Vector3(k, k, 1f);
                    continue;
                }
                _cardBg[i].color = active ? CardHot : allowed ? CardColor : CardOff;
            }
        }

        void UpdateHero()
        {
            if (_heroCard == null)
            {
                if (_skillButton.activeSelf) _skillButton.SetActive(false);
                return;
            }
            int unit = _heroLocked ? -1 : _sim.HeroUnit[0];
            int state = _heroLocked ? 0 : unit >= 0 ? 2 : 1;
            if (state != _heroCardState)
            {
                _heroCardState = state;
                if (state == 0) _heroCardCost.SetText(Loc.Tr(_sim.Rules.NoHero ? "Sem herói" : "Fase 10"));
                else if (state == 1) _heroCardCost.SetText(Loc.Tr("{0}"), _sim.HeroCost(0));
                else _heroCardCost.SetText(Loc.Tr("Nível {0}"), _sim.HeroLevel[0]);
                _heroLevelShown = _sim.HeroLevel[0];
            }
            else if (state == 2 && _sim.HeroLevel[0] != _heroLevelShown)
            {
                _heroLevelShown = _sim.HeroLevel[0];
                _heroCardCost.SetText(Loc.Tr("Nível {0}"), _heroLevelShown);
            }
            bool placing = _placer.CurrentMode == TowerPlacer.Mode.PlaceHero;
            _heroCardBg.color = placing ? CardHot : !_heroLocked && unit < 0 ? CardColor : CardOff;
            _heroCardCost.color = _heroLocked || unit >= 0 || _sim.Gold >= _sim.HeroCost(0) ? CostOk : CostBad;

            bool showSkill = unit >= 0;
            if (_skillButton.activeSelf != showSkill) _skillButton.SetActive(showSkill);
            if (!showSkill) return;
            float max = _sim.HeroSkillCooldownMax(0);
            float cd = _sim.HeroCooldown[0];
            _skillCooldown.fillAmount = max > 0f ? cd / max : 0f;
            bool aiming = _placer.CurrentMode == TowerPlacer.Mode.AimSkill;
            if (_skillArt == null) { _skillBg.color = aiming ? Color.white : Yellow; return; }

            // Arte: escurecida na recarga com os segundos; pronta = brilho pulsando; mirando = brilho cheio.
            bool ready = cd <= 0f;
            _skillArt.color = ready ? Color.white : new Color(0.55f, 0.5f, 0.45f, 1f);
            int secs = ready ? 0 : Mathf.CeilToInt(cd);
            if (secs != _skillCdShown)
            {
                _skillCdShown = secs;
                if (secs > 0) _skillCdText.SetText(Loc.Tr("{0}s"), secs);
                else _skillCdText.SetText(Loc.Tr(""));
            }
            if (_skillGlow != null)
            {
                if (_skillFlash > 0f) _skillFlash = Mathf.Max(0f, _skillFlash - Time.unscaledDeltaTime * 2f);
                float pulse = ready ? 0.45f + 0.35f * Mathf.Sin(Time.unscaledTime * 4f) : 0f;
                float a = Mathf.Max(aiming ? 1f : pulse, _skillFlash);
                _skillGlow.color = new Color(1f, 1f, 1f, a);
                float k = 1f + 0.12f * _skillFlash;
                _skillGlow.rectTransform.localScale = new Vector3(k, k, 1f);
            }
        }

        /// <summary>Faixa de dica embaixo do mapa enquanto o jogador posiciona ou mira.</summary>
        void UpdateHint()
        {
            int code;
            switch (_placer.CurrentMode)
            {
                case TowerPlacer.Mode.PlaceTower:
                case TowerPlacer.Mode.PlaceHero: code = 1; break;
                case TowerPlacer.Mode.AimSkill: code = 2; break;
                default: code = 0; break;
            }
            if (code == _shownHint) return;
            _shownHint = code;
            _hintGo.SetActive(code != 0);
            if (code == 1) _hint.SetText(Loc.Tr("Segure no chão para ver o alcance e solte para colocar · ou toque duas vezes"));
            else if (code == 2) _hint.SetText(Loc.Tr("Caça de Fogo: toque onde quer o fogo · toque de novo para lançar"));
        }

        void OnHeroCard()
        {
            if (_heroLocked || !_sim.IsPlaying) { Toast("Krog é resgatado na fase 10", 1.6f); return; }
            if (_placer.CurrentMode == TowerPlacer.Mode.PlaceHero) { _placer.CancelMode(); return; }
            if (_sim.HeroUnit[0] >= 0) { _placer.Select(_sim.Units[_sim.HeroUnit[0]].Pedestal); return; }
            if (_sim.Gold >= _sim.HeroCost(0)) _placer.BeginHeroPlacement(0);
        }

        void OnSkillButton()
        {
            if (_placer.CurrentMode == TowerPlacer.Mode.AimSkill) { _placer.CancelMode(); return; }
            if (_sim.CanCastHeroSkill(0)) _placer.BeginSkillAim(0);
        }

        void OnPlayButton()
        {
            bool canCall = (_sim.Phase == SimPhase.Building || _sim.Phase == SimPhase.Intermission) && (_sim.WaveNumber < _sim.WaveCount || _sim.FreePlay);
            if (canCall) { _sim.StartNextWave(true); return; }
            _game.SetSpeed(_game.Speed >= FastSpeed ? 1 : FastSpeed);
            if (_pausePanel != null) _pausePanel.SetActive(_game.Paused);   // SetSpeed tira a pausa: o painel some junto (QA 03/12)
        }

        // ================================================================== painel de melhorias
        public void ShowContext(int pedestal)
        {
            _contextPedestal = pedestal;
            int unit = pedestal >= 0 ? _sim.PedestalUnit[pedestal] : -1;
            _unitPanel.SetActive(unit >= 0);
            if (unit < 0) { HideUpgradeInfo(); return; }

            TowerState t = _sim.Units[unit];
            bool isHero = t.Kind == UnitKind.Hero;
            for (int p = 0; p < 3; p++) { _pathRows[p].SetActive(true); _pathInfoBtn[p].SetActive(!isHero); }
            _sellButton.SetActive(!isHero && _sim.SellAllowed);
            _priorityLabel.SetText(Loc.Tr(PriorityNames[t.Priority]));
            if (isHero)
            {
                HideUpgradeInfo();
                SetPhoto(_unitPhoto, HeroPhoto(), 120);
                _unitTitle.SetText(Loc.Tr(_heroLevelTitle), _sim.HeroLevel[t.DefIndex]);
                _pathName[0].SetText(Loc.Tr("Treinar"));
                _pathName[1].SetText(Loc.Tr("Ouro do Tempo"));
                _pathName[2].SetText(Loc.Tr("Gemas"));
                UpdateContextAffordability(true);
                return;
            }
            int arch = t.Archetype;
            SetPhoto(_unitPhoto, TowerPhoto(arch), 120);
            _unitTitle.SetText(Loc.Tr(_champNames[arch]));
            for (int p = 0; p < 3; p++) _pathName[p].SetText(Loc.Tr(PathNames[arch, p]));
            _sellLabel.SetText(Loc.Tr("Vender  {0}"), _sim.SellValue(unit));
            UpdateContextAffordability(true);
            RefreshUpgradeInfo();   // outro campeão ou nível novo comprado: o cartão aberto acompanha
        }

        void UpdateContextAffordability(bool force = false)
        {
            if (_contextPedestal < 0) return;
            int unit = _sim.PedestalUnit[_contextPedestal];
            if (unit >= 0 && _sim.Units[unit].Kind == UnitKind.Hero) { UpdateHeroLevelRows(_sim.Units[unit].DefIndex, force); return; }
            if (unit < 0 || _sim.Units[unit].Kind != UnitKind.Tower) return;
            UpgradeState u = _sim.Upgrades[unit];
            for (int p = 0; p < 3; p++)
            {
                bool locked = _sim.IsPathLocked(unit, p);
                bool ok = _sim.CanUpgrade(unit, p);
                _pathButtons[p].interactable = ok;
                _pathBg[p].color = ok ? Green : CardOff;
                if (!force && Time.frameCount % 10 != 0) continue;   // texto: 6×/s basta
                int tier = u.Get(p);
                if (tier >= UpgradeState.MaxTier) _pathInfo[p].SetText(Loc.Tr("Nível 5 (máx.)"));
                else if (locked && tier + 1 > _sim.MaxTier)   // o próximo nível ainda não abriu nesta parte da Era 1
                    _pathInfo[p].SetText(Loc.Tr("Nível {0} libera no cap. {1}"), (float)(tier + 1), (float)BalanceFormulas.ChapterUnlockingTier(tier + 1));
                else if (locked) _pathInfo[p].SetText(Loc.Tr("Nível {0} · trava 5-2-0"), (float)tier);
                else _pathInfo[p].SetText(Loc.Tr("Nível {0} → {1} ouro"), (float)(tier + 1), (float)_sim.UpgradeCost(unit, p));
                _pathInfo[p].color = locked ? CostBad : ok ? CostOk : CostBad;
            }
        }

        // ================================================================== comprar nível do herói (07/12)
        // As três linhas de melhoria viram: ouro da fase · Ouro do Tempo · Gemas (preços em HeroLeveling).
        void OnPathButton(int path)
        {
            int unit = _contextPedestal >= 0 ? _sim.PedestalUnit[_contextPedestal] : -1;
            if (unit >= 0 && _sim.Units[unit].Kind == UnitKind.Hero) BuyHeroLevel(_sim.Units[unit].DefIndex, path);
            else _placer.Upgrade(path);
        }

        void BuyHeroLevel(int hero, int currency)
        {
            if (currency == 0) { _sim.BuyHeroLevel(hero); return; }
            if (!_metaLevels) { Toast("Desligado neste modo", 2f); return; }
            if (!_sim.CanGrantHeroLevel(hero)) { Toast("Ouro do Tempo e Gemas só sobem até o nível 10", 2.5f); return; }
            int gap = _sim.HeroXpToNext(hero);
            bool paid = currency == 1 ? PlayerProfile.TrySpendGold(HeroLeveling.TimeGoldCost(gap))
                                      : PlayerProfile.TrySpendGems(HeroLeveling.GemCost(gap));
            if (!paid) { Toast(currency == 1 ? "Ouro do Tempo insuficiente" : "Gemas insuficientes", 2f); return; }
            _sim.GrantHeroLevel(hero);
        }

        void UpdateHeroLevelRows(int hero, bool force)
        {
            bool max = _sim.HeroLevel[hero] >= HeroLeveling.MaxLevel;
            bool meta = _metaLevels && _sim.CanGrantHeroLevel(hero);
            int gap = _sim.HeroXpToNext(hero);
            int tg = HeroLeveling.TimeGoldCost(gap), gems = HeroLeveling.GemCost(gap);
            bool ok0 = _sim.CanBuyHeroLevel(hero);
            bool ok1 = meta && PlayerProfile.Data.Gold >= tg;
            bool ok2 = meta && PlayerProfile.Data.Gems >= gems;
            SetHeroRow(0, ok0); SetHeroRow(1, ok1); SetHeroRow(2, ok2);
            if (!force && Time.frameCount % 10 != 0) return;
            if (max) { for (int p = 0; p < 3; p++) { _pathInfo[p].SetText(Loc.Tr("Nível 20 (máx.)")); _pathInfo[p].color = CostOk; } return; }
            _pathInfo[0].SetText(Loc.Tr("+1 nível → {0} ouro"), (float)_sim.HeroLevelGoldCost(hero));
            _pathInfo[0].color = ok0 ? CostOk : CostBad;
            for (int p = 1; p < 3; p++)
            {
                if (!_metaLevels) _pathInfo[p].SetText(Loc.Tr("Desligado neste modo"));
                else if (!meta) _pathInfo[p].SetText(Loc.Tr("Só até o nível 10"));
                else if (p == 1) _pathInfo[p].SetText(Loc.Tr("+1 nível → {0} (tem {1})"), (float)tg, (float)PlayerProfile.Data.Gold);
                else _pathInfo[p].SetText(Loc.Tr("+1 nível → {0} (tem {1})"), (float)gems, (float)PlayerProfile.Data.Gems);
                _pathInfo[p].color = (p == 1 ? ok1 : ok2) ? CostOk : CostBad;
            }
        }

        void SetHeroRow(int p, bool ok)
        {
            _pathButtons[p].interactable = ok;
            _pathBg[p].color = ok ? Green : CardOff;
        }

        // ================================================================== eventos
        public void OnGameEvent(in GameEvent e)
        {
            switch (e.Type)
            {
                case GameEventType.WaveStarted:
                    if (_sim.Level.Boss != null && e.A == _sim.WaveCount) Toast(_bossToast);
                    break;
                case GameEventType.PedestalTelegraph:
                    Toast("Pisão Glacial!", 1.2f);
                    break;
                case GameEventType.SkillCast:
                    _skillFlash = 1f;   // estouro do brilho no botão
                    if (_skillToast.Length > 0) Toast(_skillToast, 1.4f);
                    break;
                case GameEventType.PowerUsed:
                    if (e.A >= 0 && e.A < _powerToasts.Length) { Toast(_powerToasts[e.A], 1.6f); PowerFlash((PowerId)e.A); }
                    break;
                case GameEventType.HeroLevelUp:
                    if (e.B >= 2 && e.B < _heroLevelToasts.Length) Toast(_heroLevelToasts[e.B], _heroMilestone[e.B] ? 4f : 2f);
                    if (_contextPedestal >= 0) ShowContext(_contextPedestal);
                    break;
                case GameEventType.HeroRescued:
                    Toast(_rescueToast, 4f);
                    break;
                case GameEventType.Victory:
                case GameEventType.Defeat:
                    ShowEnd(e.Type == GameEventType.Victory, (int)e.Value);
                    break;
                case GameEventType.TowerSold:
                case GameEventType.TowerUpgraded:
                    if (_contextPedestal >= 0) ShowContext(_contextPedestal);
                    break;
            }
        }

        void TogglePause()
        {
            _game.TogglePause();
            _pausePanel.SetActive(_game.Paused);
            if (!_game.Paused) PlayerProfile.Save();   // grava o volume mexido na pausa (o arrasto só muda a memória)
        }

        /// <summary>Linha "Música/Efeitos" com barra deslizante; o GameAudio lê o volume a cada quadro (efeito na hora).</summary>
        void VolumeRow(RectTransform panel, string label, float y, float value, UnityAction<float> onChange)
        {
            Label(panel, label, 30, TextAlignmentOptions.Left, Anchor.Top, new Vector2(-260, y), new Vector2(180, 60));
            var track = Panel(label + "Slider", panel, Anchor.Top, new Vector2(-70, y - 12), new Vector2(330, 36), new Color(0f, 0f, 0f, 0.35f));
            var fillArea = NewRect("Fill Area", track);
            Stretch(fillArea);
            var fill = Panel("Fill", fillArea, Anchor.TopLeft, Vector2.zero, Vector2.zero, Yellow);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(0f, 1f);
            fill.pivot = new Vector2(0f, 0.5f);
            fill.offsetMin = fill.offsetMax = Vector2.zero;
            var handleArea = NewRect("Handle Slide Area", track);
            Stretch(handleArea);
            var handle = Panel("Handle", handleArea, Anchor.TopLeft, Vector2.zero, new Vector2(44, 56), Color.white);
            handle.anchorMin = handle.anchorMax = new Vector2(0f, 0.5f);
            handle.pivot = new Vector2(0.5f, 0.5f);
            handle.anchoredPosition = Vector2.zero;
            var s = track.gameObject.AddComponent<Slider>();
            s.fillRect = fill;
            s.handleRect = handle;
            s.targetGraphic = handle.GetComponent<Image>();
            s.direction = Slider.Direction.LeftToRight;
            s.minValue = 0f;
            s.maxValue = 1f;
            s.value = Mathf.Clamp01(value);
            s.onValueChanged.AddListener(onChange);
        }

        static void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);   // mesma fase

        static void GoToMenu()
        {
            if (Application.CanStreamedLevelBeLoaded(GameSession.MenuScene)) SceneManager.LoadScene(GameSession.MenuScene);
            else Debug.LogWarning("[HUD] Cena MainMenu fora do Build Settings: rode Tools ▸ Chrono ▸ Criar menu inicial.");
        }

        void ShowEnd(bool won, int stars)
        {
            _pausePanel.SetActive(false);
            _unitPanel.SetActive(false);
            HideUpgradeInfo();
            _endPanel.SetActive(true);
            _endPrimary.gameObject.SetActive(true);

            if (won)
            {
                // Vitória (uma vez): progresso da conta, medalha da dificuldade/modo e convite para o Modo Livre
                if (!_victoryRecorded)
                {
                    _victoryRecorded = true;
                    GameSession.SaveStars(_sim.Level, stars);
                    CommitPowers(false);   // o RecordResult abaixo grava tudo de uma vez
                    float time = _sim.ElapsedSeconds;
                    bool record = PlayerProfile.SubmitTime(_sim.Level.name, time);
                    _timeLine = Loc.Tr("Tempo ") + FormatTime(time) + (record ? Loc.Tr("  ·  RECORDE!") : Loc.Tr("  ·  recorde ") + FormatTime(PlayerProfile.BestTime(_sim.Level.name)));
                    MatchReward reward = PlayerProfile.RecordResult(_sim.Level, true, stars, _sim.Rules);
                    ClearSaveOfThisLevel();
                    _endReward.SetText(Loc.TrAll(reward.NewMedal ? "+{0} Ouro do Tempo   +{1} XP   Nova medalha!" : "+{0} Ouro do Tempo   +{1} XP"),
                                       (float)reward.Gold, (float)reward.Xp);
                    RewardToasts(reward);
                    ClaimDailyIfThisIsIt();   // depois dos outros avisos: o do desafio é o que fica na tela
                    ClaimQuestIfActive();
                }
                _endTitle.SetText(Loc.Tr("VITÓRIA!"));
                _endTitle.color = Yellow;
                _endStars.SetText(Loc.TrAll("Estrelas: " + stars + "/3   ·   " + _timeLine));
                if (GameSession.Odyssey != null) { OdysseyVictory(); return; }
                _endPrimaryLabel.SetText(Loc.Tr("Modo Livre"));
                SetPrimary(true, Green);
                return;
            }

            if (_sim.FreePlay)
            {
                // O Modo Livre acabou: a vitória já foi registrada
                _endTitle.SetText(Loc.Tr("FIM DO MODO LIVRE"));
                _endTitle.color = Yellow;
                _endStars.SetText(Loc.Tr("Você chegou à onda {0}"), _sim.WaveNumber);
                _endReward.SetText(Loc.Tr(""));
                _endPrimary.gameObject.SetActive(false);
                return;
            }

            // Derrota: o resultado só é gravado ao sair (Jogar de novo / Menu), porque o jogador pode continuar
            _pendingDefeat = true;
            if (GameSession.Odyssey != null)
            {
                OdysseyRun run = GameSession.Odyssey;
                _endTitle.SetText(Loc.Tr("DERROTA"));
                _endTitle.color = ArtLibrary.BossRed;
                _endStars.SetText(Loc.TrAll("A Odisseia acabou na ilha " + (run.Island + 1) + " de " + OdysseyDef.IslandCount));
                _endReward.SetText(Loc.Tr("Jogar de novo recomeça da ilha 1"));
                _endPrimary.gameObject.SetActive(false);
                // "Jogar de novo" volta para a primeira ilha com as vidas cheias
                run.Island = 0;
                run.Lives = run.Def.StartLives;
                LevelDataSO first = OdysseyLevel(run.Def.Island0);
                if (first != null) GameSession.SelectedLevel = first;
                return;
            }
            _endTitle.SetText(Loc.Tr("DERROTA"));
            _endTitle.color = ArtLibrary.BossRed;
            _endStars.SetText(Loc.Tr("Os inimigos passaram"));
            int cost = ProgressionRules.ContinueCost(_sim.Continues);
            if (_sim.CanContinue)
            {
                bool afford = PlayerProfile.Data.Gold >= cost;
                _endReward.SetText(Loc.Tr("Continuar custa {0} Ouro do Tempo (você tem {1})"), (float)cost, (float)PlayerProfile.Data.Gold);
                _endPrimaryLabel.SetText(Loc.Tr("Continuar"));
                SetPrimary(afford, Green);
            }
            else
            {
                _endReward.SetText(Loc.Tr(_sim.Rules.NoContinue ? "Este modo não deixa continuar" : "O chefe passou: não dá para continuar"));
                _endPrimary.gameObject.SetActive(false);
            }
        }

        void SetPrimary(bool enabled, Color color)
        {
            _endPrimary.interactable = enabled;
            _endPrimaryBg.color = enabled ? color : CardOff;
        }

        void RewardToasts(in MatchReward reward)
        {
            if (reward.HeroUnlocked > 0)
            {
                HeroInfo hero = HeroRoster.Get(reward.HeroUnlocked);
                if (hero != null) Toast(hero.Name + " foi resgatado! Veja no Salão dos Heróis", 4f);
            }
            else if (reward.LevelsGained > 0) Toast("Nível " + PlayerProfile.Data.Level + "!  +" + reward.LevelUpGold + " Ouro do Tempo", 3f);
        }

        // ================================================================== Odisseia
        LevelDataSO OdysseyLevel(int levelIndex)
        {
            CampaignSO c = _game.Campaign;
            if (c == null || c.Eras == null || c.Eras.Length == 0 || c.Eras[0] == null || c.Eras[0].Levels == null) return null;
            LevelDataSO[] levels = c.Eras[0].Levels;
            return levelIndex >= 0 && levelIndex < levels.Length ? levels[levelIndex] : null;
        }

        void OdysseyVictory()
        {
            OdysseyRun run = GameSession.Odyssey;
            if (run.Island + 1 < OdysseyDef.IslandCount)
            {
                _endTitle.SetText(Loc.TrAll("ILHA " + (run.Island + 1) + " VENCIDA!"));
                _endReward.SetText(Loc.TrAll("Vidas que sobraram: " + _sim.Lives + " · seguem para a próxima ilha"));
                _endPrimaryLabel.SetText(Loc.Tr("Próxima ilha"));
                SetPrimary(true, Green);
                return;
            }
            bool first = PlayerProfile.TryCompleteOdyssey(run.Def.WeekKey, run.Def.RewardGold, run.Def.RewardGems);
            _endTitle.SetText(Loc.Tr("ODISSEIA COMPLETA!"));
            _endReward.SetText(Loc.TrAll(first ? "+" + run.Def.RewardGold + " Ouro do Tempo   +" + run.Def.RewardGems + " Gemas"
                                     : "Já completada nesta semana"));
            _endPrimary.gameObject.SetActive(false);
            run.Island = 0;   // "Jogar de novo" recomeça a odisseia
            run.Lives = run.Def.StartLives;
            LevelDataSO firstIsland = OdysseyLevel(run.Def.Island0);
            if (firstIsland != null) GameSession.SelectedLevel = firstIsland;
        }

        void NextOdysseyIsland()
        {
            OdysseyRun run = GameSession.Odyssey;
            LevelDataSO next = OdysseyLevel(run.Def.IslandLevel(run.Island + 1));
            if (next == null) { Toast("Fase da próxima ilha não encontrada", 2f); return; }
            CommitPowers();
            run.Lives = _sim.Lives;
            run.Island++;
            GameSession.SelectedLevel = next;
            SceneManager.LoadScene(GameSession.GameplayScene);
        }

        /// <summary>Botão verde do fim: Modo Livre (vitória) ou Continuar (derrota).</summary>
        void OnEndPrimary()
        {
            if (_sim.Phase == SimPhase.Won && GameSession.Odyssey != null) { NextOdysseyIsland(); return; }
            if (_sim.Phase == SimPhase.Won)
            {
                if (!_sim.EnterFreePlay()) return;
                _endPanel.SetActive(false);
                Toast("Modo Livre: as ondas não acabam mais e ficam cada vez mais fortes!", 3.5f);
                return;
            }
            if (!_sim.CanContinue) return;
            if (!PlayerProfile.TryPayContinue(_sim.Continues)) { Toast("Ouro do Tempo insuficiente", 2f); return; }
            _sim.Continue();
            _pendingDefeat = false;
            _endPanel.SetActive(false);
            Toast("Continuando! Vidas restauradas", 2.5f);
        }

        string _timeLine = "";

        static string FormatTime(float seconds)
        {
            int s = Mathf.Max(0, Mathf.RoundToInt(seconds));
            return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
        }

        // ================================================================== poderes (BTD6 Powers)
        void BuildPowerBar(RectTransform map)
        {
            _powerButtons = new Button[Powers.Count];
            _powerBg = new Image[Powers.Count];
            _powerCountLabel = new TMP_Text[Powers.Count];
            _powerToasts = new string[Powers.Count];
            _powerInfoText = new string[Powers.Count];
            // tinta da tela por cima do mapa e por baixo dos botões (não pega toque)
            var tintRect = NewRect("PowerTint", map);
            Stretch(tintRect);
            tintRect.SetAsFirstSibling();
            _screenTint = tintRect.gameObject.AddComponent<Image>();
            _screenTint.raycastTarget = false;
            _screenTint.color = Color.clear;
            _screenTint.enabled = false;
            // cartão de explicação (botão "!" de cada poder)
            var info = Panel("PowerInfo", map, Anchor.BottomLeft, new Vector2(20, 262), new Vector2(780, 140), PanelBlue);
            _powerInfo = info.gameObject;
            _powerInfoLabel = Label(info, "", 28, TextAlignmentOptions.Left, Anchor.TopLeft, new Vector2(20, -10), new Vector2(740, 120));
            _powerInfoLabel.textWrappingMode = TextWrappingModes.Normal;
            _powerInfo.SetActive(false);
            Color[] colors =
            {
                new Color32(120, 110, 100, 255), new Color32(90, 170, 220, 255), new Color32(230, 120, 40, 255),
                new Color32(170, 60, 50, 255), new Color32(130, 90, 50, 255),
            };
            for (int i = 0; i < Powers.Count; i++)
            {
                var id = (PowerId)i;
                _powerCount[i] = PlayerProfile.PowerCount(id);
                _powerShown[i] = -1;
                _powerToasts[i] = Loc.Tr(Powers.Name(id)) + "!";
                int index = i;
                _powerButtons[i] = PillButton(map, "Power" + i, Anchor.BottomLeft, new Vector2(20 + i * 156, 18), new Vector2(146, 84), colors[i], () => OnPower(index), out _powerBg[i]);
                ButtonText(_powerButtons[i], Powers.ShortName(id), 24);
                _powerCountLabel[i] = Label((RectTransform)_powerButtons[i].transform, "", 24, TextAlignmentOptions.Right, Anchor.TopRight, new Vector2(-66, -2), new Vector2(60, 30));
                _powerCountLabel[i].color = Yellow;
                _powerInfoText[i] = "<b>" + Loc.Tr(Powers.Name(id)) + "</b>\n" + Loc.Tr(Powers.Description(id));
                var help = RoundButton((RectTransform)_powerButtons[i].transform, "Info", Anchor.TopLeft, new Vector2(-14, 20), 44, Yellow, () => TogglePowerInfo(index), out _);
                ButtonText(help, "!", 30);
            }
            if (_sim.Rules.NoPowers)
                for (int i = 0; i < Powers.Count; i++) _powerButtons[i].gameObject.SetActive(false);
        }

        void UpdatePowers()
        {
            if (_sim.Rules.NoPowers) return;
            bool ready = _sim.PowerCooldown <= 0f && _sim.IsPlaying;
            for (int i = 0; i < Powers.Count; i++)
            {
                if (_powerCount[i] != _powerShown[i])
                {
                    _powerShown[i] = _powerCount[i];
                    _powerCountLabel[i].SetText(Loc.Tr("×{0}"), _powerCount[i]);
                }
                bool ok = ready && _powerCount[i] > 0 && _sim.CanUsePower((PowerId)i);
                if (_powerButtons[i].interactable != ok) _powerButtons[i].interactable = ok;
            }
        }

        void TogglePowerInfo(int i)
        {
            bool show = _powerInfoShown != i || !_powerInfo.activeSelf;
            _powerInfo.SetActive(show);
            _powerInfoShown = show ? i : -1;
            if (!show) return;
            _powerInfoLabel.SetText(_powerInfoText[i]);
            _powerInfoTimer = 5f;
        }

        /// <summary>Clarão/tinta da tela ao usar um poder; a Era do Gelo segura a tela azulada enquanto dura.</summary>
        void PowerFlash(PowerId p)
        {
            switch (p)
            {
                case PowerId.FrostAge: _tintColor = new Color(0.55f, 0.85f, 1f, 0.22f); _tintHold = Powers.FrostDuration - 1f; _tintFade = 1f; break;
                case PowerId.StoneRain: _tintColor = new Color(0.55f, 0.42f, 0.3f, 0.25f); _tintHold = 0.3f; _tintFade = 0.6f; break;
                case PowerId.Bonfire: _tintColor = new Color(1f, 0.65f, 0.2f, 0.22f); _tintHold = 0.2f; _tintFade = 0.8f; break;
                case PowerId.WarDrums: _tintColor = new Color(0.9f, 0.2f, 0.15f, 0.18f); _tintHold = 0.15f; _tintFade = 0.6f; break;
                default: _tintColor = new Color(0.7f, 0.5f, 0.25f, 0.2f); _tintHold = 0.2f; _tintFade = 0.7f; break;
            }
            _tintTime = 0f;
            _screenTint.enabled = true;
        }

        void UpdatePowerFx(float dt)
        {
            if (_powerInfo != null && _powerInfo.activeSelf)
            {
                _powerInfoTimer -= dt;
                if (_powerInfoTimer <= 0f) { _powerInfo.SetActive(false); _powerInfoShown = -1; }
            }
            if (_screenTint == null || !_screenTint.enabled) return;
            _tintTime += dt;
            float k = _tintTime <= _tintHold ? 1f : 1f - (_tintTime - _tintHold) / _tintFade;
            if (k <= 0f) { _screenTint.enabled = false; return; }
            Color c = _tintColor;
            c.a *= k;
            _screenTint.color = c;
        }

        void OnPower(int i)
        {
            if (_powerCount[i] <= 0) return;
            if (!_sim.UsePower((PowerId)i)) return;
            _powerCount[i]--;
            _powersDirty = true;
        }

        /// <summary>Passa o estoque de poderes do HUD para a conta (grava no disco se <paramref name="save"/>).</summary>
        public void CommitPowers(bool save = true)
        {
            if (!_powersDirty) return;
            _powersDirty = false;
            for (int i = 0; i < Powers.Count; i++) PlayerProfile.SetPowerCount((PowerId)i, _powerCount[i]);
            if (save) PlayerProfile.Save();
        }

        void RecordPendingDefeat()
        {
            if (!_pendingDefeat) return;
            _pendingDefeat = false;
            CommitPowers(false);
            PlayerProfile.RecordResult(_sim.Level, false, 0, _sim.Rules);
            ClearSaveOfThisLevel();
        }

        /// <summary>Menu pela pausa: guarda a partida (BTD6) para continuar depois no começo desta onda.</summary>
        void PauseRestart()
        {
            RecordPendingDefeat();   // derrota na tela de fim + pausa também conta (QA 03/12)
            CommitPowers();
            Restart();
        }

        void PauseToMenu()
        {
            RecordPendingDefeat();   // QA 03/12: antes, pausa → menu depois de perder não gravava a derrota
            CommitPowers();
            _game.SaveMatch();
            GoToMenu();
        }

        /// <summary>Missão com história vencida: prêmio na primeira vez e o fim da história no painel.</summary>
        void ClaimQuestIfActive()
        {
            QuestDef q = GameSession.ActiveQuest;   // continua ativa: "Jogar de novo" repete a missão
            if (q == null || _sim.Level.LevelInEra - 1 != q.LevelIndex) return;
            bool first = PlayerProfile.TryCompleteQuest(q);
            _endReward.SetText(Loc.Tr(q.Outro));
            _endReward.fontSize = 24;
            _endReward.textWrappingMode = TextWrappingModes.Normal;
            Toast(first ? "Missão cumprida: " + q.Title + "!  +" + q.RewardGold + " Ouro do Tempo +" + q.RewardGems + " Gemas"
                        : "Missão cumprida de novo: " + q.Title, 4f);
        }

        /// <summary>Desafio do Dia vencido: bônus uma vez por dia, se a fase e as regras são as do dia.</summary>
        void ClaimDailyIfThisIsIt()
        {
            string key = GameSession.DailyKey;
            GameSession.DailyKey = null;
            if (string.IsNullOrEmpty(key)) return;
            // o dia do desafio é o da chave (partida que atravessa a meia-noite UTC também paga) — QA 03/12
            System.DateTime day = System.DateTime.UtcNow;
            if (System.DateTime.TryParseExact(key, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.AssumeUniversal | System.Globalization.DateTimeStyles.AdjustToUniversal, out System.DateTime parsed))
                day = parsed.AddHours(12);
            DailyInfo daily = DailyChallenge.For(day);
            if (daily.DayKey != key || daily.LevelIndex != _sim.Level.LevelInEra - 1
                || daily.Difficulty != _sim.Rules.Difficulty || daily.Mode != _sim.Rules.Mode) return;
            if (PlayerProfile.TryClaimDaily(key, daily.Gold, daily.Gems))
                Toast("Desafio do Dia vencido! +" + daily.Gold + " Ouro do Tempo +" + daily.Gems + " Gemas", 4f);
        }

        void ClearSaveOfThisLevel()
        {
            // só apaga a partida salva que é DESTA partida (missão igual; Odisseia não tem save) — QA 03/12
            if (GameSession.Odyssey != null) return;
            if (MatchSave.TryLoadFor(_sim.Level, out SavedMatch s) && s.QuestId == (GameSession.QuestId ?? "")) MatchSave.Clear();
        }

        void EndRestart()
        {
            RecordPendingDefeat();
            CommitPowers();
            Restart();
        }

        void EndMenu()
        {
            RecordPendingDefeat();
            CommitPowers();
            GoToMenu();
        }

        void Toast(string text, float seconds = 2.5f)
        {
            _toast.SetText(Loc.Tr(text));
            _toast.gameObject.SetActive(true);
            _toastTimer = seconds;
        }

        // ================================================================== helpers de layout
        enum Anchor { TopLeft, Top, TopRight, Left, Center, Right, BottomLeft, Bottom, BottomRight }

        static Vector2 AnchorPoint(Anchor a)
        {
            switch (a)
            {
                case Anchor.TopLeft: return new Vector2(0f, 1f);
                case Anchor.Top: return new Vector2(0.5f, 1f);
                case Anchor.TopRight: return new Vector2(1f, 1f);
                case Anchor.Left: return new Vector2(0f, 0.5f);
                case Anchor.Right: return new Vector2(1f, 0.5f);
                case Anchor.BottomLeft: return new Vector2(0f, 0f);
                case Anchor.Bottom: return new Vector2(0.5f, 0f);
                case Anchor.BottomRight: return new Vector2(1f, 0f);
                default: return new Vector2(0.5f, 0.5f);
            }
        }

        void ApplySafeArea()
        {
            Rect sa = Screen.safeArea;
            _lastSafeArea = sa;
            if (Screen.width <= 0 || Screen.height <= 0) return;
            _safe.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
            _safe.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        static GameObject Fill(RectTransform parent)
        {
            var r = NewRect("Text", parent);
            Stretch(r);
            return r.gameObject;
        }

        /// <summary>
        /// Retângulo ancorado em <paramref name="a"/>; <paramref name="pos"/> é o canto superior esquerdo do
        /// elemento relativo ao ponto da âncora (pivô no canto superior esquerdo).
        /// </summary>
        static RectTransform Place(RectTransform r, Anchor a, Vector2 pos, Vector2 size)
        {
            r.anchorMin = r.anchorMax = AnchorPoint(a);
            r.pivot = new Vector2(0f, 1f);
            r.anchoredPosition = pos;
            r.sizeDelta = size;
            return r;
        }

        RectTransform Panel(string name, RectTransform parent, Anchor a, Vector2 pos, Vector2 size, Color color)
        {
            var r = Place(NewRect(name, parent), a, pos, size);
            var img = r.gameObject.AddComponent<Image>();
            img.sprite = _art.Rounded;
            img.type = Image.Type.Sliced;
            img.color = color;
            return r;
        }

        Image Box(string name, RectTransform parent, Anchor a, Vector2 pos, Vector2 size, Color color)
        {
            var r = NewRect(name, parent);
            r.anchorMin = r.anchorMax = AnchorPoint(a);
            r.pivot = new Vector2(0f, 0.5f);
            r.anchoredPosition = pos;
            r.sizeDelta = size;
            var img = r.gameObject.AddComponent<Image>();
            img.sprite = _art.Rounded;
            img.type = Image.Type.Sliced;
            img.color = color;
            return img;
        }

        /// <summary>Ícone quadrado; para Left/Center/Right o <paramref name="pos"/>.y é o centro vertical.</summary>
        Image Icon(RectTransform parent, Sprite sprite, Anchor a, Vector2 pos, float size)
        {
            var r = NewRect("Icon", parent);
            r.anchorMin = r.anchorMax = AnchorPoint(a);
            bool midRow = a == Anchor.Left || a == Anchor.Center || a == Anchor.Right;
            r.pivot = new Vector2(0f, midRow ? 0.5f : 1f);
            r.anchoredPosition = pos;
            r.sizeDelta = new Vector2(size, size);
            var img = r.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            return img;
        }

        TMP_Text Label(RectTransform parent, string text, float size, TextAlignmentOptions align, Anchor a, Vector2 pos, Vector2 box)
        {
            var r = NewRect("Label", parent);
            r.anchorMin = r.anchorMax = AnchorPoint(a);
            bool midRow = a == Anchor.Left || a == Anchor.Center || a == Anchor.Right;
            r.pivot = new Vector2(0f, midRow ? 0.5f : a == Anchor.Bottom || a == Anchor.BottomLeft || a == Anchor.BottomRight ? 0f : 1f);
            if (align == TextAlignmentOptions.Right && (a == Anchor.TopRight || a == Anchor.Right || a == Anchor.BottomRight))
                r.pivot = new Vector2(1f, r.pivot.y);
            r.anchoredPosition = pos;
            r.sizeDelta = box;
            return AddText(r.gameObject, text, size, align, Color.white);
        }

        /// <summary>Texto branco com contorno grosso escuro (leitura do BTD6 sobre qualquer fundo).</summary>
        TMP_Text AddText(GameObject go, string text, float size, TextAlignmentOptions align, Color color)
        {
            var t = go.AddComponent<TextMeshProUGUI>();
            if (_font != null) t.font = _font;
            t.fontSize = size;
            t.fontStyle = FontStyles.Bold;
            t.alignment = align;
            t.color = color;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.outlineWidth = 0.32f;
            t.outlineColor = Ink;
            t.SetText(Loc.TrAll(text));   // montagem da tela (fora do combate)
            return t;
        }

        Button PillButton(RectTransform parent, string name, Anchor a, Vector2 pos, Vector2 size, Color color, UnityAction onClick, out Image bg)
        {
            var r = NewRect(name, parent);
            r.anchorMin = r.anchorMax = AnchorPoint(a);
            bool midRow = a == Anchor.Left || a == Anchor.Center || a == Anchor.Right;
            r.pivot = new Vector2(0f, midRow ? 0.5f : a == Anchor.Bottom || a == Anchor.BottomLeft || a == Anchor.BottomRight ? 0f : 1f);
            r.anchoredPosition = pos;
            r.sizeDelta = size;
            bg = r.gameObject.AddComponent<Image>();
            bg.sprite = _art.Rounded;
            bg.type = Image.Type.Sliced;
            bg.color = color;
            var o = r.gameObject.AddComponent<Outline>();
            o.effectColor = Ink;
            o.effectDistance = new Vector2(3, -3);
            var b = r.gameObject.AddComponent<Button>();
            b.targetGraphic = bg;
            b.onClick.AddListener(onClick);   // delegates criados no carregamento, nunca no loop
            b.onClick.AddListener(GameAudio.Click);
            return b;
        }

        /// <summary>Botão redondo (pos = canto superior esquerdo relativo à âncora).</summary>
        Button RoundButton(RectTransform parent, string name, Anchor a, Vector2 pos, float size, Color color, UnityAction onClick, out Image bg)
        {
            var r = Place(NewRect(name, parent), a, pos, new Vector2(size, size));
            bg = r.gameObject.AddComponent<Image>();
            bg.sprite = _art.Circle;
            bg.color = color;
            var o = r.gameObject.AddComponent<Outline>();
            o.effectColor = Ink;
            o.effectDistance = new Vector2(4, -4);
            var b = r.gameObject.AddComponent<Button>();
            b.targetGraphic = bg;
            b.onClick.AddListener(onClick);
            b.onClick.AddListener(GameAudio.Click);
            return b;
        }

        // ---- fotos: retrato 3D (LevelRenderer.BuildPortraits) ou, sem modelo, o desenho provisório
        Texture TowerPhoto(int archetype)
        {
            Texture[] p = _game != null && _game.Renderer != null ? _game.Renderer.TowerPortraits : null;
            return p != null && archetype < p.Length && p[archetype] != null ? p[archetype] : _art.TowerIcons[archetype].texture;
        }

        Texture HeroPhoto()
        {
            Texture[] p = _game != null && _game.Renderer != null ? _game.Renderer.HeroPortraits : null;
            return p != null && p.Length > 0 && p[0] != null ? p[0] : _art.PortraitFor(_heroId).texture;
        }

        /// <summary>Foto quadrada com moldura escura; desenhos provisórios mantêm a proporção.</summary>
        RawImage Photo(RectTransform parent, Texture tex, Anchor a, Vector2 pos, float size)
        {
            var frame = NewRect("PhotoFrame", parent);
            frame.anchorMin = frame.anchorMax = AnchorPoint(a);
            bool midRow = a == Anchor.Left || a == Anchor.Center || a == Anchor.Right;
            frame.pivot = new Vector2(0f, midRow ? 0.5f : 1f);
            frame.anchoredPosition = pos;
            frame.sizeDelta = new Vector2(size, size);
            var bg = frame.gameObject.AddComponent<Image>();
            bg.sprite = _art.Rounded;
            bg.type = Image.Type.Sliced;
            bg.color = Ink;
            bg.raycastTarget = false;
            var r = NewRect("Photo", frame);
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
            r.pivot = new Vector2(0.5f, 0.5f);
            var raw = r.gameObject.AddComponent<RawImage>();
            raw.raycastTarget = false;
            SetPhoto(raw, tex, size);
            return raw;
        }

        static void SetPhoto(RawImage raw, Texture tex, float size)
        {
            raw.texture = tex;
            raw.enabled = tex != null;
            if (tex == null) return;
            float inner = size - 8f;
            float aspect = (float)tex.width / Mathf.Max(1, tex.height);
            raw.rectTransform.sizeDelta = aspect >= 1f ? new Vector2(inner, inner / aspect) : new Vector2(inner * aspect, inner);
        }

        TMP_Text ButtonText(Button b, string text, float size)
        {
            return AddText(Fill((RectTransform)b.transform), text, size, TextAlignmentOptions.Center, Color.white);
        }
    }

    /// <summary>Dispara uma ação ao pressionar (antes do clique).</summary>
    public sealed class PointerDownRelay : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerEnterHandler
    {
        public System.Action OnDown;
        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData) => OnDown?.Invoke();
        public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData) => OnDown?.Invoke();
    }
}

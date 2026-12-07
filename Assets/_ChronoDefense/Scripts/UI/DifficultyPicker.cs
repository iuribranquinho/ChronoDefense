// Tela de dificuldade e modo (estilo BTD6, replica/recon.md S04/S05): abre por cima do menu ao escolher uma fase.
// Cartões Fácil · Médio · Difícil · Impossível com vidas, preço e medalhas; embaixo, os modos da dificuldade escolhida
// (trancados até vencer o Padrão). JOGAR grava a escolha em GameSession e chama a ação de jogar do menu.
// Construída em código (uGUI + TMP), no mesmo estilo de madeira do menu. Só roda no menu: não é hot loop.
using System;
using System.Collections.Generic;
using ChronoDefense.Core;
using ChronoDefense.Data;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ChronoDefense.UI
{
    public sealed class DifficultyPicker : MonoBehaviour
    {
        // 01/12: cores do menu inicial (MenuHub) — azul-aço com borda dourada — no lugar da madeira
        static readonly Color Wood = new Color32(32, 52, 82, 245), WoodDark = new Color32(24, 38, 60, 255);
        static readonly Color Edge = new Color32(214, 170, 70, 255);
        static readonly Color Green = new Color32(76, 187, 23, 255), Red = new Color32(214, 64, 52, 255);
        static readonly Color Yellow = new Color32(255, 196, 30, 255), Ink = new Color32(18, 14, 10, 255);
        static readonly Color Locked = new Color32(58, 66, 80, 255), Gold = new Color32(255, 200, 40, 255);
        static readonly Color MedalOff = new Color32(28, 34, 46, 255);
        static readonly Color[] DifficultyColors =
        {
            new Color32(76, 187, 23, 255),   // Fácil
            new Color32(240, 160, 30, 255),  // Médio
            new Color32(214, 64, 52, 255),   // Difícil
            new Color32(110, 40, 140, 255),  // Impossível
        };

        static DifficultyPicker _open;

        LevelDataSO _level;
        string _levelId;
        Action _onPlay;
        Difficulty _difficulty;
        GameMode _mode;
        TMP_FontAsset _font;
        Sprite _rounded, _circle;
        readonly List<UnityEngine.Object> _owned = new List<UnityEngine.Object>();

        RectTransform _panel, _modeRow;
        readonly Image[] _diffBg = new Image[4];
        readonly Outline[] _diffRing = new Outline[4];
        TMP_Text _modeDesc;
        Button _play;
        Image _playBg;

        /// <summary>Abre a tela para a fase. <paramref name="onPlay"/> é chamado depois de gravar a escolha.</summary>
        public static void Show(LevelDataSO level, string title, Action onPlay)
        {
            if (level == null) return;
            if (_open != null) Destroy(_open.gameObject);
            var go = new GameObject("DifficultyPicker", typeof(RectTransform));
            _open = go.AddComponent<DifficultyPicker>();
            _open.Build(level, title, onPlay);
        }

        public static bool IsOpen => _open != null;

        void Build(LevelDataSO level, string title, Action onPlay)
        {
            _level = level;
            _levelId = level.name;
            _onPlay = onPlay;
            _font = TMP_Settings.defaultFontAsset;
            _rounded = MakeRounded();
            _circle = MakeCircle();

            // Última escolha, se ainda estiver aberta para esta fase
            _difficulty = GameSession.SelectedDifficulty;
            _mode = GameSession.SelectedMode;
            if (!PlayerProfile.IsModeUnlocked(_levelId, _difficulty, GameMode.Standard)) _difficulty = Difficulty.Medium;
            if (!MatchRules.IsModeOf(_difficulty, _mode) || !PlayerProfile.IsModeUnlocked(_levelId, _difficulty, _mode)) _mode = GameMode.Standard;

            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 1f;
            gameObject.AddComponent<GraphicRaycaster>();

            // Fundo escuro: tocar fora fecha
            var dim = New("Dim", transform);
            Stretch(dim);
            var dimImg = dim.gameObject.AddComponent<Image>();
            dimImg.color = new Color(0f, 0f, 0f, 0.65f);
            var dimBtn = dim.gameObject.AddComponent<Button>();
            dimBtn.transition = Selectable.Transition.None;
            dimBtn.onClick.AddListener(Close);

            _panel = New("Panel", transform);
            _panel.anchorMin = _panel.anchorMax = new Vector2(0.5f, 0.5f);
            _panel.sizeDelta = new Vector2(1560, 900);
            var bg = _panel.gameObject.AddComponent<Image>();
            bg.sprite = _rounded;
            bg.type = Image.Type.Sliced;
            bg.color = Wood;
            var ol = _panel.gameObject.AddComponent<Outline>();
            ol.effectColor = Edge;
            ol.effectDistance = new Vector2(6, -6);

            MakeText(_panel, title, 64, Yellow, new Vector2(0.5f, 1f), new Vector2(0, -24), new Vector2(1400, 80));
            MakeText(_panel, "Escolha a dificuldade", 34, Color.white, new Vector2(0.5f, 1f), new Vector2(0, -104), new Vector2(1400, 48));

            // Cartões das 4 dificuldades
            for (int i = 0; i < 4; i++) BuildDifficultyCard(i);

            MakeText(_panel, "Modo", 34, Color.white, new Vector2(0.5f, 1f), new Vector2(0, -476), new Vector2(1400, 48));
            _modeRow = New("Modes", _panel);
            _modeRow.anchorMin = _modeRow.anchorMax = new Vector2(0.5f, 1f);
            _modeRow.pivot = new Vector2(0.5f, 1f);
            _modeRow.sizeDelta = new Vector2(1440, 120);
            _modeRow.anchoredPosition = new Vector2(0, -530);
            _modeDesc = MakeText(_panel, "", 30, new Color(1f, 0.92f, 0.7f), new Vector2(0.5f, 1f), new Vector2(0, -664), new Vector2(1400, 46));

            MakeButton(_panel, "Voltar", new Vector2(0.5f, 0f), new Vector2(-560, 36), new Vector2(300, 110), Red, Close);
            _play = MakeButton(_panel, "JOGAR", new Vector2(0.5f, 0f), new Vector2(160, 36), new Vector2(420, 120), Green, PlayNow);
            _playBg = (Image)_play.targetGraphic;
            _play.GetComponentInChildren<TMP_Text>().fontSize = 60;

            // Partida salva desta fase (BTD6): continua no começo da onda em que parou
            if (MatchSave.TryLoadFor(level, out SavedMatch save))
            {
                var resume = MakeButton(_panel, "Continuar", new Vector2(0.5f, 0f), new Vector2(-236, 36), new Vector2(370, 120),
                                        new Color32(43, 108, 176, 255), () => Resume(save));
                TMP_Text label = resume.GetComponentInChildren<TMP_Text>();
                label.fontSize = 32;
                label.text = Loc.TrAll("Continuar salva\n" + save.Label + " · onda " + (save.Wave + 1));
                label.textWrappingMode = TextWrappingModes.Normal;
            }

            Refresh();
        }

        void BuildDifficultyCard(int i)
        {
            var d = (Difficulty)i;
            MatchRules r = MatchRules.For(d, GameMode.Standard);
            var card = New("Diff" + i, _panel);
            card.anchorMin = card.anchorMax = new Vector2(0.5f, 1f);
            card.pivot = new Vector2(0.5f, 1f);
            card.sizeDelta = new Vector2(340, 300);
            card.anchoredPosition = new Vector2((i - 1.5f) * 365f, -164);
            var img = card.gameObject.AddComponent<Image>();
            img.sprite = _rounded;
            img.type = Image.Type.Sliced;
            _diffBg[i] = img;
            _diffRing[i] = card.gameObject.AddComponent<Outline>();
            _diffRing[i].effectDistance = new Vector2(7, -7);
            var btn = card.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => SelectDifficulty(d));

            MakeText(card, MatchRules.Name(d), 50, Color.white, new Vector2(0.5f, 1f), new Vector2(0, -18), new Vector2(320, 64));
            string lives = r.OneLife ? "1 vida" : r.Lives(_level.Lives) + " vidas";
            int pct = Mathf.RoundToInt((r.CostFactor - 1f) * 100f);
            string price = pct == 0 ? "preço normal" : pct < 0 ? "preços " + pct + "%" : "preços +" + pct + "%";
            MakeText(card, lives, 30, Color.white, new Vector2(0.5f, 1f), new Vector2(0, -92), new Vector2(320, 40));
            MakeText(card, price, 28, Color.white, new Vector2(0.5f, 1f), new Vector2(0, -134), new Vector2(320, 40));
            MakeText(card, "Prêmio ×" + r.RewardFactor.ToString("0.0"), 28, Yellow, new Vector2(0.5f, 1f), new Vector2(0, -176), new Vector2(320, 40));

            // Medalhas desta dificuldade (uma bolinha por modo; dourada = vencida)
            GameMode[] modes = MatchRules.ModesFor(d);
            for (int k = 0; k < modes.Length; k++)
            {
                var m = New("Medal", card);
                m.anchorMin = m.anchorMax = new Vector2(0.5f, 0f);
                m.sizeDelta = new Vector2(40, 40);
                m.anchoredPosition = new Vector2((k - (modes.Length - 1) * 0.5f) * 50f, 44);
                var mi = m.gameObject.AddComponent<Image>();
                mi.sprite = _circle;
                mi.raycastTarget = false;
                bool has = PlayerProfile.HasMedal(_levelId, d, modes[k]);
                mi.color = has ? Gold : MedalOff;
                var mo = m.gameObject.AddComponent<Outline>();
                mo.effectColor = Ink;
                mo.effectDistance = new Vector2(2, -2);
            }

            if (!PlayerProfile.IsModeUnlocked(_levelId, d, GameMode.Standard))
                MakeText(card, "Vença o Difícil", 26, new Color(1f, 0.85f, 0.85f), new Vector2(0.5f, 0f), new Vector2(0, 74), new Vector2(320, 36), true);
        }

        void SelectDifficulty(Difficulty d)
        {
            if (!PlayerProfile.IsModeUnlocked(_levelId, d, GameMode.Standard)) return;
            if (_difficulty != d) _mode = GameMode.Standard;
            _difficulty = d;
            Refresh();
        }

        void SelectMode(GameMode m)
        {
            if (!PlayerProfile.IsModeUnlocked(_levelId, _difficulty, m)) return;
            _mode = m;
            Refresh();
        }

        void Refresh()
        {
            for (int i = 0; i < 4; i++)
            {
                bool open = PlayerProfile.IsModeUnlocked(_levelId, (Difficulty)i, GameMode.Standard);
                bool sel = (int)_difficulty == i;
                _diffBg[i].color = open ? DifficultyColors[i] : Locked;
                _diffRing[i].effectColor = sel ? Yellow : Ink;
                _diffRing[i].effectDistance = sel ? new Vector2(9, -9) : new Vector2(4, -4);
                _diffBg[i].rectTransform.localScale = sel ? new Vector3(1.05f, 1.05f, 1f) : Vector3.one;
            }

            for (int c = _modeRow.childCount - 1; c >= 0; c--) Destroy(_modeRow.GetChild(c).gameObject);
            GameMode[] modes = MatchRules.ModesFor(_difficulty);
            float w = 440f, gap = 30f, total = modes.Length * w + (modes.Length - 1) * gap;
            for (int k = 0; k < modes.Length; k++)
            {
                GameMode m = modes[k];
                bool open = PlayerProfile.IsModeUnlocked(_levelId, _difficulty, m);
                bool sel = m == _mode;
                var b = MakeButton(_modeRow, MatchRules.Name(m), new Vector2(0.5f, 1f),
                               new Vector2(-total * 0.5f + k * (w + gap), -110), new Vector2(w, 110),
                               open ? (sel ? Yellow : WoodDark) : Locked, () => SelectMode(m));
                TMP_Text label = b.GetComponentInChildren<TMP_Text>();
                label.fontSize = 36;
                if (sel) label.color = Ink;
                if (!open) label.text = Loc.Tr(MatchRules.Name(m)) + Loc.Tr("  (trancado)");
                if (PlayerProfile.HasMedal(_levelId, _difficulty, m))
                {
                    var medal = New("Medal", b.transform);
                    medal.anchorMin = medal.anchorMax = new Vector2(1f, 1f);
                    medal.sizeDelta = new Vector2(38, 38);
                    medal.anchoredPosition = new Vector2(-10, -10);
                    var mi = medal.gameObject.AddComponent<Image>();
                    mi.sprite = _circle;
                    mi.color = Gold;
                    mi.raycastTarget = false;
                }
            }

            bool modeOpen = PlayerProfile.IsModeUnlocked(_levelId, _difficulty, _mode);
            _modeDesc.text = Loc.Tr(modeOpen ? MatchRules.Description(_mode) : "Vença o Padrão desta dificuldade para abrir este modo.");
            _play.interactable = modeOpen;
            _playBg.color = modeOpen ? Green : Locked;
        }

        void PlayNow()
        {
            if (!PlayerProfile.IsModeUnlocked(_levelId, _difficulty, _mode)) return;
            GameSession.SelectedDifficulty = _difficulty;
            GameSession.SelectedMode = _mode;
            GameSession.ClearSpecialModes();   // partida normal (missões, desafio e odisseia saem pelo hub)
            Action play = _onPlay;
            Close();
            play?.Invoke();
        }

        void Resume(SavedMatch save)
        {
            GameSession.SelectedDifficulty = (Difficulty)save.Difficulty;
            GameSession.SelectedMode = (GameMode)save.Mode;
            GameSession.ResumeSave = save;
            GameSession.ClearSpecialModes();
            GameSession.QuestId = string.IsNullOrEmpty(save.QuestId) ? null : save.QuestId;
            GameSession.DailyKey = string.IsNullOrEmpty(save.DailyKey) ? null : save.DailyKey;   // QA 03/12
            Action play = _onPlay;
            Close();
            play?.Invoke();
        }

        void Close()
        {
            if (_open == this) _open = null;
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (_open == this) _open = null;
            foreach (var o in _owned) if (o != null) Destroy(o);
        }

        // ------------------------------------------------------------------ helpers (mesmo estilo do MainMenuController)
        static RectTransform New(string name, Transform parent)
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

        TMP_Text MakeText(RectTransform parent, string text, float size, Color color, Vector2 anchor, Vector2 pos, Vector2 box, bool pivotBottom = false)
        {
            var r = New("Text", parent);
            r.anchorMin = r.anchorMax = anchor;
            r.pivot = new Vector2(0.5f, pivotBottom ? 0f : 1f);
            r.sizeDelta = box;
            r.anchoredPosition = pos;
            return AddText(r, text, size, color);
        }

        TMP_Text AddText(RectTransform r, string text, float size, Color color)
        {
            var t = r.gameObject.AddComponent<TextMeshProUGUI>();
            if (_font != null) t.font = _font;
            t.text = Loc.TrAll(text);
            t.fontSize = size;
            t.fontStyle = FontStyles.Bold;
            t.color = color;
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.outlineWidth = 0.3f;
            t.outlineColor = Ink;
            t.raycastTarget = false;
            return t;
        }

        Button MakeButton(RectTransform parent, string label, Vector2 anchor, Vector2 pos, Vector2 size, Color color, UnityAction onClick)
        {
            var r = New(label, parent);
            r.anchorMin = r.anchorMax = anchor;
            r.pivot = Vector2.zero;
            r.sizeDelta = size;
            r.anchoredPosition = pos;
            var img = r.gameObject.AddComponent<Image>();
            img.sprite = _rounded;
            img.type = Image.Type.Sliced;
            img.color = color;
            var o = r.gameObject.AddComponent<Outline>();
            o.effectColor = Ink;
            o.effectDistance = new Vector2(4, -4);
            var b = r.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            b.onClick.AddListener(onClick);
            b.onClick.AddListener(GameAudio.Click);
            var t = AddText(New("Text", r), label, 40, Color.white);
            Stretch(t.rectTransform);
            return b;
        }

        T Own<T>(T o) where T : UnityEngine.Object { _owned.Add(o); return o; }

        Sprite MakeRounded()
        {
            const int size = 64;
            const float radius = 18f;
            var tex = Own(new Texture2D(size, size, TextureFormat.RGBA32, false));
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float qx = Mathf.Abs(x + 0.5f - size * 0.5f) - (size * 0.5f - radius);
                float qy = Mathf.Abs(y + 0.5f - size * 0.5f) - (size * 0.5f - radius);
                float d = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude - radius;
                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(0.5f - d)));
            }
            tex.Apply();
            var border = new Vector4(radius, radius, radius, radius);
            return Own(Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border));
        }

        Sprite MakeCircle()
        {
            const int size = 64;
            var tex = Own(new Texture2D(size, size, TextureFormat.RGBA32, false));
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = new Vector2(x + 0.5f - size * 0.5f, y + 0.5f - size * 0.5f).magnitude - (size * 0.5f - 1f);
                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(0.5f - d)));
            }
            tex.Apply();
            return Own(Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f));
        }
    }
}

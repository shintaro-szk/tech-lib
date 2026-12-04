using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace TechLib
{
    /// <summary>Small helpers for building uGUI + TextMeshPro interfaces from code.</summary>
    public static class UIKit
    {
        // Golden-library branding palette (see PixelArt for the full palette)
        public static readonly Color PanelColor = new Color(0.22f, 0.13f, 0.06f, 0.97f);
        public static readonly Color AccentColor = new Color(1f, 0.78f, 0.33f, 1f);     // gold
        public static readonly Color TextColor = new Color(0.96f, 0.87f, 0.66f, 1f);    // cream
        public static readonly Color MutedColor = new Color(0.8f, 0.66f, 0.46f, 1f);    // tan
        public static readonly Color InkColor = new Color(0.23f, 0.13f, 0.06f, 1f);     // text on parchment
        public static readonly Color ButtonColor = new Color(0.35f, 0.2f, 0.09f, 1f);
        public static readonly Color ButtonHover = new Color(0.48f, 0.29f, 0.13f, 1f);
        public static readonly Color DangerColor = new Color(0.62f, 0.18f, 0.12f, 1f);

        /// <summary>Screen units per sprite pixel for the pixel UI skin (bigger = chunkier frames).</summary>
        public const float PixelScale = 4f;

        static TMP_FontAsset font, fallback;

        /// <summary>Pixelify Sans (Resources/Fonts) with the system font as fallback for missing glyphs.</summary>
        public static TMP_FontAsset DefaultFont
        {
            get
            {
                if (font == null)
                {
#if !UNITY_WEBGL || UNITY_EDITOR
                    // A browser has no system fonts, so the web build skips this lookup.
                    foreach (var family in new[] { "Segoe UI", "Arial", "Verdana" })
                    {
                        fallback = TMP_FontAsset.CreateFontAsset(family, "Regular", 90);
                        if (fallback != null) break;
                    }
#endif
                    // A web browser gives no system fonts. Use the font that TextMesh Pro ships in the project.
                    if (fallback == null) fallback = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
                    var pixel = Resources.Load<Font>("Fonts/PixelifySans");
                    if (pixel != null) font = TMP_FontAsset.CreateFontAsset(pixel, 90, 9, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024);
                    if (font == null) font = fallback;
                    else if (fallback != null) font.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset> { fallback };
                    if (font != null)
                    {
                        font.name = "TechLib Pixel Font";
                        // Light lettering gets a thin dark outline, like the reference buttons. It is kept
                        // thin so the letter shapes stay open and crisp.
                        var m = font.material;
                        m.EnableKeyword("OUTLINE_ON");
                        m.SetFloat("_OutlineWidth", 0.12f);
                        m.SetColor("_OutlineColor", new Color(0.1f, 0.05f, 0.02f, 1f));
                        m.SetFloat("_FaceDilate", 0.05f);
                    }
                }
                return font;
            }
        }

        static Material clean;

        /// <summary>
        /// Font material without outline, for dark ink text (parchment, posters, signs): a dark halo around
        /// dark letters fills them in and makes them look blurry.
        /// </summary>
        public static Material CleanFontMaterial
        {
            get
            {
                if (clean == null && DefaultFont != null)
                {
                    clean = new Material(DefaultFont.material) { name = "TechLib Pixel Font Clean" };
                    clean.DisableKeyword("OUTLINE_ON");
                    clean.SetFloat("_OutlineWidth", 0f);
                    clean.SetFloat("_FaceDilate", 0.02f);
                }
                return clean;
            }
        }

        /// <summary>True for ink-like colours that should use the clean (outline-free) material.</summary>
        public static bool IsDark(Color c)
        {
            return 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b < 0.5f;
        }

        /// <summary>Picks the outlined or the clean material to match the text colour.</summary>
        public static void MatchMaterial(TMP_Text t)
        {
            if (IsDark(t.color) && CleanFontMaterial != null) t.fontSharedMaterial = CleanFontMaterial;
        }

        /// <summary>Applies a pixel 9-slice sprite to an image.</summary>
        public static Image Skin(Image img, Sprite sprite, float pixelScale = PixelScale)
        {
            img.sprite = sprite;
            img.type = Image.Type.Tiled;   // 9-slice borders with a tiled (not stretched) pixel center
            img.color = Color.white;
            img.pixelsPerUnitMultiplier = 1f / pixelScale;
            return img;
        }

        public static Image MakeParchment(Transform parent, string name)
        {
            var img = MakePanel(parent, name, Color.white);
            Skin(img, PixelArt.ParchmentFrame);
            img.type = Image.Type.Tiled;   // tile the paper texture instead of stretching it
            return img;
        }

        public static Image MakeWood(Transform parent, string name)
        {
            var img = MakePanel(parent, name, Color.white);
            return Skin(img, PixelArt.WoodFrame(0));
        }

        /// <summary>Small pixel icon (lantern, books, coin...) at an integer scale.</summary>
        public static Image MakeIcon(Transform parent, Sprite sprite, float pixelSize)
        {
            var rt = MakeRect(parent, sprite.name);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
            rt.sizeDelta = new Vector2(sprite.rect.width * pixelSize, sprite.rect.height * pixelSize);
            var le = rt.gameObject.AddComponent<LayoutElement>();
            le.ignoreLayout = true;
            return img;
        }

        /// <summary>A small wooden tab label sitting on the top edge of a panel (like "Dialogue" / "Hint").</summary>
        public static TextMeshProUGUI MakeTab(Transform panel, string label, float width = 220f)
        {
            var tab = MakeWood(panel, "Tab");
            Skin(tab, PixelArt.WoodFrame(1), 3f);
            tab.rectTransform.anchorMin = tab.rectTransform.anchorMax = new Vector2(0f, 1f);
            tab.rectTransform.pivot = new Vector2(0f, 0.5f);
            tab.rectTransform.anchoredPosition = new Vector2(40f, 0f);
            tab.rectTransform.sizeDelta = new Vector2(width, 46f);
            tab.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var t = MakeText(tab.transform, label, 24f, TextColor);
            Stretch(t.rectTransform, 4f);
            return t;
        }

        public static Canvas MakeCanvas(string name, int sortingOrder)
        {
            EnsureEventSystem();
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution();
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<UIScaleWatcher>();
            return canvas;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern float TechLib_CssShortSide();
#endif

        /// <summary>
        /// The short side of the visible game area in CSS pixels (about 1/96 inch each), so the result does not
        /// depend on the pixel density. On a phone in a browser with toolbars this is the real, smaller size.
        /// </summary>
        public static float LogicalShortSide()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            float css = TechLib_CssShortSide();
            if (css > 0f) return css;
#endif
            float px = Mathf.Min(Screen.width, Screen.height);
            float dpi = Screen.dpi;
            return dpi > 0f ? px * 96f / dpi : px;
        }

        /// <summary>
        /// The UI is designed for 1920 x 1080. On small screens (phones, small browser windows, a phone browser
        /// with its toolbars showing) the UI uses a smaller reference, so text and buttons stay large enough to read.
        /// ModalFit keeps pop-ups on the screen.
        /// </summary>
        public static Vector2 ReferenceResolution()
        {
            float shortSide = LogicalShortSide();
            if (shortSide < 300f) return new Vector2(1280, 720);    // phone with the browser bars showing
            if (shortSide < 560f) return new Vector2(1440, 810);    // phone in landscape
            if (shortSide < 800f && (TouchInput.Active || Application.isMobilePlatform)) return new Vector2(1600, 900);   // small tablet
            return new Vector2(1920, 1080);
        }

        static void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null) return;
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            es.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        public static RectTransform MakeRect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        public static void Stretch(RectTransform rt, float pad = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(pad, pad);
            rt.offsetMax = new Vector2(-pad, -pad);
        }

        public static Image MakePanel(Transform parent, string name, Color color)
        {
            var rt = MakeRect(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            return img;
        }

        public static TextMeshProUGUI MakeText(Transform parent, string text, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var rt = MakeRect(parent, "Text");
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = DefaultFont;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.raycastTarget = false;
            MatchMaterial(t);
            return t;
        }

        /// <summary>
        /// Wooden pixel button (normal / hover / pressed sprites like the reference sheet).
        /// Decorated buttons also get a book stack on the left, a lantern on the right and ivy on the corner.
        /// </summary>
        public static Button MakeButton(Transform parent, string label, Action onClick, float height = 64f, float fontSize = 30f, bool decorated = false)
        {
            var rt = MakeRect(parent, label + " Button");
            var img = rt.gameObject.AddComponent<Image>();
            Skin(img, PixelArt.WoodFrame(0), height >= 70f ? 4f : 3f);
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.SpriteSwap;
            btn.spriteState = new SpriteState
            {
                highlightedSprite = PixelArt.WoodFrame(1),
                selectedSprite = PixelArt.WoodFrame(0),
                pressedSprite = PixelArt.WoodFrame(2),
                disabledSprite = PixelArt.WoodFrame(3),
            };
            btn.onClick.AddListener(() =>
            {
                AudioManager.Play(Sfx.Click, 0.6f);
                if (onClick != null) onClick();
            });
            rt.gameObject.AddComponent<UIHover>();

            var le = rt.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;

            var text = MakeText(rt, label, fontSize, TextColor);
            Stretch(text.rectTransform, 8f);
            if (decorated)
            {
                float px = Mathf.Max(3f, Mathf.Floor(height / 16f));
                var books = MakeIcon(rt, PixelArt.Books, px);
                books.rectTransform.anchorMin = books.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                books.rectTransform.anchoredPosition = new Vector2(px * 9f, 0f);
                var lantern = MakeIcon(rt, PixelArt.Lantern, px);
                lantern.rectTransform.anchorMin = lantern.rectTransform.anchorMax = new Vector2(1f, 0.5f);
                lantern.rectTransform.anchoredPosition = new Vector2(-px * 8f, 0f);
                var ivy = MakeIcon(rt, PixelArt.Ivy, px * 0.9f);
                ivy.rectTransform.anchorMin = ivy.rectTransform.anchorMax = new Vector2(0f, 1f);
                ivy.rectTransform.anchoredPosition = new Vector2(px * 9f, -px * 1.5f);
                text.margin = new Vector4(px * 16f, 0f, px * 14f, 0f);
            }
            return btn;
        }

        public static void SetLabel(Button b, string label)
        {
            var t = b.GetComponentInChildren<TMP_Text>();
            if (t != null) t.text = label;
        }

        public static Slider MakeSlider(Transform parent, float min, float max, float value, Action<float> onChanged)
        {
            var root = MakeRect(parent, "Slider");
            var le = root.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 40f;
            le.minHeight = 40f;

            var bg = Skin(MakePanel(root, "Background", Color.white), PixelArt.Trough, 3f);
            bg.rectTransform.anchorMin = new Vector2(0f, 0.25f);
            bg.rectTransform.anchorMax = new Vector2(1f, 0.75f);
            bg.rectTransform.offsetMin = bg.rectTransform.offsetMax = Vector2.zero;

            var fillArea = MakeRect(root, "Fill Area");
            fillArea.anchorMin = new Vector2(0f, 0.25f);
            fillArea.anchorMax = new Vector2(1f, 0.75f);
            fillArea.offsetMin = fillArea.offsetMax = Vector2.zero;
            var fill = Skin(MakePanel(fillArea, "Fill", Color.white), PixelArt.GoldFill, 3f);
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;

            var handleArea = MakeRect(root, "Handle Slide Area");
            Stretch(handleArea);
            handleArea.offsetMin = new Vector2(14f, 0f);
            handleArea.offsetMax = new Vector2(-14f, 0f);
            var handle = Skin(MakePanel(handleArea, "Handle", Color.white), PixelArt.WoodFrame(1), 2f);
            handle.rectTransform.sizeDelta = new Vector2(28f, 8f);

            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = value;
            if (onChanged != null) slider.onValueChanged.AddListener(v => onChanged(v));
            return slider;
        }

        /// <summary>A horizontal bar showing progress from 0 to 1 (used by the journal, no scores).</summary>
        public static void MakeProgressBar(Transform parent, float fraction, Color color)
        {
            var root = MakeRect(parent, "Progress");
            var le = root.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 18f;
            le.minHeight = 18f;
            var bg = Skin(MakePanel(root, "Background", Color.white), PixelArt.Trough, 2f);
            Stretch(bg.rectTransform);
            var fill = Skin(MakePanel(root, "Fill", Color.white), PixelArt.GoldFill, 2f);
            fill.color = Color.Lerp(Color.white, color, 0.35f);
            fill.gameObject.SetActive(fraction > 0.001f);
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(fraction), 1f);
            fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
        }

        public static TMP_InputField MakeInputField(Transform parent, string placeholder, Action<string> onChanged, bool password = false)
        {
            var root = MakeRect(parent, "Input");
            var le = root.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 76f;
            le.minHeight = 76f;
            var bg = root.gameObject.AddComponent<Image>();
            Skin(bg, PixelArt.ParchmentFrame, 3f);

            var area = MakeRect(root, "Text Area");
            Stretch(area, 18f);
            area.gameObject.AddComponent<RectMask2D>();

            var ph = MakeText(area, placeholder, 30f, new Color(0.45f, 0.32f, 0.18f), TextAlignmentOptions.Left);
            ph.textWrappingMode = TextWrappingModes.NoWrap;
            Stretch(ph.rectTransform);
            var txt = MakeText(area, "", 30f, InkColor, TextAlignmentOptions.Left);
            txt.textWrappingMode = TextWrappingModes.NoWrap;
            Stretch(txt.rectTransform);

            var input = root.gameObject.AddComponent<TMP_InputField>();
            input.targetGraphic = bg;
            input.textViewport = area;
            input.textComponent = txt;
            input.placeholder = ph;
            input.fontAsset = DefaultFont;
            input.pointSize = 30f;
            if (password)
            {
                input.contentType = TMP_InputField.ContentType.Password;
                input.asteriskChar = '*';
            }
            if (onChanged != null) input.onValueChanged.AddListener(v => onChanged(v));
            return input;
        }

        public static RectTransform MakeRow(Transform parent, float height, float spacing = 20f)
        {
            var row = MakeRect(parent, "Row");
            var le = row.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            le.flexibleHeight = 0f;   // otherwise childForceExpand makes the row soak up spare space
            var h = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = spacing;
            h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = true;
            return row;
        }

        /// <summary>
        /// A vertical scroll list inside a pop-up board. Returns the content: add the list items to it.
        /// The board then keeps a height that fits the screen (see ModalFit) and the list scrolls
        /// (drag on a touch screen, mouse wheel or the scrollbar on a computer), so the text keeps its full size.
        /// Put the Close or Back buttons on the board, after the list, so they always show.
        /// </summary>
        public static RectTransform MakeScrollArea(RectTransform panel, float spacing = 10f)
        {
            var root = MakeRect(panel, "Scroll");
            var le = root.gameObject.AddComponent<LayoutElement>();
            le.flexibleHeight = 1f;
            le.minHeight = 140f;

            var viewport = MakeRect(root, "Viewport");
            Stretch(viewport);
            viewport.offsetMax = new Vector2(-30f, 0f);   // room for the scrollbar
            viewport.gameObject.AddComponent<RectMask2D>();
            var hit = viewport.gameObject.AddComponent<Image>();   // a drag in the gaps between items also scrolls
            hit.color = new Color(0f, 0f, 0f, 0f);

            var content = MakeRect(viewport, "Content");
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.offsetMin = content.offsetMax = Vector2.zero;
            var v = content.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.padding = new RectOffset(0, 0, 4, 8);
            v.childControlWidth = v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var bar = Skin(MakePanel(root, "Scrollbar", Color.white), PixelArt.Trough, 2f);
            bar.rectTransform.anchorMin = new Vector2(1f, 0f);
            bar.rectTransform.anchorMax = new Vector2(1f, 1f);
            bar.rectTransform.pivot = new Vector2(1f, 0.5f);
            bar.rectTransform.sizeDelta = new Vector2(18f, 0f);
            bar.rectTransform.anchoredPosition = Vector2.zero;
            var slide = MakeRect(bar.rectTransform, "Sliding Area");
            Stretch(slide, 2f);
            var handle = Skin(MakePanel(slide, "Handle", Color.white), PixelArt.WoodFrame(1), 2f);
            handle.rectTransform.offsetMin = handle.rectTransform.offsetMax = Vector2.zero;
            var scrollbar = bar.gameObject.AddComponent<Scrollbar>();
            scrollbar.handleRect = handle.rectTransform;
            scrollbar.targetGraphic = handle;
            scrollbar.direction = Scrollbar.Direction.BottomToTop;

            var sr = root.gameObject.AddComponent<ScrollRect>();
            sr.content = content;
            sr.viewport = viewport;
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Elastic;
            sr.elasticity = 0.08f;
            sr.inertia = true;
            sr.decelerationRate = 0.12f;
            sr.scrollSensitivity = ScrollWheelStep;
            sr.verticalScrollbar = scrollbar;
            sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;   // only when the list is longer than the board

            var fit = panel.GetComponentInParent<ModalFit>();
            if (fit != null) fit.scrolls = true;
            return content;
        }

        /// <summary>UI units that one mouse-wheel step scrolls a list.</summary>
        public const float ScrollWheelStep = 30f;

        public static void AddSpacer(Transform parent, float height)
        {
            var rt = MakeRect(parent, "Spacer");
            var le = rt.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
        }
    }

    /// <summary>Slight scale-up when the pointer hovers a button.</summary>
    public class UIHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        Vector3 target = Vector3.one;

        public void OnPointerEnter(PointerEventData e)
        {
            var sel = GetComponent<Selectable>();
            if (sel == null || sel.interactable) target = Vector3.one * 1.03f;
        }

        public void OnPointerExit(PointerEventData e) { target = Vector3.one; }

        void OnDisable() { transform.localScale = Vector3.one; target = Vector3.one; }

        void Update()
        {
            // at rest: do not touch the transform, so the canvas does not rebuild each frame
            Vector3 scale = transform.localScale;
            if ((scale - target).sqrMagnitude < 0.000001f)
            {
                if (scale != target) transform.localScale = target;
                return;
            }
            transform.localScale = Vector3.Lerp(scale, target, 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));
        }
    }

    /// <summary>Fade + scale-in for a panel. Uses unscaled time so it works while paused.</summary>
    public class UIAppear : MonoBehaviour
    {
        public float duration = 0.18f;
        public Transform scaleTarget;
        CanvasGroup group;
        float t;

        void Awake()
        {
            group = GetComponent<CanvasGroup>();
            if (group == null) group = gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
        }

        void Update()
        {
            if (t >= duration) return;
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            float e = 1f - (1f - k) * (1f - k);
            group.alpha = e;
            if (scaleTarget != null) scaleTarget.localScale = Vector3.one * Mathf.Lerp(0.94f, 1f, e);
        }
    }

    /// <summary>Reveals a TMP text character by character (unscaled time).</summary>
    public class Typewriter : MonoBehaviour
    {
        public float charsPerSecond = 60f;
        TMP_Text text;
        float shown;

        public static void Play(TMP_Text t, float cps = 60f)
        {
            var tw = t.GetComponent<Typewriter>();
            if (tw == null) tw = t.gameObject.AddComponent<Typewriter>();
            tw.text = t;
            tw.charsPerSecond = cps;
            tw.shown = 0f;
            t.maxVisibleCharacters = 0;
            tw.enabled = true;
        }

        void Update()
        {
            if (text == null) { enabled = false; return; }
            shown += charsPerSecond * Time.unscaledDeltaTime;
            text.maxVisibleCharacters = (int)shown;
            if (shown >= text.text.Length + 1) { text.maxVisibleCharacters = 99999; enabled = false; }
        }
    }

    /// <summary>Centered dark panel on top of a dimmed screen with a vertical layout.</summary>
    public class ModalHost
    {
        readonly Transform canvasRoot;
        GameObject current;

        public ModalHost(Canvas canvas) { canvasRoot = canvas.transform; }

        public bool IsOpen { get { return current != null; } }

        public RectTransform Open(string title, float width, float height, bool animate = true)
        {
            Close();
            var dim = UIKit.MakePanel(canvasRoot, "Modal", new Color(0.08f, 0.04f, 0.01f, 0.72f));
            UIKit.Stretch(dim.rectTransform);
            current = dim.gameObject;

            // the Fit holder shrinks the board uniformly when the screen is too small for it
            var holder = UIKit.MakeRect(dim.transform, "Fit");
            holder.anchorMin = holder.anchorMax = new Vector2(0.5f, 0.5f);
            holder.sizeDelta = Vector2.zero;

            // carved wood board with a title plaque, ivy and a lantern (after the reference UI sheet)
            var panel = UIKit.MakeWood(holder, "Panel");
            panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            panel.rectTransform.sizeDelta = new Vector2(width, height);
            var fit = holder.gameObject.AddComponent<ModalFit>();
            fit.panel = panel.rectTransform;
            fit.designHeight = height;

            var plaque = UIKit.MakeWood(panel.transform, "Title Plaque");
            UIKit.Skin(plaque, PixelArt.WoodFrame(1), 4f);
            plaque.rectTransform.anchorMin = plaque.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            plaque.rectTransform.sizeDelta = new Vector2(Mathf.Min(width - 160f, 120f + title.Length * 26f), 84f);
            plaque.rectTransform.anchoredPosition = new Vector2(0f, -6f);
            plaque.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var t = UIKit.MakeText(plaque.transform, title, 40f, UIKit.AccentColor);
            UIKit.Stretch(t.rectTransform, 10f);

            var ivy = UIKit.MakeIcon(panel.transform, PixelArt.Ivy, 6f);
            ivy.rectTransform.anchorMin = ivy.rectTransform.anchorMax = new Vector2(0f, 1f);
            ivy.rectTransform.anchoredPosition = new Vector2(34f, -18f);
            var ivy2 = UIKit.MakeIcon(panel.transform, PixelArt.Ivy, 5f);
            ivy2.rectTransform.anchorMin = ivy2.rectTransform.anchorMax = new Vector2(1f, 0f);
            ivy2.rectTransform.anchoredPosition = new Vector2(-30f, 16f);
            ivy2.rectTransform.localScale = new Vector3(-1f, -1f, 1f);
            var lantern = UIKit.MakeIcon(panel.transform, PixelArt.Lantern, 6f);
            lantern.rectTransform.anchorMin = lantern.rectTransform.anchorMax = new Vector2(1f, 1f);
            lantern.rectTransform.anchoredPosition = new Vector2(-46f, -16f);

            var vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(56, 56, 96, 40);
            vlg.spacing = 14f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            if (animate)
            {
                var appear = dim.gameObject.AddComponent<UIAppear>();
                appear.scaleTarget = panel.transform;
            }
            return panel.rectTransform;
        }

        public void Close()
        {
            if (current != null) UnityEngine.Object.Destroy(current);
            current = null;
        }

        /// <summary>Simple yes/no confirmation inside the same host.</summary>
        public void Confirm(string title, string message, string yes, Action onYes, Action onNo)
        {
            var p = Open(title, 760f, 420f);
            var body = UIKit.MakeText(p, message, 30f, UIKit.TextColor);
            body.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
            var row = UIKit.MakeRow(p, 70f);
            var y = UIKit.MakeButton(row, yes, onYes, 70f, 30f);
            y.GetComponentInChildren<TMP_Text>().color = new Color(1f, 0.55f, 0.45f);
            UIKit.MakeButton(row, "Cancel", onNo, 70f, 30f);
        }
    }

    /// <summary>
    /// Keeps a modal board fully on screen: the board grows to fit its content, then the holder is scaled
    /// down uniformly when the window is too small (never scaled up).
    /// </summary>
    /// <summary>
    /// Keeps a canvas's reference resolution right for the current screen size. On a phone the visible area
    /// changes when the browser toolbars show or hide, or when the page goes fullscreen.
    /// </summary>
    public class UIScaleWatcher : MonoBehaviour
    {
        CanvasScaler scaler;
        int lastW, lastH;
        float nextCheck;

        void Awake() { scaler = GetComponent<CanvasScaler>(); }

        void Update()
        {
            if (scaler == null || Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + 0.5f;
            if (Screen.width == lastW && Screen.height == lastH) return;
            lastW = Screen.width;
            lastH = Screen.height;
            var r = UIKit.ReferenceResolution();
            if (scaler.referenceResolution != r) scaler.referenceResolution = r;
        }
    }

    public class ModalFit : MonoBehaviour
    {
        const float MarginX = 80f;
        const float MarginY = 120f;
        const float PlaqueOverhang = 50f;

        const float MinScrollHeight = 520f;

        public RectTransform panel;
        public float designHeight;
        /// <summary>The board has a scroll list (UIKit.MakeScrollArea): it fits the screen and the list scrolls.</summary>
        public bool scrolls;
        RectTransform canvasRect;
        int frames;
        float nextMeasure;
        Vector2 lastScreen;

        void LateUpdate()
        {
            if (panel == null) return;
            if (canvasRect == null)
            {
                var c = GetComponentInParent<Canvas>();
                if (c == null) return;
                canvasRect = c.rootCanvas.GetComponent<RectTransform>();
            }

            Vector2 screen = canvasRect.rect.size;
            // measuring the board's content is a full layout pass: do it while the board settles (the first frames),
            // when the screen size changes, and 4 times a second for content that changes; not every frame
            bool measure = frames < 10 || screen != lastScreen || Time.unscaledTime >= nextMeasure;
            frames++;
            if (!measure) return;
            lastScreen = screen;
            nextMeasure = Time.unscaledTime + 0.25f;
            // short screens (a phone in landscape): a smaller margin, so the board can be taller and its text larger
            float marginY = screen.y < 800f ? 56f : MarginY;
            float freeY = screen.y - marginY - PlaqueOverhang;

            float needed;
            if (scrolls)
            {
                // a scroll board fits the screen (not smaller than MinScrollHeight); its list scrolls
                needed = Mathf.Max(MinScrollHeight, Mathf.Min(designHeight, freeY));
            }
            else
            {
                // content taller than the board? grow the board so nothing spills past its bottom edge
                needed = Mathf.Max(designHeight, LayoutUtility.GetPreferredHeight(panel));
            }
            if (Mathf.Abs(panel.sizeDelta.y - needed) > 0.5f)
                panel.sizeDelta = new Vector2(panel.sizeDelta.x, needed);

            float scale = Mathf.Min(1f,
                (screen.x - MarginX) / Mathf.Max(1f, panel.sizeDelta.x),
                freeY / Mathf.Max(1f, needed));
            scale = Mathf.Max(0.3f, scale);
            transform.localScale = new Vector3(scale, scale, 1f);
            // the plaque overhangs the top edge, so nudge the board down by half of it
            ((RectTransform)transform).anchoredPosition = new Vector2(0f, -PlaqueOverhang * 0.5f * scale);
        }
    }

    /// <summary>The pixel look. The number is the saved pixelSize: screen pixels per rendered pixel.</summary>
    public enum PixelStyle { Off = 1, Soft = 2, Retro = 3 }

    /// <summary>Settings controls shared by the main menu and the pause menu.</summary>
    public static class SettingsUI
    {
        static string PixelLabel(int size)
        {
            switch ((PixelStyle)size)
            {
                case PixelStyle.Retro: return "Pixel style: Retro";
                case PixelStyle.Off: return "Pixel style: Off";
                default: return "Pixel style: Soft";
            }
        }

        /// <summary>Off, then Soft, then Retro, then Off again.</summary>
        static int NextPixelSize(int size)
        {
            switch ((PixelStyle)size)
            {
                case PixelStyle.Off: return (int)PixelStyle.Soft;
                case PixelStyle.Soft: return (int)PixelStyle.Retro;
                default: return (int)PixelStyle.Off;
            }
        }

        static string SensitivityLabel(float value)
        {
            float t = Mathf.InverseLerp(SaveSystem.MinSensitivity, SaveSystem.MaxSensitivity, value);
            return "Look sensitivity: " + Mathf.RoundToInt(t * 100f) + "%";
        }

        /// <param name="onReset">Called after the player confirms resetting progress.</param>
        public static void Open(ModalHost host, Action onBack, Action onReset)
        {
            var panel = host.Open("Settings", 780f, 900f);
            var data = SaveSystem.Data;
            // the controls scroll on a short screen, so they keep their full size
            var list = UIKit.MakeScrollArea(panel, 8f);


            UIKit.MakeText(list, "Master volume", 30f, UIKit.TextColor, TextAlignmentOptions.Left);
            UIKit.MakeSlider(list, 0f, 1f, data.volume, v => { data.volume = v; SaveSystem.ApplySettings(); });
            UIKit.MakeText(list, "Music", 30f, UIKit.TextColor, TextAlignmentOptions.Left);
            UIKit.MakeSlider(list, 0f, 1f, data.musicVolume, v => { data.musicVolume = v; SaveSystem.ApplySettings(); });
            UIKit.MakeText(list, "Sound effects", 30f, UIKit.TextColor, TextAlignmentOptions.Left);
            UIKit.MakeSlider(list, 0f, 1f, data.sfxVolume, v => { data.sfxVolume = v; SaveSystem.ApplySettings(); });
            var sensLabel = UIKit.MakeText(list, SensitivityLabel(data.sensitivity), 30f, UIKit.TextColor, TextAlignmentOptions.Left);
            UIKit.MakeSlider(list, SaveSystem.MinSensitivity, SaveSystem.MaxSensitivity, data.sensitivity, v =>
            {
                data.sensitivity = v;
                sensLabel.text = SensitivityLabel(v);
            });

            UIKit.AddSpacer(list, 4f);
            Button fs = null;
            // Windows: the window mode. Web: the whole page goes fullscreen (or back) at once after this click.
            fs = UIKit.MakeButton(list, "Fullscreen: " + (data.fullscreen ? "On" : "Off"), () =>
            {
                data.fullscreen = !data.fullscreen;
                SaveSystem.ApplySettings();
                UIKit.SetLabel(fs, "Fullscreen: " + (data.fullscreen ? "On" : "Off"));
            }, 64f, 30f);

            Button px = null;
            px = UIKit.MakeButton(list, PixelLabel(data.pixelSize), () =>
            {
                data.pixelSize = NextPixelSize(data.pixelSize);
                UIKit.SetLabel(px, PixelLabel(data.pixelSize));
                SaveSystem.Save();
            }, 64f, 30f);

            // the Admin Demo has no Reset progress (it saves nothing, and the real save must stay as it is)
            if (SaveSystem.IsDemo)
            {
                UIKit.MakeText(list, "Admin Demo: settings work, but nothing is saved.", 26f, UIKit.MutedColor);
            }
            else
            {
                UIKit.MakeButton(list, "Reset progress", () =>
                {
                    SaveSystem.Save();
                    host.Confirm("Reset progress?",
                        "This clears your topics, journal and tutorial so you start from the first patron. Settings are kept.",
                        "Reset",
                        () => { SaveSystem.ResetProgress(); if (onReset != null) onReset(); },
                        () => Open(host, onBack, onReset));
                }, 64f, 30f);
            }

            UIKit.AddSpacer(panel, 2f);
            UIKit.MakeButton(panel, "Back", () => { SaveSystem.Save(); if (onBack != null) onBack(); }, 64f, 30f);
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TechLib
{
    /// <summary>All on-screen UI of the Library scene: HUD plus modal panels.</summary>
    public partial class LibraryUI : MonoBehaviour
    {
        Canvas hud;
        Canvas overlay;
        public ModalHost Modal { get; private set; }

        GameObject requestPanel, tutorialPanel;
        TextMeshProUGUI requestWho, requestText, promptText, holdingText, toastText, tutorialText;
        GameObject toastPanel;
        Image crosshair;
        Coroutine toastRoutine;
        TextMeshProUGUI helpLine;
        GameObject pauseButton;
        bool touchLayout;
        const float ScorePanelWidth = 360f;   // BuildScoreHud
        const int MinQueryLength = 2;         // the catalog searches from two letters
        const int MaxCatalogResults = 7;      // the catalog shows at most this many books

        TextMeshProUGUI tutorialHeader;
        GameObject tutorialTab;
        Action tutorialSkip;
        bool tutorialCollapsed, tutorialOn;
        // button labels with the keyboard keys (the mouse is locked while walking, see LibraryGame.Update)
        TextMeshProUGUI hideLabel, skipLabel, tabLabel, pauseLabel;
        const string HideKeys = "Hide  <size=75%>[1]</size>", SkipKeys = "Skip tutorial  <size=75%>[2]</size>";
        const string TabKeys = "TUTORIAL  <size=75%>show [1]</size>", PauseKeys = "PAUSE  <size=70%>Esc / P</size>";

        /// <summary>True while the tutorial runs (its card or the collapsed tab shows).</summary>
        public bool TutorialVisible { get { return tutorialOn; } }

        /// <summary>Key 1: hides the tutorial card, or opens it again.</summary>
        public void ToggleTutorialCollapsed()
        {
            if (tutorialOn) SetTutorialCollapsed(!tutorialCollapsed);
        }

        /// <summary>Key 2: the same as the "Skip tutorial" button.</summary>
        public void SkipTutorial()
        {
            if (tutorialOn && tutorialSkip != null) tutorialSkip();
        }

        /// <summary>The keyboard-and-mouse PAUSE button shows only while the player walks, and not in touch mode.</summary>
        public void SetPauseButtonVisible(bool playing)
        {
            bool show = playing && !touchLayout;
            if (pauseButton.activeSelf != show) pauseButton.SetActive(show);
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        // Assets/_TechLib/Plugins/WebGL/TechLibBrowser.jslib
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void TechLib_InitFreeClicks();
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern int TechLib_TakeFreeClick();
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern float TechLib_FreeClickX();
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern float TechLib_FreeClickY();

        void Start() { TechLib_InitFreeClicks(); }
#endif

        /// <summary>
        /// A click on the screen while the pointer is free (not locked to the game), in screen pixels.
        /// During play the game asks for a mouse lock. Then the UI reads every click at the screen centre,
        /// and a browser does not report where its free pointer clicks, so the PAUSE button tests clicks itself.
        /// </summary>
        static bool TakeFreeClick(out Vector2 position)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            position = Vector2.zero;
            if (TechLib_TakeFreeClick() == 0) return false;
            position = new Vector2(TechLib_FreeClickX() * Screen.width, (1f - TechLib_FreeClickY()) * Screen.height);
            return true;
#else
            position = Vector2.zero;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame || Cursor.lockState == CursorLockMode.Locked) return false;
            position = mouse.position.ReadValue();
            return true;
#endif
        }

        void Update()
        {
            Vector2 click;
            if (!TakeFreeClick(out click)) return;
            if (pauseButton == null || !pauseButton.activeInHierarchy) return;
            if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)pauseButton.transform, click, null))
                TouchInput.Press(TouchAction.Pause);
        }

        /// <summary>On-screen controls for touch screens.</summary>
        public TouchControls Touch { get; private set; }

        public bool ModalOpen { get { return Modal != null && Modal.IsOpen; } }

        public void Build()
        {
            hud = UIKit.MakeCanvas("HUD", 0);
            hud.transform.SetParent(transform, false);
            overlay = UIKit.MakeCanvas("Overlay", 20);
            overlay.transform.SetParent(transform, false);
            Modal = new ModalHost(overlay);

            // pixel crosshair (a small gold diamond)
            crosshair = UIKit.MakePanel(hud.transform, "Crosshair", new Color(1f, 0.9f, 0.6f, 0.8f));
            crosshair.rectTransform.anchorMin = crosshair.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            crosshair.rectTransform.sizeDelta = new Vector2(8f, 8f);
            crosshair.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);

            // Request panel (top): parchment "Dialogue" box like the reference UI sheet
            // stretched from the left edge to just before the score panel (top right), so the two never overlap
            var rp = UIKit.MakeParchment(hud.transform, "Request");
            rp.rectTransform.anchorMin = new Vector2(0f, 1f);
            rp.rectTransform.anchorMax = new Vector2(1f, 1f);
            rp.rectTransform.pivot = new Vector2(0.5f, 1f);
            rp.rectTransform.offsetMin = new Vector2(24f, -220f);
            rp.rectTransform.offsetMax = new Vector2(-(ScorePanelWidth + 48f), -40f);
            var vlg = rp.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(44, 90, 34, 22);
            vlg.spacing = 4f;
            vlg.childControlWidth = vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            FitHeightToText(rp, 180f);
            requestWho = UIKit.MakeTab(rp.transform, "Dialogue", 420f);
            requestText = UIKit.MakeText(rp.transform, "", 31f, UIKit.InkColor, TextAlignmentOptions.Left);
            var rl = UIKit.MakeIcon(rp.transform, PixelArt.Lantern, 5f);
            rl.rectTransform.anchorMin = rl.rectTransform.anchorMax = new Vector2(1f, 1f);
            rl.rectTransform.anchoredPosition = new Vector2(-46f, -10f);
            var ri = UIKit.MakeIcon(rp.transform, PixelArt.Ivy, 5f);
            ri.rectTransform.anchorMin = ri.rectTransform.anchorMax = new Vector2(0f, 1f);
            ri.rectTransform.anchoredPosition = new Vector2(10f, -6f);
            requestPanel = rp.gameObject;
            requestPanel.SetActive(false);

            // Tutorial card (left, under the request): parchment box with the current step, Hide and Skip
            var tp = UIKit.MakeParchment(hud.transform, "Tutorial");
            tp.rectTransform.anchorMin = tp.rectTransform.anchorMax = new Vector2(0f, 1f);
            tp.rectTransform.pivot = new Vector2(0f, 1f);
            tp.rectTransform.anchoredPosition = new Vector2(24f, -250f);
            tp.rectTransform.sizeDelta = new Vector2(520f, 200f);
            var tlg = tp.gameObject.AddComponent<VerticalLayoutGroup>();
            tlg.padding = new RectOffset(30, 30, 40, 20);
            tlg.spacing = 8f;
            tlg.childControlWidth = tlg.childControlHeight = true;
            tlg.childForceExpandWidth = true;
            tlg.childForceExpandHeight = false;
            FitHeightToText(tp, 120f);
            tutorialHeader = UIKit.MakeTab(tp.transform, "Tutorial", 330f);
            tutorialText = UIKit.MakeText(tp.transform, "", 26f, UIKit.InkColor, TextAlignmentOptions.TopLeft);
            var row = UIKit.MakeRect(tp.transform, "Buttons");
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 50f;
            var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = 12f;
            hl.childControlWidth = hl.childControlHeight = true;
            hl.childForceExpandWidth = true;
            hideLabel = UIKit.MakeButton(row, HideKeys, () => SetTutorialCollapsed(true), 50f, 24f).GetComponentInChildren<TextMeshProUGUI>();
            skipLabel = UIKit.MakeButton(row, SkipKeys, SkipTutorial, 50f, 24f).GetComponentInChildren<TextMeshProUGUI>();
            tutorialPanel = tp.gameObject;
            tutorialPanel.SetActive(false);

            // collapsed tutorial: a small tab that opens the card again
            var tab = UIKit.MakeButton(hud.transform, TabKeys, () => SetTutorialCollapsed(false), 56f, 24f);
            tabLabel = tab.GetComponentInChildren<TextMeshProUGUI>();
            var tabRt = (RectTransform)tab.transform;
            tabRt.anchorMin = tabRt.anchorMax = new Vector2(0f, 1f);
            tabRt.pivot = new Vector2(0f, 1f);
            tabRt.anchoredPosition = new Vector2(24f, -250f);
            tabRt.sizeDelta = new Vector2(300f, 56f);
            tutorialTab = tab.gameObject;
            tutorialTab.SetActive(false);

            promptText = UIKit.MakeText(hud.transform, "", 32f, UIKit.TextColor);
            promptText.rectTransform.anchorMin = new Vector2(0.2f, 0.36f);
            promptText.rectTransform.anchorMax = new Vector2(0.8f, 0.46f);
            promptText.rectTransform.offsetMin = promptText.rectTransform.offsetMax = Vector2.zero;

            holdingText = UIKit.MakeText(hud.transform, "", 28f, UIKit.AccentColor, TextAlignmentOptions.Left);
            holdingText.rectTransform.anchorMin = new Vector2(0f, 0f);
            holdingText.rectTransform.anchorMax = new Vector2(0.55f, 0f);
            holdingText.rectTransform.pivot = new Vector2(0f, 0f);
            holdingText.rectTransform.anchoredPosition = new Vector2(30f, 20f);
            holdingText.rectTransform.sizeDelta = new Vector2(0f, 80f);

            var help = helpLine = UIKit.MakeText(hud.transform, "WASD move | Space jump | E interact | R read | Q put back | J journal | 1 tutorial | Esc or P pause", 24f, UIKit.MutedColor, TextAlignmentOptions.Right);
            help.rectTransform.anchorMin = new Vector2(0.45f, 0f);
            help.rectTransform.anchorMax = new Vector2(1f, 0f);
            help.rectTransform.pivot = new Vector2(1f, 0f);
            help.rectTransform.anchoredPosition = new Vector2(-30f, 20f);
            help.rectTransform.sizeDelta = new Vector2(0f, 40f);
            // one line on every screen width: the text gets smaller instead of wrapping off the screen
            help.textWrappingMode = TextWrappingModes.NoWrap;
            help.enableAutoSizing = true;
            help.fontSizeMin = 14f;
            help.fontSizeMax = 24f;

            // Notification bar (wood, with an open-book icon) for toasts
            var tb = UIKit.MakeWood(hud.transform, "Notification");
            tb.rectTransform.anchorMin = tb.rectTransform.anchorMax = new Vector2(0.5f, 0.2f);
            tb.rectTransform.sizeDelta = new Vector2(1300f, 110f);
            var bookIcon = UIKit.MakeIcon(tb.transform, PixelArt.OpenBook, 5f);
            bookIcon.rectTransform.anchorMin = bookIcon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            bookIcon.rectTransform.anchoredPosition = new Vector2(78f, 0f);
            toastText = UIKit.MakeText(tb.transform, "", 30f, UIKit.TextColor);
            UIKit.Stretch(toastText.rectTransform, 18f);
            toastText.margin = new Vector4(130f, 0f, 30f, 0f);
            toastPanel = tb.gameObject;
            toastPanel.SetActive(false);

            BuildScoreHud();

            // Admin Demo: a small, quiet tag under the score panel
            if (SaveSystem.IsDemo)
            {
                // a dark plate behind it, so it stays readable over bright shelf signs
                var plate = UIKit.MakePanel(hud.transform, "Demo Tag", new Color(0.12f, 0.07f, 0.03f, 0.82f));
                plate.raycastTarget = false;
                plate.rectTransform.anchorMin = plate.rectTransform.anchorMax = new Vector2(1f, 1f);
                plate.rectTransform.pivot = new Vector2(1f, 1f);
                plate.rectTransform.anchoredPosition = new Vector2(-24f, -340f);
                plate.rectTransform.sizeDelta = new Vector2(360f, 40f);
                var demo = UIKit.MakeText(plate.transform, "ADMIN DEMO  <size=80%><color=#c9a66a>nothing is saved</color></size>", 22f, UIKit.AccentColor);
                UIKit.Stretch(demo.rectTransform, 4f);
            }

            // PAUSE button for keyboard and mouse: same place as the touch PAUSE button (top right, under the score panel).
            // It sends the same action as the touch button, so LibraryGame handles it like Esc.
            var pause = UIKit.MakeButton(hud.transform, PauseKeys, () => TouchInput.Press(TouchAction.Pause), 64f, 26f);
            pauseLabel = pause.GetComponentInChildren<TextMeshProUGUI>();
            var prt = (RectTransform)pause.transform;
            prt.anchorMin = prt.anchorMax = new Vector2(1f, 1f);
            prt.anchoredPosition = new Vector2(-134f, -292f);
            prt.sizeDelta = new Vector2(220f, 64f);
            pauseButton = pause.gameObject;

            Touch = gameObject.AddComponent<TouchControls>();
            Touch.Build();
        }

        /// <summary>
        /// Touch layout: hides the keyboard help line and moves the Hint panel to the top left,
        /// away from the joystick area.
        /// </summary>
        public void SetTouchLayout(bool touch)
        {
            if (touch == touchLayout) return;
            touchLayout = touch;
            helpLine.gameObject.SetActive(!touch);
            // key hints only for keyboard play
            hideLabel.text = touch ? "Hide" : HideKeys;
            skipLabel.text = touch ? "Skip tutorial" : SkipKeys;
            tabLabel.text = touch ? "TUTORIAL  <size=75%>show</size>" : TabKeys;
            pauseLabel.text = touch ? "PAUSE" : PauseKeys;
            // the notice bar moves up, above the JUMP and USE buttons
            var toast = (RectTransform)toastPanel.transform;
            toast.anchorMin = toast.anchorMax = new Vector2(0.5f, touch ? 0.36f : 0.2f);
            // touch: a smaller tutorial card, so it stays above the joystick area (the bottom 40 % of the left side)
            ((RectTransform)tutorialPanel.transform).localScale = touch ? new Vector3(0.82f, 0.82f, 1f) : Vector3.one;
        }

        void LateUpdate()
        {
            // the tutorial card (or its tab) sits just under the request panel, whatever height the request has
            if (!tutorialOn) return;
            float top = 40f;
            if (requestPanel.activeSelf) top += ((RectTransform)requestPanel.transform).rect.height + 12f;
            var card = (RectTransform)tutorialPanel.transform;
            if (Mathf.Abs(card.anchoredPosition.y + top) > 0.5f) card.anchoredPosition = new Vector2(24f, -top);
            var tab = (RectTransform)tutorialTab.transform;
            if (Mathf.Abs(tab.anchoredPosition.y + top) > 0.5f) tab.anchoredPosition = new Vector2(24f, -top);
        }

        /// <summary>Shows the tutorial card with the current step, or hides it (header null).</summary>
        public void SetTutorialCard(string header, string body, Action onSkip)
        {
            tutorialOn = header != null;
            tutorialSkip = onSkip;
            if (!tutorialOn)
            {
                tutorialPanel.SetActive(false);
                tutorialTab.SetActive(false);
                tutorialCollapsed = false;
                return;
            }
            tutorialHeader.text = header;
            if (tutorialText.text != body) { tutorialText.text = body; Typewriter.Play(tutorialText, 90f); }
            if (tutorialCollapsed) tutorialCollapsed = false;   // a new step opens the card again
            tutorialPanel.SetActive(true);
            tutorialTab.SetActive(false);
        }

        void SetTutorialCollapsed(bool collapsed)
        {
            tutorialCollapsed = collapsed;
            if (!tutorialOn) return;
            tutorialPanel.SetActive(!collapsed);
            tutorialTab.SetActive(collapsed);
        }

        /// <summary>One page of the welcome pages before the tutorial.</summary>
        public void ShowWelcomePage(string title, string body, string pageLabel, string primaryLabel, Action onPrimary, string secondaryLabel, Action onSecondary)
        {
            var p = Modal.Open(title, 1100f, 640f);
            var t = UIKit.MakeText(p, body, 30f, UIKit.TextColor, TextAlignmentOptions.TopLeft);
            t.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
            UIKit.MakeText(p, pageLabel, 24f, UIKit.MutedColor);
            UIKit.MakeButton(p, primaryLabel, onPrimary, 72f, 32f);
            UIKit.MakeButton(p, secondaryLabel, onSecondary, 56f, 26f);
        }

        /// <summary>The parchment grows (or shrinks, down to minHeight) to fit its text, so text never spills out.</summary>
        static void FitHeightToText(Image panel, float minHeight)
        {
            panel.gameObject.AddComponent<LayoutElement>().minHeight = minHeight;
            var fitter = panel.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        // ---------- HUD ----------

        public void ShowRequest(string who, string text)
        {
            requestWho.text = who;
            requestText.text = "\"" + text + "\"";
            requestPanel.SetActive(true);
            if (requestPanel.GetComponent<UIAppear>() == null) requestPanel.AddComponent<UIAppear>();
            Typewriter.Play(requestText, 70f);
        }

        public void HideRequest() { requestPanel.SetActive(false); }

        string lastPrompt;

        /// <summary>Called every frame: it changes the HUD only when the prompt really changes (no canvas rebuild each frame).</summary>
        public void SetPrompt(string text)
        {
            text = text ?? "";
            if (text == lastPrompt) return;
            bool hadText = !string.IsNullOrEmpty(lastPrompt);
            lastPrompt = text;
            promptText.text = text;
            bool hasText = text.Length > 0;
            if (hasText == hadText && crosshair.rectTransform.sizeDelta.x > 0f) return;
            crosshair.color = hasText ? UIKit.AccentColor : new Color(1f, 0.9f, 0.6f, 0.7f);
            crosshair.rectTransform.sizeDelta = hasText ? new Vector2(12f, 12f) : new Vector2(8f, 8f);
        }

        public void SetHolding(TopicData topic)
        {
            string keys = TouchInput.Active ? "Tap READ or PUT BACK" : "R read  |  Q put back";
            holdingText.text = topic == null ? "" : "Holding: " + topic.Title + "\n<size=75%><color=#c9a66a>" + keys + "</color></size>";
        }

        public void SetHudVisible(bool visible)
        {
            hud.enabled = visible;
        }

        public void Toast(string message, float seconds = 3f)
        {
            if (toastRoutine != null) StopCoroutine(toastRoutine);
            toastRoutine = StartCoroutine(ToastRoutine(message, seconds));
        }

        IEnumerator ToastRoutine(string message, float seconds)
        {
            toastText.text = message;
            toastPanel.SetActive(true);
            var appear = toastPanel.GetComponent<UIAppear>();
            if (appear != null) Destroy(appear);
            toastPanel.AddComponent<UIAppear>();
            Typewriter.Play(toastText, 90f);
            yield return new WaitForSecondsRealtime(seconds);
            toastText.text = "";
            toastPanel.SetActive(false);
        }

        public void CloseModal() { Modal.Close(); }

        // ---------- Modals ----------

        public void ShowReader(TopicData topic, string primaryLabel, Action onPrimary, string secondaryLabel, Action onSecondary)
        {
            AudioManager.Play(Sfx.PageTurn);
            var p = Modal.Open(topic.Title, 1100f, 740f);
            UIKit.MakeText(p, topic.Category.Label() + "  |  Level " + topic.Level, 26f, UIKit.MutedColor);
            var page = UIKit.MakeParchment(p, "Page");
            var pageLe = page.gameObject.AddComponent<LayoutElement>();
            pageLe.flexibleHeight = 1f;
            pageLe.minHeight = 200f;
            // a long book scrolls inside the page, so the text keeps its full size on a short screen
            var pageText = UIKit.MakeScrollArea(page.rectTransform, 0f);
            UIKit.Stretch((RectTransform)pageText.parent.parent, 30f);
            var body = UIKit.MakeText(pageText, topic.BookText, 32f, UIKit.InkColor, TextAlignmentOptions.TopLeft);

            var row = UIKit.MakeRow(p, 70f);
            if (onPrimary != null) UIKit.MakeButton(row, primaryLabel, onPrimary, 70f, 30f);
            UIKit.MakeButton(row, secondaryLabel, onSecondary, 70f, 30f);
        }

        public void ShowFollowUp(string patronName, FollowUp q, Action onCorrect, Action onWrong)
        {
            var p = Modal.Open(patronName + " has a question", 1100f, 720f);
            var question = UIKit.MakeText(p, "Thanks for the book! I skimmed it already. " + q.Question, 34f, UIKit.TextColor, TextAlignmentOptions.TopLeft);
            Typewriter.Play(question, 80f);
            var feedback = UIKit.MakeText(p, "", 28f, UIKit.MutedColor);
            feedback.gameObject.AddComponent<LayoutElement>().preferredHeight = 50f;

            for (int i = 0; i < q.Choices.Length; i++)
            {
                int index = i;
                Button btn = null;
                btn = UIKit.MakeButton(p, q.Choices[i], () =>
                {
                    if (index == q.CorrectIndex)
                    {
                        AudioManager.Play(Sfx.Correct);
                        onCorrect();
                    }
                    else
                    {
                        AudioManager.Play(Sfx.Wrong, 0.7f);
                        if (onWrong != null) onWrong();
                        btn.interactable = false;
                        feedback.text = "Not quite. Check what the book said and try again.";
                    }
                }, 70f, 30f);
            }
        }

        public void ShowExplanation(TopicData topic, Action onContinue)
        {
            var p = Modal.Open(topic.Title, 1100f, 720f);
            UIKit.MakeText(p, "Did you know?", 30f, UIKit.MutedColor);
            var bodyList = UIKit.MakeScrollArea(p, 0f);   // scrolls on a short screen, so the text keeps its full size
            var body = UIKit.MakeText(bodyList, topic.Explanation, 34f, UIKit.TextColor, TextAlignmentOptions.TopLeft);
            Typewriter.Play(body, 120f);
            UIKit.MakeText(p, "Added to your journal (J).", 24f, UIKit.AccentColor);
            UIKit.MakeButton(p, "Continue", onContinue, 70f, 32f);
        }

        public void ShowPause(Action onResume, Action onJournal, Action onShop, Action onSettings, Action onReturnToDesk, Action onHowToPlay, Action onLeave)
        {
            var p = Modal.Open("Paused", 640f, 750f);   // no empty space, so a phone shrinks it less
            UIKit.MakeButton(p, "Resume", onResume, 64f, 30f);
            UIKit.MakeButton(p, "Journal", onJournal, 64f, 30f);
            UIKit.MakeButton(p, "Library Shop", onShop, 64f, 30f);
            UIKit.MakeButton(p, "Settings", onSettings, 64f, 30f);
            UIKit.MakeButton(p, "How to Play", onHowToPlay, 64f, 30f);
            UIKit.MakeButton(p, "Return to Desk  <size=70%>(if you are stuck)</size>", onReturnToDesk, 64f, 30f);
            UIKit.MakeButton(p, "Leave Library", onLeave, 64f, 30f);
            // low-key link to the source code (opens a new tab, or the default browser in the Windows app)
            var link = UIKit.MakeText(p, "Source code: <u>github.com/shintaro-szk/tech-lib</u>", 20f, UIKit.MutedColor);
            link.raycastTarget = true;
            link.gameObject.AddComponent<LayoutElement>().preferredHeight = 34f;
            var lb = link.gameObject.AddComponent<Button>();
            lb.transition = Selectable.Transition.ColorTint;
            lb.targetGraphic = link;
            var colors = lb.colors;
            colors.highlightedColor = new Color(1.25f, 1.15f, 0.9f, 1f);
            lb.colors = colors;
            lb.onClick.AddListener(() =>
            {
                AudioManager.Play(Sfx.Click, 0.6f);
                Browser.OpenLink(Browser.RepoUrl);
            });
        }

        /// <summary>Catalog terminal: keyword search that answers with a shelf location.</summary>
        public void ShowCatalog(Func<string, List<TopicData>> search, Func<TopicData, string> location, Action onClose)
        {
            var p = Modal.Open("Library Catalog", 1100f, 820f);
            UIKit.MakeText(p, "Type a keyword (for example: memory, web, password, loop).", 28f, UIKit.MutedColor);
            // the results scroll on a short screen, so the text keeps its full size
            var results = UIKit.MakeScrollArea(p, 8f);
            var resultsBox = results.parent.parent;

            Action<string> refresh = query =>
            {
                for (int i = results.childCount - 1; i >= 0; i--) Destroy(results.GetChild(i).gameObject);
                if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < MinQueryLength)
                {
                    UIKit.MakeText(results, "Type at least two letters.", 28f, UIKit.MutedColor, TextAlignmentOptions.Left);
                    return;
                }
                var found = search(query);
                if (found.Count == 0)
                {
                    UIKit.MakeText(results, "No books found. Try a different word.", 28f, UIKit.MutedColor, TextAlignmentOptions.Left);
                    return;
                }
                for (int i = 0; i < found.Count && i < MaxCatalogResults; i++)
                {
                    UIKit.MakeText(results, "<b>" + found[i].Title + "</b>\n<size=80%><color=#f2b84b>" + location(found[i]) + "</color></size>", 30f, UIKit.TextColor, TextAlignmentOptions.Left);
                }
            };

            var input = UIKit.MakeInputField(p, "Search topics", v => refresh(v));
            input.transform.SetSiblingIndex(resultsBox.GetSiblingIndex());   // hint, [input], results
            refresh("");
            UIKit.MakeButton(p, "Close", onClose, 64f, 30f);
            input.ActivateInputField();
        }

        /// <summary>Journal: finished topics by category with completion bars. No scores.</summary>
        public void ShowJournal(Category? openCategory, Action<TopicData, Category> onRead, Action onClose)
        {
            var learned = SaveSystem.Data.learnedIds;
            if (openCategory == null)
            {
                var p = Modal.Open("Librarian's Journal", 1000f, 900f);
                UIKit.MakeText(p, learned.Count + " of " + TopicDatabase.All.Count + " topics learned", 30f, UIKit.MutedColor);
                // the categories scroll on a short screen, so the text keeps its full size
                var list = UIKit.MakeScrollArea(p, 8f);
                foreach (Category c in Enum.GetValues(typeof(Category)))
                {
                    var cat = c;
                    var topics = TopicDatabase.ByCategory(c);
                    int done = 0;
                    foreach (var t in topics) if (learned.Contains(t.Id)) done++;
                    UIKit.MakeButton(list, c.Label() + "   " + done + " / " + topics.Count, () => ShowJournal(cat, onRead, onClose), 66f, 32f);
                    UIKit.MakeProgressBar(list, topics.Count == 0 ? 0f : done / (float)topics.Count, c.ShelfColor());
                }
                var row = UIKit.MakeRow(p, 64f);
                UIKit.MakeButton(row, "Badges & Stats", () => ShowBadges(() => ShowJournal(null, onRead, onClose)), 64f, 30f);
                UIKit.MakeButton(row, "Close", onClose, 64f, 30f);
            }
            else
            {
                var c = openCategory.Value;
                var p = Modal.Open(c.Label(), 1000f, 900f);
                UIKit.MakeText(p, "Select a learned topic to read it again.", 30f, UIKit.MutedColor);
                // the topics scroll on a short screen, so the text keeps its full size
                var list = UIKit.MakeScrollArea(p, 8f);
                foreach (var t in TopicDatabase.ByCategory(c))
                {
                    var topic = t;
                    bool known = learned.Contains(t.Id);
                    var b = UIKit.MakeButton(list, known ? t.Title : "? ? ?   (not learned yet)", known ? (Action)(() => onRead(topic, c)) : null, 64f, 30f);
                    b.interactable = known;
                }
                UIKit.MakeButton(p, "Back", () => ShowJournal(null, onRead, onClose), 64f, 30f);
            }
        }
    }
}

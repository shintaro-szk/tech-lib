using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TechLib
{
    /// <summary>
    /// Boot screen: Start, Settings and About, branded with the golden pixel-art library
    /// (Resources/Art/LibraryHall as background, Resources/Art/LibraryArch as the loading screen).
    /// </summary>
    public class MainMenuBootstrap : MonoBehaviour
    {
        public const string LibrarySceneName = "Library";
        public const string MenuSceneName = "MainMenu";

        Canvas canvas;
        ModalHost modal;
        RectTransform backgroundArt;
        bool loading;

        void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
#if !UNITY_WEBGL || UNITY_EDITOR
            // the desktop app: one frame per screen refresh, so the graphics card does not run at 100 % all the time
            QualitySettings.vSyncCount = 1;
#endif
            SaveSystem.ApplySettings();
            var unused = AudioManager.Instance; // starts the music

            if (Camera.main == null)
            {
                var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                camGo.tag = "MainCamera";
                var cam = camGo.GetComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.12f, 0.07f, 0.03f);
                cam.allowMSAA = false;   // the menu draws only UI
            }

            canvas = UIKit.MakeCanvas("MenuCanvas", 0);
            modal = new ModalHost(canvas);
            BuildMain();
        }

        static Image FullScreenArt(Transform parent, string resource, Color fallback)
        {
            var holder = UIKit.MakeRect(parent, "Art Holder");
            UIKit.Stretch(holder);
            // own canvas: the slowly moving art then does not make the whole menu rebuild each frame
            holder.gameObject.AddComponent<Canvas>();
            holder.gameObject.AddComponent<RectMask2D>();
            var img = UIKit.MakePanel(holder, resource, fallback);
            var sprite = Resources.Load<Sprite>("Art/" + resource);
            if (sprite != null)
            {
                img.sprite = sprite;
                img.color = Color.white;
                var fit = img.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = sprite.rect.width / sprite.rect.height;
            }
            else UIKit.Stretch(img.rectTransform);
            img.raycastTarget = false;
            return img;
        }

        void BuildMain()
        {
            // reading-hall art, slowly panning (Ken Burns), with a warm vignette
            var art = FullScreenArt(canvas.transform, "LibraryHall", new Color(0.3f, 0.18f, 0.08f));
            backgroundArt = art.rectTransform;
            var shade = UIKit.MakePanel(canvas.transform, "Shade", new Color(0.12f, 0.06f, 0.02f, 0.35f));
            UIKit.Stretch(shade.rectTransform);
            shade.raycastTarget = false;
            var bottom = UIKit.MakePanel(canvas.transform, "Bottom Fade", new Color(0.1f, 0.05f, 0.02f, 0.6f));
            bottom.rectTransform.anchorMin = Vector2.zero;
            bottom.rectTransform.anchorMax = new Vector2(1f, 0.14f);
            bottom.rectTransform.offsetMin = bottom.rectTransform.offsetMax = Vector2.zero;

            // the title and the buttons scale down together on short screens (a phone with large UI text)
            var fit = UIKit.MakeRect(canvas.transform, "Menu Fit");
            fit.gameObject.AddComponent<MenuFit>();

            // carved wooden title sign with ivy and lanterns
            var sign = UIKit.MakeWood(fit, "Title Sign");
            UIKit.Skin(sign, PixelArt.WoodFrame(0), 6f);
            sign.rectTransform.anchorMin = sign.rectTransform.anchorMax = new Vector2(0.5f, 0.76f);
            sign.rectTransform.sizeDelta = new Vector2(1240f, 280f);
            var title = UIKit.MakeText(sign.transform, "TECH LIBRARY", 128f, UIKit.AccentColor);
            title.fontStyle = FontStyles.Bold;
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.enableAutoSizing = true;
            title.fontSizeMin = 40f;
            title.fontSizeMax = 128f;
            title.rectTransform.anchorMin = new Vector2(0f, 0f);
            title.rectTransform.anchorMax = new Vector2(1f, 1f);
            title.rectTransform.offsetMin = new Vector2(225f, 26f);   // clear of the book and lantern icons
            title.rectTransform.offsetMax = new Vector2(-225f, -26f);
            var books = UIKit.MakeIcon(sign.transform, PixelArt.Books, 10f);
            books.rectTransform.anchorMin = books.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            books.rectTransform.anchoredPosition = new Vector2(115f, 6f);
            var lantern = UIKit.MakeIcon(sign.transform, PixelArt.Lantern, 10f);
            lantern.rectTransform.anchorMin = lantern.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            lantern.rectTransform.anchoredPosition = new Vector2(-110f, 6f);
            var ivy = UIKit.MakeIcon(sign.transform, PixelArt.Ivy, 10f);
            ivy.rectTransform.anchorMin = ivy.rectTransform.anchorMax = new Vector2(0f, 1f);
            ivy.rectTransform.anchoredPosition = new Vector2(70f, -20f);
            var ivy2 = UIKit.MakeIcon(sign.transform, PixelArt.Ivy, 8f);
            ivy2.rectTransform.anchorMin = ivy2.rectTransform.anchorMax = new Vector2(1f, 0f);
            ivy2.rectTransform.anchoredPosition = new Vector2(-60f, 16f);
            ivy2.rectTransform.localScale = new Vector3(-1f, -1f, 1f);

            // buttons (decorated like the reference sheet: book stack, lantern, ivy)
            var col = UIKit.MakeRect(fit, "Buttons");
            col.anchorMin = col.anchorMax = new Vector2(0.5f, 0.355f);
            col.sizeDelta = new Vector2(600f, 340f);   // four 76 px buttons: fits between the title and the status line on a phone too
            var vlg = col.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childControlWidth = vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var d = SaveSystem.Data;
            UIKit.MakeButton(col, "START", OnStart, 76f, 38f, true);
            UIKit.MakeButton(col, "SETTINGS", OnSettings, 76f, 38f, true);
            UIKit.MakeButton(col, "ABOUT", OnAbout, 76f, 38f, true);
            UIKit.MakeButton(col, "LEAVE", OnLeave, 76f, 38f, true);

            string status = d.hasProgress
                ? Ranks.For(d.totalScore).Title + "   |   " + d.totalScore.ToString("N0") + " points   |   " + d.coins + " coins   |   Topics learned " + d.learnedIds.Count + " / " + TopicDatabase.All.Count + "   |   Start continues where you left off"
                : "A new librarian! Press Start to meet your first patron.";
            var info = UIKit.MakeText(canvas.transform, status, 26f, UIKit.TextColor);
            info.rectTransform.anchorMin = new Vector2(0f, 0.03f);
            info.rectTransform.anchorMax = new Vector2(1f, 0.1f);
            info.rectTransform.offsetMin = info.rectTransform.offsetMax = Vector2.zero;

            canvas.gameObject.AddComponent<UIAppear>().duration = 0.6f;
        }

        void Update()
        {
            if (backgroundArt == null) return;
            // slow drift + zoom on the background art
            float t = Time.unscaledTime;
            backgroundArt.localScale = Vector3.one * (1.08f + Mathf.Sin(t * 0.05f) * 0.03f);
            backgroundArt.anchoredPosition = new Vector2(Mathf.Sin(t * 0.04f) * 40f, Mathf.Cos(t * 0.03f) * 18f);
        }

        void OnStart()
        {
            if (loading) return;
            loading = true;
            SaveSystem.EnterFullscreenIfWanted();   // a browser allows fullscreen only from a click like this one
            // The loading screen runs on its own persistent object, then the Library resumes
            // exactly where the player left off.
            LoadingScreen.Show(LibrarySceneName);
        }

        void OnSettings()
        {
            SettingsUI.Open(modal, modal.Close, () =>
            {
                modal.Close();
                ShowToastPanel("Progress reset. Press Start to begin from the first patron.");
            });
        }

        void ShowToastPanel(string message)
        {
            var p = modal.Open("Done", 760f, 400f);
            var body = UIKit.MakeText(p, message, 30f, UIKit.TextColor);
            body.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
            UIKit.MakeButton(p, "OK", modal.Close);
        }

        void OnLeave()
        {
            SaveSystem.Save();
#if UNITY_EDITOR
            Debug.Log("TechLib: LEAVE closes the game in a build.");
#elif UNITY_WEBGL
            // a web page cannot close its own browser tab: leave fullscreen (only for now) and say so
            Browser.WantFullscreen(false, false);
            var p = modal.Open("Thanks for playing!", 760f, 400f);
            var body = UIKit.MakeText(p, "Your progress is saved. You can close this tab now.", 30f, UIKit.TextColor);
            body.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
            UIKit.MakeButton(p, "Back", () => { modal.Close(); SaveSystem.ApplySettings(); });
#else
            Application.Quit();
#endif
        }

        void OnAbout()
        {
            var p = modal.Open("About", 1080f, 860f);
            var page = UIKit.MakeParchment(p, "Page");
            page.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
            var body = UIKit.MakeText(page.transform,
                "<b>Tech Library</b> is a first-person educational simulation.\n\n" +
                "You are the librarian of an IT library. Patrons walk up to your desk and ask about an IT topic. " +
                "Browse the shelves, read the right book, hand it over, answer the patron's question and read the short explanation that follows.\n\n" +
                "Earn points and coins for every patron: bonuses for the right book and answer on the first try, for speed and for perfect streaks. Mistakes never cost points. " +
                "Spend coins on library upgrades, collect badges and climb the ranks from Intern to IT Sage.\n\n" +
                "<b>Controls:</b> WASD move | Mouse look | Space jump | E pick up / interact | R read | Q put back | J journal | Esc or PAUSE button pause\n" +
                "<b>Touch:</b> left stick move | swipe right side to look | USE, JUMP, READ, PUT BACK, JOURNAL and PAUSE buttons\n\n" +
                "<size=80%>Font: Pixelify Sans (SIL Open Font License).</size>",
                26f, UIKit.InkColor, TextAlignmentOptions.TopLeft);
            UIKit.Stretch(body.rectTransform, 36f);
            UIKit.MakeButton(p, "Back", modal.Close);
        }
    }

    /// <summary>
    /// Keeps the title sign and the buttons on a short screen: below a design area of 1500 x 860 UI units,
    /// the whole group scales down uniformly. On larger screens it fills the canvas as before.
    /// </summary>
    public class MenuFit : MonoBehaviour
    {
        const float DesignW = 1500f, DesignH = 860f;
        RectTransform rt, canvasRect;

        void LateUpdate()
        {
            if (rt == null) rt = (RectTransform)transform;
            if (canvasRect == null) canvasRect = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
            Vector2 c = canvasRect.rect.size;
            float s = Mathf.Min(1f, c.x / DesignW, c.y / DesignH);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(c.x / s, c.y / s);
            rt.localScale = new Vector3(s, s, 1f);
        }
    }
}

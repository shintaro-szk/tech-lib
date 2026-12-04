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

        // start screen effects (each on its own canvas, so the menu itself does not rebuild every frame)
        RectTransform titleSign, titleGlow, shine;
        Image titleGlowImg, badgeGlowImg;
        RectTransform[] dust;
        Image[] dustImg;
        Vector4[] dustSeed;   // x position, phase, rise speed, sway
        const int DustCount = 26;

        void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            // back from the Admin Demo: the real save again
            SaveSystem.ExitDemo();
            // back from the library: free what the old scene left behind, so a long session does not pile up memory
            Resources.UnloadUnusedAssets();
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
            BuildDust();

            // the title and the buttons scale down together on short screens (a phone with large UI text)
            var fit = UIKit.MakeRect(canvas.transform, "Menu Fit");
            fit.gameObject.AddComponent<MenuFit>();

            // soft gold glow behind the title sign (pulses slowly)
            titleGlowImg = UIKit.MakePanel(fit, "Title Glow", PixelArt.Glow);
            titleGlowImg.sprite = SoftGlow();
            titleGlowImg.raycastTarget = false;
            titleGlowImg.gameObject.AddComponent<Canvas>();
            titleGlow = titleGlowImg.rectTransform;
            titleGlow.anchorMin = titleGlow.anchorMax = new Vector2(0.5f, 0.76f);
            titleGlow.sizeDelta = new Vector2(1640f, 560f);

            // carved wooden title sign with ivy and lanterns
            var sign = UIKit.MakeWood(fit, "Title Sign");
            sign.raycastTarget = false;
            sign.gameObject.AddComponent<Canvas>();   // the slow bob moves only this canvas
            titleSign = sign.rectTransform;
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

            BuildGitHubBadge(fit);
            BuildAdminButton(fit);

            string status = d.hasProgress
                ? Ranks.For(d.totalScore).Title + "   |   " + d.totalScore.ToString("N0") + " points   |   " + d.coins + " coins   |   Topics learned " + d.learnedIds.Count + " / " + TopicDatabase.All.Count + "   |   Start continues where you left off"
                : "No save yet. Press Start to meet your first patron.";
            var info = UIKit.MakeText(canvas.transform, status, 26f, UIKit.TextColor);
            info.rectTransform.anchorMin = new Vector2(0f, 0.03f);
            info.rectTransform.anchorMax = new Vector2(1f, 0.1f);
            info.rectTransform.offsetMin = info.rectTransform.offsetMax = Vector2.zero;

            canvas.gameObject.AddComponent<UIAppear>().duration = 0.6f;
        }

        /// <summary>Golden dust specks that rise slowly over the background art.</summary>
        void BuildDust()
        {
            var holder = UIKit.MakeRect(canvas.transform, "Dust");
            UIKit.Stretch(holder);
            holder.gameObject.AddComponent<Canvas>();
            dust = new RectTransform[DustCount];
            dustImg = new Image[DustCount];
            dustSeed = new Vector4[DustCount];
            var rnd = new System.Random(7);
            for (int i = 0; i < DustCount; i++)
            {
                var img = UIKit.MakePanel(holder, "Speck", i % 3 == 0 ? PixelArt.Cream : PixelArt.Glow);
                img.raycastTarget = false;
                float size = 4f + (float)rnd.NextDouble() * 6f;
                img.rectTransform.sizeDelta = new Vector2(size, size);
                if (i % 4 == 0) img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);   // a few small diamonds
                dust[i] = img.rectTransform;
                dustImg[i] = img;
                dustSeed[i] = new Vector4((float)rnd.NextDouble(), (float)rnd.NextDouble(),
                    0.025f + (float)rnd.NextDouble() * 0.035f, 0.006f + (float)rnd.NextDouble() * 0.018f);
            }
        }

        // ---------- Admin Demo ----------

        /// <summary>SHA-256 of the admin password (the plain password is not kept in the code).</summary>
        const string AdminPasswordHash = "0ad1a494e35d7fac71c249014bc6733d4cf04982b5e96344e44d8538337a8eaa";

        /// <summary>"ADMIN DEMO" plaque at the bottom left, opposite the GitHub plaque.</summary>
        void BuildAdminButton(RectTransform fit)
        {
            var btn = UIKit.MakeButton(fit, "Admin Demo", OnAdmin, 104f, 30f);
            var rt = (RectTransform)btn.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0.12f);
            rt.pivot = new Vector2(0f, 0f);
            rt.anchoredPosition = new Vector2(44f, 0f);
            rt.sizeDelta = new Vector2(340f, 104f);
            var label = btn.GetComponentInChildren<TextMeshProUGUI>();
            label.text = "<b>ADMIN DEMO</b>\n<size=66%><color=#C9A66A>maxed-out library</color></size>";
            label.color = UIKit.AccentColor;
            label.lineSpacing = -8f;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.enableAutoSizing = true;
            label.fontSizeMin = 18f;
            label.fontSizeMax = 30f;
            label.margin = new Vector4(84f, 0f, 14f, 0f);
            var icon = UIKit.MakeIcon(rt, PixelArt.Trophy, 4f);
            icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            icon.rectTransform.anchoredPosition = new Vector2(50f, 0f);
        }

        void OnAdmin()
        {
            var p = modal.Open("Admin Demo", 860f, 560f);
            UIKit.MakeText(p, "Enter the admin password to open a maxed-out library: every topic, badge and upgrade. The demo saves nothing, and your own progress stays as it is.", 28f, UIKit.TextColor);
            TMP_InputField input = null;
            TextMeshProUGUI error = null;
            System.Action tryOpen = () =>
            {
                if (CheckAdminPassword(input.text))
                {
                    modal.Close();
                    StartDemo();
                }
                else
                {
                    AudioManager.Play(Sfx.Wrong, 0.6f);
                    error.text = "Wrong password.";
                    StartCoroutine(Refocus(input));
                }
            };
            input = UIKit.MakeInputField(p, "Password", null, true);
            input.onSubmit.AddListener(v => tryOpen());
            error = UIKit.MakeText(p, "", 26f, new Color(1f, 0.55f, 0.45f));
            error.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;
            var row = UIKit.MakeRow(p, 70f);
            UIKit.MakeButton(row, "Open Demo", () => tryOpen(), 70f, 30f);
            UIKit.MakeButton(row, "Back", modal.Close, 70f, 30f);
            input.ActivateInputField();
        }

        /// <summary>
        /// Clears the field and focuses it again on the next frame. Inside its own Enter (submit) event the field
        /// closes itself right after the event, so focusing it there does not hold.
        /// </summary>
        static IEnumerator Refocus(TMP_InputField input)
        {
            yield return null;
            if (input == null) yield break;
            input.text = "";
            if (UnityEngine.EventSystems.EventSystem.current != null) UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
            input.Select();
            input.ActivateInputField();
        }

        static bool CheckAdminPassword(string password)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password ?? ""));
                var sb = new System.Text.StringBuilder(64);
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return string.Equals(sb.ToString(), AdminPasswordHash, System.StringComparison.OrdinalIgnoreCase);
            }
        }

        void StartDemo()
        {
            if (loading) return;
            loading = true;
            SaveSystem.EnterDemo();
            SaveSystem.EnterFullscreenIfWanted();
            LoadingScreen.Show(LibrarySceneName);
        }

        /// <summary>"Open source on GitHub" plaque at the bottom right, with a gold glow and a moving shine.</summary>
        void BuildGitHubBadge(RectTransform fit)
        {
            var root = UIKit.MakeRect(fit, "GitHub");
            root.anchorMin = root.anchorMax = new Vector2(1f, 0.12f);
            root.pivot = new Vector2(1f, 0f);
            root.anchoredPosition = new Vector2(-44f, 0f);
            root.sizeDelta = new Vector2(500f, 104f);

            badgeGlowImg = UIKit.MakePanel(root, "Glow", PixelArt.Gold);
            badgeGlowImg.sprite = SoftGlow();
            badgeGlowImg.raycastTarget = false;
            badgeGlowImg.gameObject.AddComponent<Canvas>();
            UIKit.Stretch(badgeGlowImg.rectTransform, -46f);

            var btn = UIKit.MakeButton(root, "GitHub", () => Browser.OpenLink(Browser.RepoUrl), 104f, 30f);
            var brt = (RectTransform)btn.transform;
            UIKit.Stretch(brt);
            var label = btn.GetComponentInChildren<TextMeshProUGUI>();
            label.text = "<b>OPEN SOURCE ON GITHUB</b>\n<size=66%><color=#C9A66A>github.com/shintaro-szk/tech-lib</color></size>";
            label.color = UIKit.AccentColor;
            label.lineSpacing = -8f;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.enableAutoSizing = true;
            label.fontSizeMin = 18f;
            label.fontSizeMax = 30f;
            label.margin = new Vector4(96f, 0f, 14f, 0f);
            var icon = UIKit.MakeIcon(brt, PixelArt.OpenBook, 4f);
            icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            icon.rectTransform.anchoredPosition = new Vector2(54f, 0f);

            // a light shine that sweeps across the plaque every few seconds
            var mask = UIKit.MakeRect(brt, "Shine Mask");
            UIKit.Stretch(mask, 8f);
            mask.gameObject.AddComponent<RectMask2D>();
            mask.gameObject.AddComponent<Canvas>();
            mask.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var bar = UIKit.MakePanel(mask, "Shine", new Color(1f, 0.95f, 0.75f, 0.28f));
            bar.raycastTarget = false;
            shine = bar.rectTransform;
            shine.anchorMin = shine.anchorMax = new Vector2(0f, 0.5f);
            shine.sizeDelta = new Vector2(46f, 220f);
            shine.localRotation = Quaternion.Euler(0f, 0f, -22f);
            shine.anchoredPosition = new Vector2(-200f, 0f);
        }

        static Sprite softGlow;

        /// <summary>A soft round glow (white centre fading to clear edges), made once.</summary>
        static Sprite SoftGlow()
        {
            if (softGlow != null) return softGlow;
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                    a = a * a * (3f - 2f * a);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            softGlow = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
            return softGlow;
        }

        void Update()
        {
            if (backgroundArt == null) return;
            // slow drift + zoom on the background art
            float t = Time.unscaledTime;
            backgroundArt.localScale = Vector3.one * (1.08f + Mathf.Sin(t * 0.05f) * 0.03f);
            backgroundArt.anchoredPosition = new Vector2(Mathf.Sin(t * 0.04f) * 40f, Mathf.Cos(t * 0.03f) * 18f);

            // title: a slow bob and a pulsing glow
            float bob = Mathf.Sin(t * 0.9f) * 6f;
            if (titleSign != null) titleSign.anchoredPosition = new Vector2(0f, bob);
            if (titleGlow != null) titleGlow.anchoredPosition = new Vector2(0f, bob);
            if (titleGlowImg != null) titleGlowImg.color = new Color(PixelArt.Glow.r, PixelArt.Glow.g, PixelArt.Glow.b, 0.26f + 0.12f * Mathf.Sin(t * 1.6f));

            // GitHub plaque: a gentle glow pulse and a shine every 4 seconds
            if (badgeGlowImg != null) badgeGlowImg.color = new Color(PixelArt.Gold.r, PixelArt.Gold.g, PixelArt.Gold.b, 0.3f + 0.2f * Mathf.Sin(t * 2.2f));
            if (shine != null)
            {
                float k = Mathf.Repeat(t, 4f) / 0.9f;   // the sweep takes 0.9 s, then waits
                shine.anchoredPosition = new Vector2(Mathf.Lerp(-80f, 580f, Mathf.Clamp01(k)), 0f);
            }

            // golden dust
            if (dust != null)
            {
                for (int i = 0; i < DustCount; i++)
                {
                    Vector4 sd = dustSeed[i];
                    float y = Mathf.Repeat(sd.y + t * sd.z, 1f);
                    float x = sd.x + Mathf.Sin(t * 0.5f + sd.y * 6.28f) * sd.w;
                    Vector2 a = new Vector2(x, y * 1.1f - 0.05f);
                    dust[i].anchorMin = dust[i].anchorMax = a;
                    Color c = dustImg[i].color;
                    c.a = Mathf.Sin(y * Mathf.PI) * (0.35f + 0.35f * Mathf.Sin(t * 2f + i));
                    dustImg[i].color = c;
                }
            }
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
            var pageLe = page.gameObject.AddComponent<LayoutElement>();
            pageLe.flexibleHeight = 1f;
            pageLe.minHeight = 200f;
            // the text scrolls inside the page on a short screen, so it keeps its full size
            var pageText = UIKit.MakeScrollArea(page.rectTransform, 0f);
            UIKit.Stretch((RectTransform)pageText.parent.parent, 30f);
            var body = UIKit.MakeText(pageText,
                "<b>Tech Library</b> is a first-person game about running a library of IT books.\n\n" +
                "You are the librarian of an IT library. Patrons walk up to your desk and ask about an IT topic. " +
                "Find the book on the shelves and give it to them. Then they ask you a question about it, and a short explanation follows.\n\n" +
                "Earn points and coins for every patron: bonuses for the right book and answer on the first try, for speed and for perfect streaks. Mistakes never cost points. " +
                "Coins buy upgrades for the library. Badges and ranks (from Intern up to IT Sage) show how far you got.\n\n" +
                "<b>Controls:</b> WASD move | Mouse look | Space jump | E pick up / interact | R read | Q put back | J journal | 1 tutorial card | 2 skip tutorial | Esc or P pause\n" +
                "<b>Touch:</b> left stick move | swipe right side to look | USE, JUMP, READ, PUT BACK, JOURNAL and PAUSE buttons\n\n" +
                "<b>Source code:</b> github.com/shintaro-szk/tech-lib (MIT License)\n" +
                "<size=80%>Font: Pixelify Sans (SIL Open Font License).</size>",
                28f, UIKit.InkColor, TextAlignmentOptions.TopLeft);
            UIKit.MakeButton(p, "View on GitHub", () => Browser.OpenLink(Browser.RepoUrl));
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

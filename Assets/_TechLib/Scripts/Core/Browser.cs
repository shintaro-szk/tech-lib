using UnityEngine;

namespace TechLib
{
    /// <summary>
    /// Browser helpers for the web build (Assets/_TechLib/Plugins/WebGL/TechLibBrowser.jslib).
    /// In the editor and in the Windows app they fall back to the normal Unity behaviour.
    /// </summary>
    public static class Browser
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern int TechLib_IsPointerLocked();
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void TechLib_SetWantPointerLock(int want);
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void TechLib_SetWantFullscreen(int want, int persist);
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void TechLib_OpenLink(string url);
#endif

        /// <summary>The game's source code on GitHub.</summary>
        public const string RepoUrl = "https://github.com/shintaro-szk/tech-lib";

        /// <summary>Opens a web address: a new browser tab on the web, the default browser in the Windows app.</summary>
        public static void OpenLink(string url)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            TechLib_OpenLink(url);
#else
            Application.OpenURL(url);
#endif
        }

        /// <summary>True while the mouse is really locked to the game (only then may the mouse turn the view).</summary>
        public static bool PointerLocked
        {
            get
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                return TechLib_IsPointerLocked() != 0;
#else
                return Cursor.lockState == CursorLockMode.Locked;
#endif
            }
        }

        /// <summary>The game wants the mouse locked: the next click on the game asks the browser for the lock.</summary>
        public static void WantPointerLock(bool want)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            TechLib_SetWantPointerLock(want ? 1 : 0);
#endif
        }

        /// <summary>
        /// Web: the page enters fullscreen (the whole page, so the phone keyboard also works) on the next tap,
        /// click or key, and also at once when the last tap was a moment ago. persist stores the choice for the
        /// next visit (the loading screen reads it). Windows and editor: sets the window mode.
        /// </summary>
        public static void WantFullscreen(bool want, bool persist = true)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            TechLib_SetWantFullscreen(want ? 1 : 0, persist ? 1 : 0);
#else
            Screen.fullScreenMode = want ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
#endif
        }
    }
}

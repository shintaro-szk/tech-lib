using UnityEngine;

namespace TechLib
{
    public static class Browser
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern int TechLib_IsPointerLocked();
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void TechLib_SetWantPointerLock(int want);
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void TechLib_SetWantFullscreen(int want, int persist);
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void TechLib_OpenLink(string url);
#endif

        public const string RepoUrl = "https://github.com/shintaro-szk/tech-lib";

        public static void OpenLink(string url)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            TechLib_OpenLink(url);
#else
            Application.OpenURL(url);
#endif
        }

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

        public static void WantPointerLock(bool want)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            TechLib_SetWantPointerLock(want ? 1 : 0);
#endif
        }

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

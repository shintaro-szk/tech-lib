using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace TechLib
{
    /// <summary>
    /// Renders the 3D view into a texture and shows it full-screen while the UI stays crisp on top.
    /// The pixel size comes from Settings (SaveData.pixelSize: 1 off, 2 soft, 3 retro).
    ///
    /// Performance: the render height has a limit (1080 on desktop, 720 on touch screens), so a
    /// maximized window or a high-density phone screen does not render millions of extra pixels.
    /// An automatic quality factor also lowers the render size when frames are slow and raises it again
    /// when they are fast.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class PixelCamera : MonoBehaviour
    {
        const int DesktopMaxHeight = 1080;
        const int TouchMaxHeight = 720;
        const float MinQuality = 0.6f;
        const float SampleSeconds = 2f;
        const float FastFrame = 1f / 58f;

        Camera cam;
        Camera screenCam;
        RenderTexture rt;
        RawImage view;

        float quality = 1f;
        float sampleTime;
        int sampleFrames;

        static bool TouchScreen { get { return TouchInput.Active || Application.isMobilePlatform; } }

        void Start()
        {
            cam = GetComponent<Camera>();
            cam.allowMSAA = false;

            // A camera that draws nothing straight to the display, so Unity always has a camera
            // rendering to Display 1 (prevents the "No cameras rendering" overlay).
            var sc = new GameObject("Screen Camera");
            screenCam = sc.AddComponent<Camera>();
            screenCam.cullingMask = 0;
            screenCam.clearFlags = CameraClearFlags.SolidColor;
            screenCam.backgroundColor = new Color(0.12f, 0.07f, 0.03f);
            screenCam.depth = -100;
            screenCam.allowMSAA = false;
            screenCam.allowHDR = false;
            var data = screenCam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = false;
            data.renderShadows = false;

            var canvas = UIKit.MakeCanvas("Pixel View", -100);
            Destroy(canvas.GetComponent<GraphicRaycaster>());
            canvas.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            var rect = UIKit.MakeRect(canvas.transform, "View");
            UIKit.Stretch(rect);
            view = rect.gameObject.AddComponent<RawImage>();
            view.raycastTarget = false;
            Resize();
        }

        void LateUpdate()
        {
            AdaptQuality();
            Resize();
        }

        /// <summary>Lowers the render size when frames are slow, and raises it when they are fast.</summary>
        void AdaptQuality()
        {
            // a paused game (time scale 0) still renders; only skip very long frames such as loading
            float dt = Time.unscaledDeltaTime;
            if (dt > 0.5f) return;
            sampleTime += dt;
            sampleFrames++;
            if (sampleTime < SampleSeconds) return;

            float average = sampleTime / sampleFrames;
            sampleTime = 0f;
            sampleFrames = 0;
            float slowFrame = TouchScreen ? 1f / 28f : 1f / 45f;
            if (average > slowFrame) quality = Mathf.Max(MinQuality, quality - 0.1f);
            else if (average < FastFrame) quality = Mathf.Min(1f, quality + 0.05f);
        }

        void Resize()
        {
            int size = Mathf.Clamp(SaveSystem.Data.pixelSize, 1, 3);
            float w = Screen.width / (float)size;
            float h = Screen.height / (float)size;
            int maxHeight = TouchScreen ? TouchMaxHeight : DesktopMaxHeight;
            float scale = Mathf.Min(1f, maxHeight / Mathf.Max(1f, h)) * quality;
            int rw = Mathf.Max(160, Mathf.RoundToInt(w * scale));
            int rh = Mathf.Max(90, Mathf.RoundToInt(h * scale));
            if (rt != null && rt.width == rw && rt.height == rh) return;
            if (rt != null)
            {
                cam.targetTexture = null;
                rt.Release();
                Destroy(rt);
            }
            rt = new RenderTexture(rw, rh, 24, RenderTextureFormat.ARGB32)
            {
                filterMode = size == 1 ? FilterMode.Bilinear : FilterMode.Point,
                antiAliasing = 1,
                useMipMap = false,
                name = "PixelView"
            };
            rt.Create();
            cam.targetTexture = rt;
            view.texture = rt;
        }

        void OnDestroy()
        {
            if (cam != null) cam.targetTexture = null;
            if (rt != null) { rt.Release(); Destroy(rt); }
            if (screenCam != null) Destroy(screenCam.gameObject);
        }
    }
}

using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace TechLib
{
    [RequireComponent(typeof(Camera))]
    public class PixelCamera : MonoBehaviour
    {
        const int DesktopMaxHeight = 1080;
        const int TouchMaxHeight = 720;
        const float SoftLines = 540f;
        const float RetroLines = 300f;
        const float MinQuality = 0.8f;
        const float SampleSeconds = 2f;
        const float FastFrame = 1f / 58f;

        Camera cam;
        Camera screenCam;
        RenderTexture rt;
        RawImage view;
        RectTransform viewRect;

        float quality = 1f;
        float sampleTime;
        int sampleFrames;
        int lastMode = -1, lastScreenW, lastScreenH;

        static bool TouchScreen { get { return TouchInput.Active || Application.isMobilePlatform; } }

        void Start()
        {
            cam = GetComponent<Camera>();
            cam.allowMSAA = true;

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
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;
            var watcher = canvas.GetComponent<UIScaleWatcher>();
            if (watcher != null) Destroy(watcher);
            viewRect = UIKit.MakeRect(canvas.transform, "View");
            view = viewRect.gameObject.AddComponent<RawImage>();
            view.raycastTarget = false;
            Resize();
        }

        void LateUpdate()
        {
            AdaptQuality();
            Resize();
        }

        static int Mode { get { return Mathf.Clamp(SaveSystem.Data.pixelSize, (int)PixelStyle.Off, (int)PixelStyle.Retro); } }

        void AdaptQuality()
        {
            if (Mode != 1) { quality = 1f; sampleTime = 0f; sampleFrames = 0; return; }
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
            else if (average < FastFrame) quality = Mathf.Min(1f, quality + 0.1f);
        }

        void Resize()
        {
            int mode = Mode;
            int W = Mathf.Max(1, Screen.width), H = Mathf.Max(1, Screen.height);
            int rw, rh, k, msaa;
            FilterMode filter;
            if (mode == (int)PixelStyle.Off)
            {
                int maxHeight = TouchScreen ? TouchMaxHeight : DesktopMaxHeight;
                float scale = Mathf.Min(1f, maxHeight / (float)H) * quality;
                rw = Mathf.Max(160, Mathf.RoundToInt(W * scale));
                rh = Mathf.Max(90, Mathf.RoundToInt(H * scale));
                k = 0;
                filter = FilterMode.Bilinear;
                msaa = TouchScreen ? 1 : 2;
            }
            else
            {
                float lines = mode == 2 ? SoftLines : RetroLines;
                k = Mathf.Max(mode, Mathf.RoundToInt(H / lines));
                rw = Mathf.Max(1, Mathf.CeilToInt(W / (float)k));
                rh = Mathf.Max(1, Mathf.CeilToInt(H / (float)k));
                filter = FilterMode.Point;
                msaa = TouchScreen ? 2 : 4;
            }

            bool same = rt != null && rt.width == rw && rt.height == rh && rt.antiAliasing == msaa && rt.filterMode == filter
                        && mode == lastMode && W == lastScreenW && H == lastScreenH;
            if (same) return;
            lastMode = mode; lastScreenW = W; lastScreenH = H;

            if (rt != null)
            {
                cam.targetTexture = null;
                rt.Release();
                Destroy(rt);
            }
            rt = new RenderTexture(rw, rh, 24, RenderTextureFormat.ARGB32)
            {
                filterMode = filter,
                antiAliasing = msaa,
                useMipMap = false,
                name = "PixelView"
            };
            rt.Create();
            cam.targetTexture = rt;
            view.texture = rt;

            if (k == 0)
            {
                UIKit.Stretch(viewRect);
            }
            else
            {
                viewRect.anchorMin = viewRect.anchorMax = Vector2.zero;
                viewRect.pivot = Vector2.zero;
                viewRect.anchoredPosition = Vector2.zero;
                viewRect.sizeDelta = new Vector2(rw * k, rh * k);
            }
        }

        void OnDestroy()
        {
            if (cam != null) cam.targetTexture = null;
            if (rt != null) { rt.Release(); Destroy(rt); }
            if (screenCam != null) Destroy(screenCam.gameObject);
        }
    }
}

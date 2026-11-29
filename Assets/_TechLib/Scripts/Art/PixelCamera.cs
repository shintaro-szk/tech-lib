using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace TechLib
{
    /// <summary>
    /// Renders the 3D view at a fraction of the screen resolution and shows it full-screen with
    /// nearest-neighbour upscaling, giving the pixel-art look while the UI stays crisp on top.
    /// The pixel size comes from Settings (SaveData.pixelSize: 1 off, 2 soft, 3 retro).
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class PixelCamera : MonoBehaviour
    {
        Camera cam;
        Camera screenCam;
        RenderTexture rt;
        RawImage view;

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

        void LateUpdate() { Resize(); }

        void Resize()
        {
            int size = Mathf.Clamp(SaveSystem.Data.pixelSize, 1, 3);
            int w = Mathf.Max(160, Screen.width / size);
            int h = Mathf.Max(90, Screen.height / size);
            if (rt != null && rt.width == w && rt.height == h) return;
            if (rt != null)
            {
                cam.targetTexture = null;
                rt.Release();
                Destroy(rt);
            }
            rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32)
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

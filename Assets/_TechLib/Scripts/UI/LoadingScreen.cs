using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TechLib
{
    /// <summary>
    /// Archway loading screen that lives on its own DontDestroyOnLoad canvas, loads a scene and fades
    /// itself out afterwards. Running here (not on the menu object) means the scene change can't stop it.
    /// </summary>
    public class LoadingScreen : MonoBehaviour
    {
        const float MinShowTime = 0.8f;
        const float Timeout = 15f;
        const float FadeTime = 0.6f;

        public static void Show(string sceneName)
        {
            var canvas = UIKit.MakeCanvas("Loading", 100);
            DontDestroyOnLoad(canvas.gameObject);

            var holder = UIKit.MakeRect(canvas.transform, "Art Holder");
            UIKit.Stretch(holder);
            holder.gameObject.AddComponent<RectMask2D>();
            var img = UIKit.MakePanel(holder, "LibraryArch", new Color(0.3f, 0.18f, 0.08f));
            var sprite = Resources.Load<Sprite>("Art/LibraryArch");
            if (sprite != null)
            {
                img.sprite = sprite;
                img.color = Color.white;
                var fit = img.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = sprite.rect.width / sprite.rect.height;
            }
            else UIKit.Stretch(img.rectTransform);

            var plate = UIKit.MakeWood(canvas.transform, "Loading Plate");
            plate.rectTransform.anchorMin = plate.rectTransform.anchorMax = new Vector2(0.5f, 0.12f);
            plate.rectTransform.sizeDelta = new Vector2(700f, 110f);
            var label = UIKit.MakeText(plate.transform, "Opening the library...", 36f, UIKit.AccentColor);
            UIKit.Stretch(label.rectTransform, 16f);

            var screen = canvas.gameObject.AddComponent<LoadingScreen>();
            screen.StartCoroutine(screen.Run(sceneName));
        }

        IEnumerator Run(string sceneName)
        {
            var group = gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = true;

            // fade in
            for (float t = 0f; t < 0.3f; t += Time.unscaledDeltaTime)
            {
                group.alpha = t / 0.3f;
                yield return null;
            }
            group.alpha = 1f;
            AudioManager.Play(Sfx.Chime, 0.6f);
            yield return new WaitForSecondsRealtime(MinShowTime);

            var op = SceneManager.LoadSceneAsync(sceneName);
            float waited = 0f;
            while (op != null && !op.isDone && waited < Timeout)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
            // let the new scene build its first frame before revealing it
            yield return null;
            yield return null;

            group.blocksRaycasts = false;
            for (float f = 1f; f > 0f; f -= Time.unscaledDeltaTime / FadeTime)
            {
                group.alpha = f;
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}

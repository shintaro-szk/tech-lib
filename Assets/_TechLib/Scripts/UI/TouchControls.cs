using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TechLib
{
    /// <summary>Actions that the on-screen touch buttons can send.</summary>
    public enum TouchAction { Use, Jump, Read, PutBack, Journal, Pause }

    /// <summary>
    /// Touch input that the game reads, next to the keyboard and the mouse.
    /// TouchControls writes it. The player controller and LibraryGame read it.
    /// </summary>
    public static class TouchInput
    {
        /// <summary>A button press is valid for this many frames. Then it expires.</summary>
        const int PressLifetimeFrames = 2;

        static Vector2 look;
        static readonly Dictionary<TouchAction, int> pressFrame = new Dictionary<TouchAction, int>();

        /// <summary>True while the player uses a touch screen. The on-screen controls show only then.</summary>
        public static bool Active { get; set; }

        /// <summary>Joystick direction. Each axis is from -1 to 1.</summary>
        public static Vector2 Move { get; set; }

        /// <summary>Adds a look drag, in reference pixels (1080 = full screen height).</summary>
        public static void AddLook(Vector2 delta) { look += delta; }

        /// <summary>Returns the look drag since the last call, then clears it.</summary>
        public static Vector2 ConsumeLook()
        {
            var l = look;
            look = Vector2.zero;
            return l;
        }

        /// <summary>Records a button press.</summary>
        public static void Press(TouchAction action) { pressFrame[action] = Time.frameCount; }

        /// <summary>Returns true once for a recent press of the action.</summary>
        public static bool Consume(TouchAction action)
        {
            int frame;
            if (!pressFrame.TryGetValue(action, out frame)) return false;
            pressFrame.Remove(action);
            return Time.frameCount - frame <= PressLifetimeFrames;
        }

        /// <summary>Clears the joystick, the look drag and all presses.</summary>
        public static void Clear()
        {
            Move = Vector2.zero;
            look = Vector2.zero;
            pressFrame.Clear();
        }
    }

    /// <summary>
    /// On-screen controls for touch screens: a joystick that appears under the left thumb,
    /// a look area on the right side, and USE, JUMP, READ, PUT BACK, JOURNAL and PAUSE buttons.
    /// The controls show only in touch mode, and only while the player walks around.
    /// </summary>
    public class TouchControls : MonoBehaviour
    {
        const float ReferenceHeight = 1080f;
        const float StickRadius = 110f;
        const float MouseSwitchDelay = 0.5f;   // seconds; browsers send fake mouse events for touches
        static readonly Vector2 StickRestPosition = new Vector2(220f, 170f);

        /// <summary>LibraryGame sets this each frame: true while the player can walk and act.</summary>
        public bool Playing { get; set; }

        /// <summary>LibraryGame sets this each frame: true while the player holds a book.</summary>
        public bool HoldingBook { get; set; }

        Canvas canvas;
        RectTransform stickZone, stickBase, stickKnob;
        Image stickBaseImage, stickKnobImage;
        GameObject readButton, putBackButton;
        int stickPointer = int.MinValue;
        int lookPointer = int.MinValue;
        float lastTouchTime = -10f;

        public void Build()
        {
            canvas = UIKit.MakeCanvas("Touch", 10);   // above the HUD (0), below pop-ups (20)
            canvas.transform.SetParent(transform, false);

            BuildLookArea();
            BuildStick();

            MakeButton("USE", TouchAction.Use, new Vector2(1f, 0f), new Vector2(-190f, 200f), new Vector2(230f, 230f), 44f);
            MakeButton("JUMP", TouchAction.Jump, new Vector2(1f, 0f), new Vector2(-440f, 140f), new Vector2(170f, 150f), 34f);
            readButton = MakeButton("READ", TouchAction.Read, new Vector2(1f, 0f), new Vector2(-190f, 400f), new Vector2(190f, 110f), 30f);
            putBackButton = MakeButton("PUT BACK", TouchAction.PutBack, new Vector2(1f, 0f), new Vector2(-440f, 320f), new Vector2(210f, 110f), 28f);
            // top right, under the score panel: the top left and the top centre hold the Dialogue panel
            MakeButton("PAUSE", TouchAction.Pause, new Vector2(1f, 1f), new Vector2(-104f, -292f), new Vector2(160f, 80f), 26f);
            MakeButton("JOURNAL", TouchAction.Journal, new Vector2(1f, 1f), new Vector2(-294f, -292f), new Vector2(190f, 80f), 26f);

            TouchInput.Active = TouchInput.Active || Application.isMobilePlatform;
            canvas.enabled = false;
        }

        // ---------- building ----------

        void BuildLookArea()
        {
            var area = UIKit.MakePanel(canvas.transform, "Look Area", new Color(0f, 0f, 0f, 0f));
            area.rectTransform.anchorMin = new Vector2(0.42f, 0f);
            area.rectTransform.anchorMax = new Vector2(1f, 0.8f);
            area.rectTransform.offsetMin = area.rectTransform.offsetMax = Vector2.zero;

            var trigger = area.gameObject.AddComponent<EventTrigger>();
            AddEvent(trigger, EventTriggerType.PointerDown, e =>
            {
                if (lookPointer == int.MinValue) lookPointer = ((PointerEventData)e).pointerId;
            });
            AddEvent(trigger, EventTriggerType.Drag, e =>
            {
                var p = (PointerEventData)e;
                if (p.pointerId == lookPointer) TouchInput.AddLook(p.delta * (ReferenceHeight / Mathf.Max(1f, Screen.height)));
            });
            AddEvent(trigger, EventTriggerType.PointerUp, e =>
            {
                if (((PointerEventData)e).pointerId == lookPointer) lookPointer = int.MinValue;
            });
        }

        void BuildStick()
        {
            var zone = UIKit.MakePanel(canvas.transform, "Stick Area", new Color(0f, 0f, 0f, 0f));
            stickZone = zone.rectTransform;
            stickZone.anchorMin = Vector2.zero;
            stickZone.anchorMax = new Vector2(0.42f, 0.4f);   // the bottom of the left side: the tutorial card is above it
            stickZone.pivot = Vector2.zero;
            stickZone.offsetMin = stickZone.offsetMax = Vector2.zero;

            stickBaseImage = UIKit.MakeWood(stickZone, "Stick Base");
            stickBase = stickBaseImage.rectTransform;
            stickBase.anchorMin = stickBase.anchorMax = Vector2.zero;
            stickBase.sizeDelta = new Vector2(StickRadius * 2.2f, StickRadius * 2.2f);
            stickBase.anchoredPosition = StickRestPosition;
            stickBaseImage.raycastTarget = false;

            stickKnobImage = UIKit.MakePanel(stickBase, "Stick Knob", Color.white);
            UIKit.Skin(stickKnobImage, PixelArt.WoodFrame(1));
            stickKnob = stickKnobImage.rectTransform;
            stickKnob.anchorMin = stickKnob.anchorMax = new Vector2(0.5f, 0.5f);
            stickKnob.sizeDelta = new Vector2(110f, 110f);
            stickKnobImage.raycastTarget = false;
            SetStickAlpha(0.45f);

            var trigger = zone.gameObject.AddComponent<EventTrigger>();
            AddEvent(trigger, EventTriggerType.PointerDown, e =>
            {
                var p = (PointerEventData)e;
                if (stickPointer != int.MinValue) return;
                stickPointer = p.pointerId;
                Vector2 local;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(stickZone, p.position, null, out local))
                    stickBase.anchoredPosition = local;
                SetStickAlpha(0.9f);
                UpdateStick(p.position);
            });
            AddEvent(trigger, EventTriggerType.Drag, e =>
            {
                var p = (PointerEventData)e;
                if (p.pointerId == stickPointer) UpdateStick(p.position);
            });
            AddEvent(trigger, EventTriggerType.PointerUp, e =>
            {
                if (((PointerEventData)e).pointerId == stickPointer) ReleaseStick();
            });
        }

        GameObject MakeButton(string label, TouchAction action, Vector2 anchor, Vector2 position, Vector2 size, float fontSize)
        {
            var img = UIKit.MakeWood(canvas.transform, label + " Touch Button");
            img.rectTransform.anchorMin = img.rectTransform.anchorMax = anchor;
            img.rectTransform.anchoredPosition = position;
            img.rectTransform.sizeDelta = size;
            img.color = new Color(1f, 1f, 1f, 0.92f);
            var text = UIKit.MakeText(img.transform, label, fontSize, UIKit.AccentColor);
            text.fontStyle = FontStyles.Bold;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            UIKit.Stretch(text.rectTransform, 8f);

            var trigger = img.gameObject.AddComponent<EventTrigger>();
            AddEvent(trigger, EventTriggerType.PointerDown, e =>
            {
                TouchInput.Press(action);
                UIKit.Skin(img, PixelArt.WoodFrame(2));
                img.color = new Color(1f, 1f, 1f, 0.92f);
                AudioManager.Play(Sfx.Click, 0.4f);
            });
            AddEvent(trigger, EventTriggerType.PointerUp, e =>
            {
                UIKit.Skin(img, PixelArt.WoodFrame(0));
                img.color = new Color(1f, 1f, 1f, 0.92f);
            });
            return img.gameObject;
        }

        static void AddEvent(EventTrigger trigger, EventTriggerType type, UnityEngine.Events.UnityAction<BaseEventData> action)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(action);
            trigger.triggers.Add(entry);
        }

        // ---------- joystick ----------

        void UpdateStick(Vector2 screenPosition)
        {
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(stickZone, screenPosition, null, out local)) return;
            Vector2 offset = Vector2.ClampMagnitude(local - stickBase.anchoredPosition, StickRadius);
            stickKnob.anchoredPosition = offset;
            TouchInput.Move = offset / StickRadius;
        }

        void ReleaseStick()
        {
            stickPointer = int.MinValue;
            TouchInput.Move = Vector2.zero;
            stickKnob.anchoredPosition = Vector2.zero;
            stickBase.anchoredPosition = StickRestPosition;
            SetStickAlpha(0.45f);
        }

        void SetStickAlpha(float a)
        {
            stickBaseImage.color = new Color(1f, 1f, 1f, a);
            stickKnobImage.color = new Color(1f, 1f, 1f, a);
        }

        // ---------- touch mode and visibility ----------

        void Update()
        {
            DetectInputMode();

            bool show = TouchInput.Active && Playing;
            if (canvas.enabled != show)
            {
                canvas.enabled = show;
                if (!show)
                {
                    // the controls hide (pop-up opened, or keyboard used): let go of everything
                    ReleaseStick();
                    lookPointer = int.MinValue;
                    TouchInput.Clear();
                }
            }
            if (show)
            {
                readButton.SetActive(HoldingBook);
                putBackButton.SetActive(HoldingBook);
                ReleaseLostPointers();
            }
        }

        /// <summary>
        /// A touch can end without a PointerUp event (a system gesture, the browser cancels the touch, a finger
        /// leaves the screen edge). Then the stick would keep pushing in one direction. When no finger touches the
        /// screen any more, let go of the stick and the look drag.
        /// </summary>
        void ReleaseLostPointers()
        {
            if (stickPointer == int.MinValue && lookPointer == int.MinValue) return;
            bool anyDown = false;
            var touch = Touchscreen.current;
            if (touch != null)
                foreach (var t in touch.touches)
                    if (t.press.isPressed) { anyDown = true; break; }
            var mouse = Mouse.current;
            if (!anyDown && mouse != null && mouse.leftButton.isPressed) anyDown = true;
            if (!anyDown || !Application.isFocused)
            {
                if (stickPointer != int.MinValue) ReleaseStick();
                lookPointer = int.MinValue;
            }
        }

        void DetectInputMode()
        {
            var touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.press.isPressed)
            {
                lastTouchTime = Time.unscaledTime;
                TouchInput.Active = true;
                return;
            }
            if (!TouchInput.Active) return;

            var kb = Keyboard.current;
            if (kb != null && kb.anyKey.wasPressedThisFrame)
            {
                TouchInput.Active = false;
                return;
            }
            var mouse = Mouse.current;
            if (mouse != null && mouse.delta.ReadValue().sqrMagnitude > 4f && Time.unscaledTime - lastTouchTime > MouseSwitchDelay)
                TouchInput.Active = false;
        }

        void OnDestroy() { TouchInput.Clear(); }
    }
}

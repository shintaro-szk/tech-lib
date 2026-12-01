using UnityEngine;
using UnityEngine.InputSystem;

namespace TechLib
{
    /// <summary>
    /// First-person walking, mouse look and jumping. Jumping uses real gravity with coyote time and a
    /// jump buffer, keeps its momentum in the air and dips the camera a little on landing.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        public Transform cameraTransform;
        public float speed = 4f;
        public float jumpHeight = 1.0f;
        public float gravity = 22f;

        const float GroundAccel = 40f;    // near-instant on the ground (same feel as before)
        const float AirAccel = 7f;        // gentle steering in the air, momentum is kept
        const float CoyoteTime = 0.12f;   // can still jump just after walking off an edge
        const float JumpBuffer = 0.15f;   // a press just before landing still jumps
        const float StickToGround = -2f;
        const float TouchLookFactor = 1.0f;   // a full-height swipe turns about 130 degrees at the default sensitivity (20 %)

        CharacterController cc;
        float pitch;
        float stepTimer;
        bool controllable;

        Vector3 horizontalVelocity;
        float verticalVelocity;
        float lastGroundedTime = -10f;
        float jumpRequestTime = -10f;
        int jumpRequestFrame = -10;
        bool wasGrounded = true;

        // landing dip
        Vector3 cameraBase;
        bool cameraBaseSet;
        float dip, dipVelocity;

        public bool IsGrounded { get { return cc != null && cc.isGrounded; } }

        void Awake() { cc = GetComponent<CharacterController>(); }

        public void SetControl(bool on)
        {
            controllable = on;
            // A touch screen has no mouse to lock, and mobile browsers reject the lock request.
            bool lockMouse = on && !TouchInput.Active;
            Cursor.lockState = lockMouse ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !lockMouse;
            Browser.WantPointerLock(lockMouse);
        }

        /// <summary>Puts the player at a position, facing the yaw angle, with no speed (Return to Desk, fall rescue).</summary>
        public void Teleport(Vector3 position, float yaw)
        {
            bool was = cc.enabled;
            cc.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            cc.enabled = was;
            pitch = 0f;
            if (cameraTransform != null) cameraTransform.localEulerAngles = Vector3.zero;
            horizontalVelocity = Vector3.zero;
            verticalVelocity = 0f;
        }

        /// <summary>Asks for a jump; it happens as soon as the player is (or just was) on the ground.</summary>
        public void Jump()
        {
            jumpRequestTime = Time.time;
            jumpRequestFrame = Time.frameCount;
        }

        void Update()
        {
            if (cc == null || !cc.enabled || cameraTransform == null) return;
            if (!cameraBaseSet)
            {
                cameraBase = cameraTransform.localPosition;
                cameraBaseSet = true;
            }

            // ---- input: keyboard and mouse (with window focus) plus touch; gravity keeps working while a pop-up is open ----
            Vector3 wish = Vector3.zero;
            Vector2 touchLook = TouchInput.ConsumeLook();
            if (controllable)
            {
                var mouse = Mouse.current;
                var kb = Keyboard.current;
                bool focused = Application.isFocused;

                Vector2 look = touchLook * SaveSystem.Data.sensitivity * TouchLookFactor;
                // Browsers send fake mouse moves for touches, so the mouse does not turn the view in touch mode.
                // The mouse turns the view only while it is really locked: a free cursor stops at the screen edge,
                // and the view could not turn further (no full 360 degrees). Until the lock is back, the game
                // shows "Click to look around".
                if (mouse != null && focused && !TouchInput.Active && Browser.PointerLocked) look += mouse.delta.ReadValue() * SaveSystem.Data.sensitivity;
                transform.Rotate(0f, look.x, 0f);
                pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
                cameraTransform.localEulerAngles = new Vector3(pitch, 0f, 0f);

                Vector2 move = TouchInput.Move;
                if (kb != null && focused)
                {
                    move.x += (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
                    move.y += (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
                    if (kb.spaceKey.wasPressedThisFrame) Jump();
                }
                if (TouchInput.Consume(TouchAction.Jump)) Jump();
                wish = transform.right * move.x + transform.forward * move.y;
                if (wish.sqrMagnitude > 1f) wish.Normalize();
            }

            float dt = Time.deltaTime;
            bool grounded = cc.isGrounded;
            if (grounded) lastGroundedTime = Time.time;

            // ---- horizontal: ease toward the input (fast on the ground, gentle in the air) ----
            float accel = grounded ? GroundAccel : AirAccel;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, wish * speed, accel * speed * dt);

            // ---- vertical: gravity, jump with coyote time + buffer ----
            if (grounded && verticalVelocity < 0f) verticalVelocity = StickToGround;
            bool canJump = Time.time - lastGroundedTime <= CoyoteTime && verticalVelocity <= 0.01f;
            // a press counts for the buffer time, and always for at least the next frame (even at low fps)
            bool requested = Time.time - jumpRequestTime <= JumpBuffer || Time.frameCount - jumpRequestFrame <= 1;
            if (requested && canJump)
            {
                verticalVelocity = Mathf.Sqrt(2f * gravity * jumpHeight);
                jumpRequestTime = -10f;
                jumpRequestFrame = -10;
                lastGroundedTime = -10f;
                AudioManager.Play(Sfx.Footstep, 0.3f);
            }
            // midpoint integration: the same jump height at any frame rate
            float stepVertical = verticalVelocity - 0.5f * gravity * dt;
            verticalVelocity -= gravity * dt;

            float fallSpeed = -verticalVelocity;
            var flags = cc.Move((horizontalVelocity + Vector3.up * stepVertical) * dt);
            if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f) verticalVelocity = 0f;   // bumped the ceiling

            bool nowGrounded = cc.isGrounded;
            if (nowGrounded && !wasGrounded && fallSpeed > 3f) Land(fallSpeed);
            wasGrounded = nowGrounded;

            // ---- camera landing dip (spring back) ----
            dip = Mathf.SmoothDamp(dip, 0f, ref dipVelocity, 0.12f, Mathf.Infinity, dt);
            if (cameraBaseSet) cameraTransform.localPosition = cameraBase + Vector3.down * dip;

            // ---- footsteps (only while walking on the ground) ----
            if (nowGrounded && horizontalVelocity.sqrMagnitude > 0.5f)
            {
                stepTimer -= dt;
                if (stepTimer <= 0f)
                {
                    AudioManager.Play(Sfx.Footstep, 0.35f);
                    stepTimer = 0.48f;
                }
            }
            else stepTimer = 0.1f;
        }

        void Land(float fallSpeed)
        {
            float k = Mathf.Clamp01((fallSpeed - 3f) / 9f);
            dip = Mathf.Lerp(0.05f, 0.16f, k);
            dipVelocity = 0f;
            AudioManager.Play(Sfx.Footstep, 0.45f);
            AudioManager.Play(Sfx.Place, Mathf.Lerp(0.2f, 0.45f, k));
        }
    }
}

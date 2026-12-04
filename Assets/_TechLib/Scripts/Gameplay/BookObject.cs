using System.Collections;
using UnityEngine;

namespace TechLib
{
    /// <summary>A physical book on a shelf that represents one topic.</summary>
    public class BookObject : MonoBehaviour, IInteractable
    {
        public const int UpperRow = 1;   // eye level: levels 1-5
        public const int LowerRow = 2;   // levels 6-10
        const float PullSpeed = 8f;      // how fast the looked-at book slides out
        const float PullDistance = 0.05f;

        public TopicData Topic;
        public Transform HomeParent;
        public Vector3 HomeLocalPos;
        public Quaternion HomeLocalRot;
        public int ShelfRow;   // UpperRow or LowerRow (for the catalog hint)

        public Renderer Band;                       // gold band on the spine; glows while the player looks at the book
        public Material BandNormal, BandGlow;

        Collider col;
        Coroutine moving;
        bool highlighted;
        float pull;   // 0 = on the shelf, 1 = pulled out a little toward the player

        public bool AtHome { get; private set; } = true;

        void Awake() { col = GetComponent<Collider>(); }

        // ---------- IInteractable ----------

        public string Prompt(LibraryGame game)
        {
            return "<b>" + Topic.Title + "</b>\n<size=75%>" + LibraryGame.UseKey + " Pick up and read</size>";
        }

        public void Use(LibraryGame game)
        {
            if (AtHome) game.PickUp(this);
        }

        /// <summary>The book the crosshair is on slides out a little and its gold band glows.</summary>
        public void SetHighlight(bool on)
        {
            if (highlighted == on) return;
            highlighted = on;
            if (Band != null && BandNormal != null && BandGlow != null) Band.sharedMaterial = on ? BandGlow : BandNormal;
        }

        void Update()
        {
            if (!AtHome || moving != null) { pull = 0f; return; }
            float target = highlighted ? 1f : 0f;
            if (pull == target) return;
            pull = Mathf.MoveTowards(pull, target, Time.deltaTime * PullSpeed);
            transform.localPosition = HomeLocalPos + new Vector3(0f, 0f, -PullDistance * pull);   // local -z faces the room
        }

        public void MoveTo(Transform parent, Vector3 localPos, Quaternion localRot, float duration = 0.3f, bool home = false)
        {
            if (moving != null) StopCoroutine(moving);
            SetHighlight(false);
            pull = 0f;
            transform.SetParent(parent, true);
            AtHome = home;
            if (col != null) col.enabled = home;
            if (!gameObject.activeInHierarchy || duration <= 0f)
            {
                transform.localPosition = localPos;
                transform.localRotation = localRot;
                return;
            }
            moving = StartCoroutine(Animate(localPos, localRot, duration));
        }

        public void ReturnHome(float duration = 0.35f)
        {
            MoveTo(HomeParent, HomeLocalPos, HomeLocalRot, duration, true);
        }

        IEnumerator Animate(Vector3 pos, Quaternion rot, float duration)
        {
            Vector3 p0 = transform.localPosition;
            Quaternion r0 = transform.localRotation;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, t / duration);
                transform.localPosition = Vector3.Lerp(p0, pos, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.05f;
                transform.localRotation = Quaternion.Slerp(r0, rot, k);
                yield return null;
            }
            transform.localPosition = pos;
            transform.localRotation = rot;
            moving = null;
        }
    }

    /// <summary>Rotates clock hands to the real local time.</summary>
    public class WallClock : MonoBehaviour
    {
        public Transform hourHand, minuteHand;

        void Update()
        {
            var now = System.DateTime.Now;
            float minutes = now.Minute + now.Second / 60f;
            float hours = (now.Hour % 12) + minutes / 60f;
            if (minuteHand != null) minuteHand.localRotation = Quaternion.Euler(0f, 0f, -minutes * 6f);
            if (hourHand != null) hourHand.localRotation = Quaternion.Euler(0f, 0f, -hours * 30f);
        }
    }

    /// <summary>Keeps world-space labels facing the camera.</summary>
    public class Billboard : MonoBehaviour
    {
        void LateUpdate()
        {
            var cam = Camera.main;
            if (cam == null) return;
            Vector3 dir = transform.position - cam.transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(dir);
        }
    }
}

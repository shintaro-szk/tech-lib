using System.Collections;
using TMPro;
using UnityEngine;

namespace TechLib
{
    public enum InteractKind { Shelf, Desk, Patron, Book, Terminal, Shop }

    /// <summary>Put on a collider that the player can look at and press E on.</summary>
    public class Interactable : MonoBehaviour
    {
        public InteractKind kind;
        public Category category;
    }

    /// <summary>
    /// A procedurally built, procedurally animated library visitor: walks with swinging limbs, breathes
    /// while idle, turns its head toward the player and shows a name tag and speech bubble.
    /// </summary>
    public class PatronNPC : MonoBehaviour
    {
        public float walkSpeed = 2.0f;

        Transform visual, torso, head, armL, armR, legL, legR, labelRoot;
        TextMeshPro nameTag, bubble;
        GameObject bubbleBg;
        bool walking;
        float walkPhase;
        float idleTime;

        public Transform HandSlot { get; private set; }

        // ---------- construction ----------

        public static PatronNPC Create(Transform parent, PatronProfile profile, string displayName, bool girl, System.Random rng)
        {
            var go = new GameObject("Patron " + displayName);
            go.transform.SetParent(parent, false);
            var npc = go.AddComponent<PatronNPC>();
            npc.Build(profile, displayName, girl, rng);

            var col = go.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 0.95f, 0f);
            col.height = 1.9f;
            col.radius = 0.35f;
            go.AddComponent<Interactable>().kind = InteractKind.Patron;
            return npc;
        }

        void Build(PatronProfile profile, string displayName, bool girl, System.Random rng)
        {
            Color skin = Color.Lerp(new Color(0.98f, 0.82f, 0.68f), new Color(0.45f, 0.3f, 0.2f), (float)rng.NextDouble());
            Color hair = Color.Lerp(new Color(0.1f, 0.07f, 0.05f), new Color(0.75f, 0.55f, 0.3f), (float)rng.NextDouble() * 0.8f);
            Color shirt = Color.Lerp(profile.Outfit, Color.HSVToRGB((float)rng.NextDouble(), 0.5f, 0.8f), 0.25f);
            Color pants = Color.Lerp(new Color(0.15f, 0.18f, 0.3f), new Color(0.35f, 0.3f, 0.25f), (float)rng.NextDouble());
            var mSkin = LibraryWorld.MakeMat(skin);
            var mShirt = LibraryWorld.MakeMat(shirt);
            var mPants = LibraryWorld.MakeMat(pants);
            var mHair = LibraryWorld.MakeMat(hair);
            var mDark = LibraryWorld.MakeMat(new Color(0.05f, 0.05f, 0.06f));

            visual = new GameObject("Visual").transform;
            visual.SetParent(transform, false);

            legL = Limb("Leg L", visual, new Vector3(-0.12f, 0.85f, 0f), 0.85f, girl ? 0.14f : 0.16f, mPants);
            legR = Limb("Leg R", visual, new Vector3(0.12f, 0.85f, 0f), 0.85f, girl ? 0.14f : 0.16f, mPants);
            LibraryWorld.Prim(PrimitiveType.Cube, "Shoe", legL, new Vector3(0f, -0.83f, 0.05f), new Vector3(0.15f, 0.07f, 0.26f), mDark);
            LibraryWorld.Prim(PrimitiveType.Cube, "Shoe", legR, new Vector3(0f, -0.83f, 0.05f), new Vector3(0.15f, 0.07f, 0.26f), mDark);

            torso = new GameObject("Torso").transform;
            torso.SetParent(visual, false);
            torso.localPosition = new Vector3(0f, 1.18f, 0f);
            LibraryWorld.Prim(PrimitiveType.Capsule, "Body", torso, Vector3.zero,
                girl ? new Vector3(0.42f, 0.38f, 0.27f) : new Vector3(0.48f, 0.38f, 0.3f), mShirt);

            float shoulder = girl ? 0.26f : 0.3f;
            armL = Limb("Arm L", torso, new Vector3(-shoulder, 0.25f, 0f), 0.62f, girl ? 0.11f : 0.12f, mShirt);
            armR = Limb("Arm R", torso, new Vector3(shoulder, 0.25f, 0f), 0.62f, girl ? 0.11f : 0.12f, mShirt);
            LibraryWorld.Prim(PrimitiveType.Sphere, "Hand", armL, new Vector3(0f, -0.62f, 0f), Vector3.one * 0.11f, mSkin);
            LibraryWorld.Prim(PrimitiveType.Sphere, "Hand", armR, new Vector3(0f, -0.62f, 0f), Vector3.one * 0.11f, mSkin);
            HandSlot = new GameObject("Hand Slot").transform;
            HandSlot.SetParent(armR, false);
            HandSlot.localPosition = new Vector3(0.02f, -0.6f, 0.1f);
            HandSlot.localRotation = Quaternion.Euler(0f, 90f, 0f);

            head = new GameObject("Head").transform;
            head.SetParent(torso, false);
            head.localPosition = new Vector3(0f, 0.55f, 0f);
            LibraryWorld.Prim(PrimitiveType.Cylinder, "Neck", head, new Vector3(0f, -0.12f, 0f), new Vector3(0.1f, 0.06f, 0.1f), mSkin);
            LibraryWorld.Prim(PrimitiveType.Sphere, "Face", head, new Vector3(0f, 0.08f, 0f), new Vector3(0.32f, 0.36f, 0.32f), mSkin);
            LibraryWorld.Prim(PrimitiveType.Sphere, "Hair", head, new Vector3(0f, 0.16f, -0.03f), new Vector3(0.35f, 0.26f, 0.35f), mHair);
            LibraryWorld.Prim(PrimitiveType.Sphere, "Eye L", head, new Vector3(-0.065f, 0.1f, 0.15f), Vector3.one * 0.045f, mDark);
            LibraryWorld.Prim(PrimitiveType.Sphere, "Eye R", head, new Vector3(0.065f, 0.1f, 0.15f), Vector3.one * 0.045f, mDark);
            LibraryWorld.Prim(PrimitiveType.Cube, "Smile", head, new Vector3(0f, 0.0f, 0.155f), new Vector3(0.08f, 0.015f, 0.01f),
                LibraryWorld.MakeMat(girl ? new Color(0.85f, 0.3f, 0.4f) : new Color(0.55f, 0.2f, 0.2f)));

            if (girl) BuildGirlDetails(rng, mHair, mDark, shirt);

            switch (profile.Accessory)
            {
                case Accessory.Backpack:
                    LibraryWorld.Prim(PrimitiveType.Cube, "Backpack", torso, new Vector3(0f, 0.02f, -0.22f), new Vector3(0.38f, 0.45f, 0.18f), LibraryWorld.MakeMat(new Color(0.85f, 0.3f, 0.25f)));
                    break;
                case Accessory.Glasses:
                    LibraryWorld.Prim(PrimitiveType.Cube, "Glasses", head, new Vector3(0f, 0.1f, 0.165f), new Vector3(0.24f, 0.05f, 0.01f), mDark);
                    break;
                case Accessory.Badge:
                    LibraryWorld.Prim(PrimitiveType.Cube, "Lanyard", torso, new Vector3(0f, 0.12f, 0.155f), new Vector3(0.02f, 0.3f, 0.01f), LibraryWorld.MakeMat(new Color(0.2f, 0.5f, 0.9f)));
                    LibraryWorld.Prim(PrimitiveType.Cube, "Badge", torso, new Vector3(0f, -0.05f, 0.16f), new Vector3(0.09f, 0.12f, 0.01f), LibraryWorld.MakeMat(Color.white));
                    break;
                case Accessory.Hat:
                    LibraryWorld.Prim(PrimitiveType.Cylinder, "Brim", head, new Vector3(0f, 0.25f, 0f), new Vector3(0.5f, 0.012f, 0.5f), LibraryWorld.MakeMat(new Color(0.75f, 0.6f, 0.35f)));
                    LibraryWorld.Prim(PrimitiveType.Cylinder, "Crown", head, new Vector3(0f, 0.33f, 0f), new Vector3(0.3f, 0.08f, 0.3f), LibraryWorld.MakeMat(new Color(0.75f, 0.6f, 0.35f)));
                    break;
            }

            // Labels above the head
            labelRoot = new GameObject("Labels").transform;
            labelRoot.SetParent(transform, false);
            labelRoot.localPosition = new Vector3(0f, 2.34f, 0f);   // clear of hats and hair
            labelRoot.gameObject.AddComponent<Billboard>();

            nameTag = MakeLabel(labelRoot, displayName + "  <size=80%><color=#ffc75a>" + profile.Label + "</color></size>", new Vector3(0f, 0f, 0f), 1.6f, new Vector2(1.9f, 0.26f));
            bubbleBg = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(bubbleBg.GetComponent<Collider>());
            bubbleBg.name = "Bubble";
            bubbleBg.transform.SetParent(labelRoot, false);
            // speech bubble beside the head (comic style), so it never hides behind the Dialogue panel at the top
            var bubblePos = new Vector3(0.95f, -0.36f, 0f);
            bubbleBg.transform.localPosition = bubblePos + new Vector3(0f, 0f, 0.01f);
            bubbleBg.transform.localScale = new Vector3(1.1f, 0.4f, 1f);
            bubbleBg.GetComponent<Renderer>().sharedMaterial = LibraryWorld.MakeMat(new Color(0.12f, 0.16f, 0.26f));
            bubble = MakeLabel(labelRoot, "", bubblePos, 1.8f, new Vector2(1.04f, 0.36f));
            bubble.color = Color.white;
            SetBubble(null);
        }

        /// <summary>Long hair or a ponytail, lashes, a hair clip and a skirt, so girl patrons read as girls.</summary>
        void BuildGirlDetails(System.Random rng, Material mHair, Material mDark, Color shirt)
        {
            int style = rng.Next(3);   // 0, 1: long hair   2: ponytail
            if (style < 2)
            {
                // hair falling down the back to the shoulders, with locks framing the face
                LibraryWorld.Prim(PrimitiveType.Cube, "Hair Back", head, new Vector3(0f, -0.02f, -0.1f), new Vector3(0.36f, 0.48f, 0.16f), mHair);
                LibraryWorld.Prim(PrimitiveType.Cube, "Hair Lock L", head, new Vector3(-0.16f, -0.02f, 0.01f), new Vector3(0.07f, 0.36f, 0.18f), mHair);
                LibraryWorld.Prim(PrimitiveType.Cube, "Hair Lock R", head, new Vector3(0.16f, -0.02f, 0.01f), new Vector3(0.07f, 0.36f, 0.18f), mHair);
            }
            else
            {
                LibraryWorld.Prim(PrimitiveType.Sphere, "Hair Tie", head, new Vector3(0f, 0.17f, -0.19f), Vector3.one * 0.1f, mHair);
                var tail = LibraryWorld.Prim(PrimitiveType.Capsule, "Ponytail", head, new Vector3(0f, 0.0f, -0.24f), new Vector3(0.11f, 0.17f, 0.11f), mHair);
                tail.transform.localRotation = Quaternion.Euler(-15f, 0f, 0f);
                LibraryWorld.Prim(PrimitiveType.Cube, "Hair Lock L", head, new Vector3(-0.155f, 0.06f, 0.03f), new Vector3(0.05f, 0.2f, 0.12f), mHair);
                LibraryWorld.Prim(PrimitiveType.Cube, "Hair Lock R", head, new Vector3(0.155f, 0.06f, 0.03f), new Vector3(0.05f, 0.2f, 0.12f), mHair);
            }

            // hair clip in a bright colour
            var clip = LibraryWorld.MakeMat(Color.HSVToRGB((float)rng.NextDouble(), 0.6f, 0.95f));
            LibraryWorld.Prim(PrimitiveType.Cube, "Hair Clip", head, new Vector3(0.12f, 0.24f, 0.08f), new Vector3(0.08f, 0.04f, 0.04f), clip);

            // eyelashes
            var lashL = LibraryWorld.Prim(PrimitiveType.Cube, "Lash L", head, new Vector3(-0.075f, 0.135f, 0.155f), new Vector3(0.06f, 0.012f, 0.01f), mDark);
            lashL.transform.localRotation = Quaternion.Euler(0f, 0f, 12f);
            var lashR = LibraryWorld.Prim(PrimitiveType.Cube, "Lash R", head, new Vector3(0.075f, 0.135f, 0.155f), new Vector3(0.06f, 0.012f, 0.01f), mDark);
            lashR.transform.localRotation = Quaternion.Euler(0f, 0f, -12f);

            // skirt over the upper legs, with a slightly flared hem
            Color skirt = Color.Lerp(Color.HSVToRGB((float)rng.NextDouble(), 0.45f, 0.6f), shirt * 0.7f, 0.3f);
            skirt.a = 1f;
            var mSkirt = LibraryWorld.MakeMat(skirt);
            LibraryWorld.Prim(PrimitiveType.Cylinder, "Skirt", visual, new Vector3(0f, 0.73f, 0f), new Vector3(0.44f, 0.18f, 0.33f), mSkirt);
            LibraryWorld.Prim(PrimitiveType.Cylinder, "Skirt Hem", visual, new Vector3(0f, 0.57f, 0f), new Vector3(0.5f, 0.03f, 0.38f), mSkirt);
        }

        static Transform Limb(string name, Transform parent, Vector3 pivot, float length, float thickness, Material mat)
        {
            var p = new GameObject(name).transform;
            p.SetParent(parent, false);
            p.localPosition = pivot;
            LibraryWorld.Prim(PrimitiveType.Capsule, "Mesh", p, new Vector3(0f, -length * 0.5f, 0f), new Vector3(thickness, length * 0.5f, thickness), mat);
            return p;
        }

        static TextMeshPro MakeLabel(Transform parent, string text, Vector3 pos, float size, Vector2 rect)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var t = go.AddComponent<TextMeshPro>();
            t.font = UIKit.DefaultFont;
            t.text = text;
            t.enableAutoSizing = true;
            t.fontSizeMin = 0.3f;
            t.fontSizeMax = size;
            t.alignment = TextAlignmentOptions.Center;
            t.color = Color.white;
            t.outlineWidth = 0.2f;
            t.outlineColor = Color.black;
            t.rectTransform.sizeDelta = rect;
            return t;
        }

        public void SetBubble(string text)
        {
            bool on = !string.IsNullOrEmpty(text);
            bubbleBg.SetActive(on);
            bubble.gameObject.SetActive(on);
            if (on)
            {
                bubble.text = text;
                bubble.outlineWidth = 0f;
            }
        }

        // ---------- movement ----------

        public void Teleport(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);
        }

        public IEnumerator WalkTo(Vector3 target, Quaternion finalRotation)
        {
            walking = true;
            while ((transform.position - target).sqrMagnitude > 0.0025f)
            {
                Vector3 dir = target - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.0001f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 8f * Time.deltaTime);
                transform.position = Vector3.MoveTowards(transform.position, target, walkSpeed * Time.deltaTime);
                yield return null;
            }
            transform.position = target;
            walking = false;
            float t = 0f;
            Quaternion start = transform.rotation;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                transform.rotation = Quaternion.Slerp(start, finalRotation, t / 0.3f);
                yield return null;
            }
            transform.rotation = finalRotation;
        }

        // ---------- animation ----------

        void Update()
        {
            if (visual == null) return;
            float dt = Time.deltaTime;
            if (walking)
            {
                walkPhase += dt * walkSpeed * 4.2f;
                float s = Mathf.Sin(walkPhase);
                legL.localRotation = Quaternion.Euler(s * 28f, 0f, 0f);
                legR.localRotation = Quaternion.Euler(-s * 28f, 0f, 0f);
                armL.localRotation = Quaternion.Euler(-s * 24f, 0f, 4f);
                armR.localRotation = Quaternion.Euler(s * 24f, 0f, -4f);
                visual.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Cos(walkPhase)) * 0.04f, 0f);
                head.localRotation = Quaternion.Slerp(head.localRotation, Quaternion.identity, 6f * dt);
            }
            else
            {
                idleTime += dt;
                legL.localRotation = Quaternion.Slerp(legL.localRotation, Quaternion.identity, 10f * dt);
                legR.localRotation = Quaternion.Slerp(legR.localRotation, Quaternion.identity, 10f * dt);
                armL.localRotation = Quaternion.Slerp(armL.localRotation, Quaternion.Euler(0f, 0f, 5f), 10f * dt);
                armR.localRotation = Quaternion.Slerp(armR.localRotation, Quaternion.Euler(0f, 0f, -5f), 10f * dt);
                visual.localPosition = Vector3.Lerp(visual.localPosition, Vector3.zero, 10f * dt);
                float breathe = 1f + Mathf.Sin(idleTime * 2.2f) * 0.015f;
                torso.localScale = new Vector3(1f, breathe, 1f);

                // look at the player's camera, within limits
                var cam = Camera.main;
                if (cam != null)
                {
                    Vector3 local = transform.InverseTransformPoint(cam.transform.position) - head.parent.localPosition - head.localPosition;
                    float yaw = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -50f, 50f);
                    float pitch = Mathf.Clamp(-Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg, -20f, 20f);
                    head.localRotation = Quaternion.Slerp(head.localRotation, Quaternion.Euler(pitch, yaw, 0f), 4f * dt);
                }
            }
        }
    }
}

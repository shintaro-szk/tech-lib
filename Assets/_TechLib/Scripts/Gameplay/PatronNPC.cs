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
    /// A library visitor from the cast (PatronCast), built from pixel-textured blocks: a drawn face that blinks,
    /// real clothes, hair and props. It walks, waves, hops, idles in its own way, turns its head toward the
    /// player and shows a wooden name plate and a speech bubble.
    /// </summary>
    public class PatronNPC : MonoBehaviour
    {
        public float walkSpeed = 2.0f;

        // body layout (before the per-character height scale)
        const float HipY = 0.84f, LegLength = 0.8f, TorsoY = 1.16f, TorsoHeight = 0.62f, TorsoDepth = 0.26f;
        const float ArmLength = 0.6f, HeadW = 0.32f, HeadH = 0.34f, HeadD = 0.30f;

        PatronCharacter character;
        Transform visual, torso, head, armL, armR, legL, legR, labelRoot;
        TextMeshPro nameTag, bubble;
        GameObject bubbleBg;
        Renderer faceRenderer;
        Material faceOpen, faceBlink;
        bool walking, carrying;
        Quaternion carryPose = Quaternion.Euler(0f, 0f, 5f);
        float walkPhase, baseY, idleTime, nextBlink, blinkUntil, talkTime, waveTime = -1f, hopTime = -1f, nextGesture, gestureTime = -1f;
        System.Random rng;

        public Transform HandSlot { get; private set; }

        // ---------- construction ----------

        public static PatronNPC Create(Transform parent, PatronCharacter character)
        {
            var go = new GameObject("Patron " + character.Name);
            go.transform.SetParent(parent, false);
            var npc = go.AddComponent<PatronNPC>();
            npc.Build(character);

            var col = go.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 0.95f, 0f);
            col.height = 1.9f;
            col.radius = 0.35f;
            go.AddComponent<Interactable>().kind = InteractKind.Patron;
            return npc;
        }

        static Material Mat(Color c) { return LibraryWorld.MakeMat(c); }
        static Material TexMat(Texture2D t) { return LibraryWorld.MakeMat(t, Color.white, Vector2.one); }
        static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, Material m) { return LibraryWorld.Prim(PrimitiveType.Cube, name, parent, pos, size, m); }

        void Build(PatronCharacter c)
        {
            character = c;
            rng = new System.Random(c.Name.GetHashCode());
            nextBlink = 1f + (float)rng.NextDouble() * 3f;
            nextGesture = 3f + (float)rng.NextDouble() * 4f;

            var mSkin = Mat(c.Skin);
            var mHair = Mat(c.HairColor);
            var mCloth = TexMat(CharacterArt.Cloth(c.Top, c.TopColor));
            var mBottom = c.Top == TopStyle.Dress ? mCloth : Mat(c.BottomColor);
            var mProp = Mat(c.PropColor);
            var mDark = Mat(PixelArt.Hex("1c1714"));
            bool sneakers = c.Top == TopStyle.Hoodie || c.Top == TopStyle.Shirt;
            var mShoe = Mat(sneakers ? PixelArt.Hex("e6e2da") : c.Role == 0 ? PixelArt.Hex("141210") : PixelArt.Hex("3a2416"));

            visual = new GameObject("Visual").transform;
            visual.SetParent(transform, false);
            visual.localScale = Vector3.one * c.Height;

            // ----- legs -----
            float legW = c.Girl ? 0.14f : 0.155f;
            legL = new GameObject("Leg L").transform; legL.SetParent(visual, false); legL.localPosition = new Vector3(-0.1f, HipY, 0f);
            legR = new GameObject("Leg R").transform; legR.SetParent(visual, false); legR.localPosition = new Vector3(0.1f, HipY, 0f);
            foreach (var leg in new[] { legL, legR })
            {
                switch (c.Bottom)
                {
                    case BottomStyle.Pants:
                        Box("Pants", leg, new Vector3(0f, -LegLength * 0.5f, 0f), new Vector3(legW, LegLength, 0.17f), mBottom);
                        break;
                    case BottomStyle.Shorts:
                        Box("Shorts", leg, new Vector3(0f, -0.19f, 0f), new Vector3(legW + 0.02f, 0.38f, 0.19f), mBottom);
                        Box("Shin", leg, new Vector3(0f, -0.58f, 0f), new Vector3(legW - 0.03f, 0.42f, 0.13f), mSkin);
                        break;
                    default:
                        // skirts: bare legs (students wear white socks)
                        Box("Leg", leg, new Vector3(0f, -LegLength * 0.5f, 0f), new Vector3(legW - 0.02f, LegLength, 0.14f), mSkin);
                        if (c.Role == 0) Box("Sock", leg, new Vector3(0f, -0.66f, 0f), new Vector3(legW - 0.01f, 0.2f, 0.15f), Mat(PixelArt.Hex("eeeae2")));
                        break;
                }
                Box("Shoe", leg, new Vector3(0f, -LegLength + 0.04f, 0.04f), new Vector3(legW + 0.01f, 0.08f, 0.26f), mShoe);
            }

            // ----- torso -----
            float w = c.Girl ? 0.40f : 0.46f;
            torso = new GameObject("Torso").transform;
            torso.SetParent(visual, false);
            torso.localPosition = new Vector3(0f, TorsoY, 0f);
            Box("Body", torso, Vector3.zero, new Vector3(w, TorsoHeight, TorsoDepth), mCloth);
            var front = LibraryWorld.Prim(PrimitiveType.Quad, "Top Front", torso, new Vector3(0f, 0f, TorsoDepth * 0.5f + 0.002f), new Vector3(w, TorsoHeight, 1f), TexMat(CharacterArt.TopFront(c)));
            front.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            float fz = TorsoDepth * 0.5f + 0.006f;   // just in front of the shirt

            if (c.Bottom == BottomStyle.Skirt || c.Bottom == BottomStyle.LongSkirt)
            {
                float len = c.Bottom == BottomStyle.Skirt ? 0.34f : 0.62f;
                float top = HipY + 0.04f;
                Box("Skirt", visual, new Vector3(0f, top - len * 0.5f, 0f), new Vector3(w - 0.02f, len, TorsoDepth + 0.02f), mBottom);
                Box("Skirt Hem", visual, new Vector3(0f, top - len + 0.04f, 0f), new Vector3(w + 0.04f, 0.08f, TorsoDepth + 0.06f), mBottom);
            }
            else if (c.Top != TopStyle.Dress)
            {
                Box("Belt", torso, new Vector3(0f, -TorsoHeight * 0.5f + 0.02f, 0f), new Vector3(w + 0.004f, 0.04f, TorsoDepth + 0.004f), Mat(Color.Lerp(c.BottomColor, Color.black, 0.45f)));
            }

            // ----- arms -----
            float shoulder = w * 0.5f + 0.06f;
            armL = MakeArm("Arm L", new Vector3(-shoulder, 0.27f, 0f), c, mCloth, mSkin);
            armR = MakeArm("Arm R", new Vector3(shoulder, 0.27f, 0f), c, mCloth, mSkin);
            HandSlot = new GameObject("Hand Slot").transform;
            HandSlot.SetParent(armR, false);
            HandSlot.localPosition = new Vector3(0.02f, -0.6f, 0.1f);
            HandSlot.localRotation = Quaternion.Euler(0f, 90f, 0f);

            // ----- head -----
            Box("Neck", torso, new Vector3(0f, TorsoHeight * 0.5f + 0.03f, 0f), new Vector3(0.12f, 0.08f, 0.12f), mSkin);
            head = new GameObject("Head").transform;
            head.SetParent(torso, false);
            head.localPosition = new Vector3(0f, TorsoHeight * 0.5f + 0.05f, 0f);
            Box("Skull", head, new Vector3(0f, HeadH * 0.5f + 0.02f, 0f), new Vector3(HeadW, HeadH, HeadD), mSkin);
            Box("Ear L", head, new Vector3(-HeadW * 0.5f - 0.012f, 0.17f, 0f), new Vector3(0.025f, 0.07f, 0.05f), mSkin);
            Box("Ear R", head, new Vector3(HeadW * 0.5f + 0.012f, 0.17f, 0f), new Vector3(0.025f, 0.07f, 0.05f), mSkin);
            var face = LibraryWorld.Prim(PrimitiveType.Quad, "Face", head, new Vector3(0f, HeadH * 0.5f + 0.02f, HeadD * 0.5f + 0.002f), new Vector3(HeadW, HeadH, 1f), null);
            face.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            faceOpen = TexMat(CharacterArt.Face(c, false));
            faceBlink = TexMat(CharacterArt.Face(c, true));
            faceRenderer = face.GetComponent<Renderer>();
            faceRenderer.sharedMaterial = faceOpen;

            BuildHair(c, mHair, mProp);
            BuildProps(c, w, fz, mProp, mDark);

            // ----- name plate and speech bubble -----
            labelRoot = new GameObject("Labels").transform;
            labelRoot.SetParent(transform, false);
            labelRoot.localPosition = new Vector3(0f, (TorsoY + TorsoHeight * 0.5f + 0.05f + HeadH + 0.1f) * c.Height + 0.3f, 0f);
            labelRoot.gameObject.AddComponent<Billboard>();

            Plate(labelRoot, Vector3.zero, new Vector2(1.1f, 0.32f));
            nameTag = MakeLabel(labelRoot, c.Name + "\n<size=70%><color=#f2c86a>" + c.Title + "</color></size>", new Vector3(0f, 0f, -0.01f), 1.0f, new Vector2(1.02f, 0.28f));
            nameTag.color = PixelArt.Cream;
            nameTag.lineSpacing = -18f;

            bubbleBg = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(bubbleBg.GetComponent<Collider>());
            bubbleBg.name = "Bubble";
            bubbleBg.transform.SetParent(labelRoot, false);
            // speech bubble beside the head (comic style), so it never hides behind the Dialogue panel at the top
            var bubblePos = new Vector3(0.95f, -0.45f, 0f);
            bubbleBg.transform.localPosition = bubblePos + new Vector3(0f, 0f, 0.01f);
            bubbleBg.transform.localScale = new Vector3(1.2f, 0.42f, 1f);
            bubbleBg.GetComponent<Renderer>().sharedMaterial = Mat(new Color(0.12f, 0.16f, 0.26f));
            bubble = MakeLabel(labelRoot, "", bubblePos, 1.8f, new Vector2(1.12f, 0.36f));
            bubble.color = Color.white;
            SetBubble(null);
        }

        Transform MakeArm(string name, Vector3 pivot, PatronCharacter c, Material mCloth, Material mSkin)
        {
            var p = new GameObject(name).transform;
            p.SetParent(torso, false);
            p.localPosition = pivot;
            float t = c.Girl ? 0.11f : 0.12f;
            if (c.LongSleeves)
            {
                Box("Sleeve", p, new Vector3(0f, -0.27f, 0f), new Vector3(t + 0.01f, 0.54f, t + 0.02f), mCloth);
            }
            else
            {
                Box("Sleeve", p, new Vector3(0f, -0.11f, 0f), new Vector3(t + 0.025f, 0.24f, t + 0.035f), mCloth);
                Box("Forearm", p, new Vector3(0f, -0.38f, 0f), new Vector3(t - 0.01f, 0.32f, t - 0.005f), mSkin);
            }
            Box("Hand", p, new Vector3(0f, -ArmLength + 0.02f, 0f), new Vector3(t, 0.1f, t + 0.01f), mSkin);
            return p;
        }

        // ---------- hair ----------

        void BuildHair(PatronCharacter c, Material mHair, Material mProp)
        {
            float top = HeadH + 0.02f;   // top of the skull, in head space
            float zf = HeadD * 0.5f;
            if (c.Hair == HairStyle.Cap)
            {
                Box("Cap", head, new Vector3(0f, top + 0.03f, -0.005f), new Vector3(HeadW + 0.03f, 0.09f, HeadD + 0.03f), mProp);
                Box("Cap Brim", head, new Vector3(0f, top - 0.005f, zf + 0.07f), new Vector3(HeadW - 0.02f, 0.025f, 0.15f), mProp);
                Box("Cap Button", head, new Vector3(0f, top + 0.08f, 0f), new Vector3(0.04f, 0.02f, 0.04f), Mat(Color.Lerp(c.PropColor, Color.white, 0.4f)));
                Box("Hair Back", head, new Vector3(0f, top - 0.12f, -zf - 0.015f), new Vector3(HeadW + 0.01f, 0.13f, 0.03f), mHair);
                Box("Sideburn L", head, new Vector3(-HeadW * 0.5f - 0.01f, top - 0.09f, 0.02f), new Vector3(0.02f, 0.09f, 0.08f), mHair);
                Box("Sideburn R", head, new Vector3(HeadW * 0.5f + 0.01f, top - 0.09f, 0.02f), new Vector3(0.02f, 0.09f, 0.08f), mHair);
                return;
            }

            bool fade = c.Hair == HairStyle.Fade;
            // base: crown, back, sides and fringe
            Box("Hair Top", head, new Vector3(0f, top + (fade ? 0.015f : 0.025f), -0.005f), new Vector3(HeadW + 0.02f, fade ? 0.03f : 0.05f, HeadD + 0.02f), mHair);
            Box("Hair Back", head, new Vector3(0f, top - (fade ? 0.06f : 0.1f), -zf - 0.015f), new Vector3(HeadW + 0.02f, fade ? 0.12f : 0.22f, 0.03f), mHair);
            float sideH = fade ? 0.07f : 0.14f;
            Box("Hair Side L", head, new Vector3(-HeadW * 0.5f - 0.01f, top - sideH * 0.5f, -0.02f), new Vector3(0.025f, sideH, HeadD - 0.02f), mHair);
            Box("Hair Side R", head, new Vector3(HeadW * 0.5f + 0.01f, top - sideH * 0.5f, -0.02f), new Vector3(0.025f, sideH, HeadD - 0.02f), mHair);

            switch (c.Hair)
            {
                case HairStyle.Spiky:
                    Box("Fringe", head, new Vector3(0f, top - 0.02f, zf + 0.012f), new Vector3(HeadW + 0.02f, 0.05f, 0.025f), mHair);
                    for (int i = 0; i < 5; i++)
                    {
                        var s = Box("Spike", head, new Vector3(-0.12f + i * 0.06f, top + 0.07f, 0.04f - (i % 2) * 0.08f), Vector3.one * 0.075f, mHair);
                        s.transform.localRotation = Quaternion.Euler(30f + i * 7f, i * 23f, 40f + i * 11f);
                    }
                    var f1 = Box("Spike Front", head, new Vector3(0.05f, top + 0.01f, zf + 0.03f), Vector3.one * 0.06f, mHair);
                    f1.transform.localRotation = Quaternion.Euler(45f, 0f, 30f);
                    break;
                case HairStyle.Fade:
                    Box("Fringe", head, new Vector3(0f, top - 0.005f, zf + 0.008f), new Vector3(HeadW + 0.01f, 0.025f, 0.02f), mHair);
                    break;
                case HairStyle.SidePart:
                    Box("Hair Top", head, new Vector3(0.02f, top + 0.06f, 0f), new Vector3(HeadW - 0.02f, 0.04f, HeadD - 0.02f), mHair);
                    var sweep = Box("Fringe Sweep", head, new Vector3(-0.04f, top - 0.005f, zf + 0.014f), new Vector3(HeadW - 0.06f, 0.06f, 0.03f), mHair);
                    sweep.transform.localRotation = Quaternion.Euler(0f, 0f, 8f);
                    break;
                case HairStyle.Messy:
                    Box("Fringe", head, new Vector3(0f, top - 0.025f, zf + 0.012f), new Vector3(HeadW + 0.02f, 0.06f, 0.025f), mHair);
                    for (int i = 0; i < 6; i++)
                    {
                        float a = i * 1.7f;
                        var t = Box("Tuft", head, new Vector3(Mathf.Sin(a) * 0.11f, top + 0.05f + (i % 3) * 0.012f, Mathf.Cos(a) * 0.1f), new Vector3(0.09f, 0.06f, 0.09f), mHair);
                        t.transform.localRotation = Quaternion.Euler(i * 13f, i * 37f, i * 19f);
                    }
                    var lock1 = Box("Front Lock", head, new Vector3(0.07f, top - 0.06f, zf + 0.018f), new Vector3(0.05f, 0.08f, 0.02f), mHair);
                    lock1.transform.localRotation = Quaternion.Euler(0f, 0f, -15f);
                    break;
                case HairStyle.Bob:
                    Box("Bangs", head, new Vector3(0f, top - 0.04f, zf + 0.014f), new Vector3(HeadW + 0.03f, 0.08f, 0.03f), mHair);
                    Box("Bob L", head, new Vector3(-HeadW * 0.5f - 0.02f, top - 0.16f, 0f), new Vector3(0.045f, 0.3f, HeadD + 0.02f), mHair);
                    Box("Bob R", head, new Vector3(HeadW * 0.5f + 0.02f, top - 0.16f, 0f), new Vector3(0.045f, 0.3f, HeadD + 0.02f), mHair);
                    Box("Bob Back", head, new Vector3(0f, top - 0.16f, -zf - 0.025f), new Vector3(HeadW + 0.06f, 0.32f, 0.05f), mHair);
                    break;
                case HairStyle.Long:
                case HairStyle.Wavy:
                {
                    bool wavy = c.Hair == HairStyle.Wavy;
                    float len = wavy ? 0.46f : 0.66f;
                    Box("Fringe", head, new Vector3(0.03f, top - 0.03f, zf + 0.012f), new Vector3(HeadW - 0.02f, 0.06f, 0.025f), mHair);
                    Box("Hair Long", head, new Vector3(0f, top + 0.02f - len * 0.5f, -zf - 0.025f), new Vector3(HeadW + 0.06f, len, 0.06f), mHair);
                    Box("Lock L", head, new Vector3(-HeadW * 0.5f - 0.025f, top - 0.2f, 0.03f), new Vector3(0.045f, 0.4f, 0.16f), mHair);
                    Box("Lock R", head, new Vector3(HeadW * 0.5f + 0.025f, top - 0.2f, 0.03f), new Vector3(0.045f, 0.4f, 0.16f), mHair);
                    if (wavy)
                        for (int i = 0; i < 3; i++)
                            Box("Wave", head, new Vector3(-0.12f + i * 0.12f, top - len + 0.04f, -zf - 0.05f), new Vector3(0.1f, 0.08f, 0.05f), mHair);
                    break;
                }
                case HairStyle.Ponytail:
                {
                    Box("Fringe", head, new Vector3(0f, top - 0.025f, zf + 0.012f), new Vector3(HeadW + 0.02f, 0.05f, 0.025f), mHair);
                    Box("Hair Tie", head, new Vector3(0f, top - 0.06f, -zf - 0.04f), Vector3.one * 0.07f, Mat(c.PropColor));
                    var tail = Box("Ponytail", head, new Vector3(0f, top - 0.24f, -zf - 0.07f), new Vector3(0.09f, 0.32f, 0.07f), mHair);
                    tail.transform.localRotation = Quaternion.Euler(-12f, 0f, 0f);
                    break;
                }
                case HairStyle.TwinBuns:
                    Box("Bangs", head, new Vector3(0f, top - 0.035f, zf + 0.012f), new Vector3(HeadW + 0.02f, 0.07f, 0.025f), mHair);
                    Box("Bun L", head, new Vector3(-0.13f, top + 0.06f, -0.04f), Vector3.one * 0.12f, mHair);
                    Box("Bun R", head, new Vector3(0.13f, top + 0.06f, -0.04f), Vector3.one * 0.12f, mHair);
                    break;
                case HairStyle.Bun:
                    Box("Fringe", head, new Vector3(0f, top - 0.015f, zf + 0.01f), new Vector3(HeadW + 0.02f, 0.035f, 0.02f), mHair);
                    Box("Bun", head, new Vector3(0f, top - 0.02f, -zf - 0.07f), Vector3.one * 0.14f, mHair);
                    break;
            }

            if (c.Has(Prop.HairClip))
                Box("Hair Clip", head, new Vector3(0.11f, top + 0.005f, zf + 0.02f), new Vector3(0.07f, 0.035f, 0.03f), Mat(PixelArt.Hex("ff7fa8")));
        }

        // ---------- props ----------

        void BuildProps(PatronCharacter c, float w, float fz, Material mProp, Material mDark)
        {
            var mPropDark = Mat(Color.Lerp(c.PropColor, Color.black, 0.4f));
            var mWhite = Mat(PixelArt.Hex("eeeae2"));

            if (c.Has(Prop.Backpack))
            {
                Box("Backpack", torso, new Vector3(0f, 0.0f, -TorsoDepth * 0.5f - 0.08f), new Vector3(w * 0.82f, 0.46f, 0.16f), mProp);
                Box("Backpack Pocket", torso, new Vector3(0f, -0.1f, -TorsoDepth * 0.5f - 0.17f), new Vector3(w * 0.6f, 0.18f, 0.04f), mPropDark);
                Box("Strap L", torso, new Vector3(-w * 0.27f, 0.08f, fz), new Vector3(0.045f, 0.42f, 0.012f), mPropDark);
                Box("Strap R", torso, new Vector3(w * 0.27f, 0.08f, fz), new Vector3(0.045f, 0.42f, 0.012f), mPropDark);
            }

            if (c.Has(Prop.IdLace))
            {
                var lace = Mat(c.Role == 3 ? PixelArt.Hex("2a7fd6") : PixelArt.Hex("8e2418"));
                var l1 = Box("Lace L", torso, new Vector3(-0.045f, 0.16f, fz + 0.004f), new Vector3(0.02f, 0.26f, 0.006f), lace);
                l1.transform.localRotation = Quaternion.Euler(0f, 0f, -14f);
                var l2 = Box("Lace R", torso, new Vector3(0.045f, 0.16f, fz + 0.004f), new Vector3(0.02f, 0.26f, 0.006f), lace);
                l2.transform.localRotation = Quaternion.Euler(0f, 0f, 14f);
                Box("ID Card", torso, new Vector3(0f, -0.02f, fz + 0.008f), new Vector3(0.09f, 0.12f, 0.008f), mWhite);
                Box("ID Band", torso, new Vector3(0f, 0.025f, fz + 0.013f), new Vector3(0.09f, 0.03f, 0.004f), lace);
            }

            if (c.Has(Prop.Earphones))
            {
                Box("Earbud L", head, new Vector3(-HeadW * 0.5f - 0.03f, 0.15f, 0.02f), Vector3.one * 0.03f, mWhite);
                Box("Earbud R", head, new Vector3(HeadW * 0.5f + 0.03f, 0.15f, 0.02f), Vector3.one * 0.03f, mWhite);
                Box("Cord", torso, new Vector3(0.1f, 0.12f, fz + 0.002f), new Vector3(0.01f, 0.36f, 0.004f), mWhite);
            }

            if (c.Has(Prop.Headset))
            {
                float top = HeadH + 0.02f;
                Box("Headband", head, new Vector3(0f, top + 0.065f, 0f), new Vector3(HeadW + 0.06f, 0.03f, 0.05f), mDark);
                Box("Band L", head, new Vector3(-HeadW * 0.5f - 0.04f, top - 0.04f, 0f), new Vector3(0.025f, 0.2f, 0.04f), mDark);
                Box("Band R", head, new Vector3(HeadW * 0.5f + 0.04f, top - 0.04f, 0f), new Vector3(0.025f, 0.2f, 0.04f), mDark);
                Box("Cup L", head, new Vector3(-HeadW * 0.5f - 0.045f, 0.16f, 0f), new Vector3(0.05f, 0.12f, 0.12f), mProp);
                Box("Cup R", head, new Vector3(HeadW * 0.5f + 0.045f, 0.16f, 0f), new Vector3(0.05f, 0.12f, 0.12f), mProp);
                Box("Mic", head, new Vector3(-HeadW * 0.5f - 0.02f, 0.08f, 0.1f), new Vector3(0.02f, 0.02f, 0.14f), mDark);
            }

            if (c.Has(Prop.NeckHeadset))
            {
                float y = TorsoHeight * 0.5f + 0.04f;
                Box("Neck Band", torso, new Vector3(0f, y, -0.09f), new Vector3(0.26f, 0.03f, 0.04f), mProp);
                Box("Neck Cup L", torso, new Vector3(-0.12f, y - 0.03f, 0.05f), new Vector3(0.06f, 0.1f, 0.1f), mProp);
                Box("Neck Cup R", torso, new Vector3(0.12f, y - 0.03f, 0.05f), new Vector3(0.06f, 0.1f, 0.1f), mProp);
            }

            if (c.Has(Prop.Shawl))
            {
                Box("Shawl", torso, new Vector3(0f, TorsoHeight * 0.5f - 0.07f, 0f), new Vector3(w + 0.06f, 0.16f, TorsoDepth + 0.05f), mProp);
                Box("Shawl Tip L", torso, new Vector3(-0.1f, 0.08f, fz + 0.015f), new Vector3(0.11f, 0.24f, 0.02f), mProp);
                Box("Shawl Tip R", torso, new Vector3(0.1f, 0.08f, fz + 0.015f), new Vector3(0.11f, 0.24f, 0.02f), mProp);
            }

            if (c.Has(Prop.Tote))
            {
                // cross-body bag: strap from the right shoulder to a bag on the left hip
                var strap = Box("Bag Strap", torso, new Vector3(0f, 0.0f, fz + 0.003f), new Vector3(0.03f, 0.78f, 0.006f), mPropDark);
                strap.transform.localRotation = Quaternion.Euler(0f, 0f, -38f);
                Box("Bag", torso, new Vector3(-w * 0.3f, -0.36f, fz + 0.04f), new Vector3(0.22f, 0.2f, 0.07f), mProp);
                Box("Bag Flap", torso, new Vector3(-w * 0.3f, -0.29f, fz + 0.078f), new Vector3(0.22f, 0.07f, 0.01f), mPropDark);
            }

            // things carried in the left hand: the arm is held forward a little, and the item stays upright
            if (c.Has(Prop.Laptop))
            {
                Carry(new Vector3(-50f, 0f, -12f));
                var lap = Box("Laptop", armL, new Vector3(0.04f, -0.5f, 0.12f), new Vector3(0.32f, 0.23f, 0.03f), Mat(PixelArt.Hex("9aa0a8")));
                lap.transform.localRotation = Quaternion.Euler(50f, 0f, 12f);
                Box("Laptop Logo", lap.transform, new Vector3(0f, 0.05f, 0.55f), new Vector3(0.12f, 0.16f, 0.1f), mWhite);
            }
            else if (c.Has(Prop.Folder))
            {
                Carry(new Vector3(-45f, 0f, -10f));
                var folder = Box("Folder", armL, new Vector3(0.04f, -0.5f, 0.11f), new Vector3(0.24f, 0.3f, 0.03f), mProp);
                folder.transform.localRotation = Quaternion.Euler(45f, 0f, 10f);
                Box("Papers", folder.transform, new Vector3(0f, 0.53f, 0f), new Vector3(0.85f, 0.1f, 0.7f), mWhite);
            }
            else if (c.Has(Prop.Tumbler))
            {
                Carry(new Vector3(-40f, 0f, -8f));
                var cup = LibraryWorld.Prim(PrimitiveType.Cylinder, "Tumbler", armL, new Vector3(0f, -0.62f, 0.06f), new Vector3(0.075f, 0.09f, 0.075f), mProp);
                cup.transform.localRotation = Quaternion.Euler(40f, 0f, 8f);
                LibraryWorld.Prim(PrimitiveType.Cylinder, "Lid", cup.transform, new Vector3(0f, 1.05f, 0f), new Vector3(1.05f, 0.12f, 1.05f), mDark);
            }

            if (c.Has(Prop.Cane))
            {
                carrying = true;
                var cane = LibraryWorld.Prim(PrimitiveType.Cylinder, "Cane", armL, new Vector3(0f, -ArmLength - 0.38f, 0.07f), new Vector3(0.035f, 0.42f, 0.035f), Mat(PixelArt.Hex("4a2a12")));
                Box("Cane Handle", armL, new Vector3(0f, -ArmLength + 0.02f, 0.11f), new Vector3(0.035f, 0.035f, 0.12f), Mat(PixelArt.Hex("4a2a12")));
                cane.name = "Cane";
            }
        }

        void Carry(Vector3 pose)
        {
            carrying = true;
            carryPose = Quaternion.Euler(pose);
        }

        static void Plate(Transform parent, Vector3 pos, Vector2 size)
        {
            var rim = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(rim.GetComponent<Collider>());
            rim.name = "Name Plate Rim";
            rim.transform.SetParent(parent, false);
            rim.transform.localPosition = pos + new Vector3(0f, 0f, 0.02f);
            rim.transform.localScale = new Vector3(size.x + 0.04f, size.y + 0.04f, 1f);
            rim.GetComponent<Renderer>().sharedMaterial = Mat(PixelArt.WoodRim);
            var plate = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(plate.GetComponent<Collider>());
            plate.name = "Name Plate";
            plate.transform.SetParent(parent, false);
            plate.transform.localPosition = pos + new Vector3(0f, 0f, 0.01f);
            plate.transform.localScale = new Vector3(size.x, size.y, 1f);
            plate.GetComponent<Renderer>().sharedMaterial = Mat(PixelArt.WoodDeep);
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
            // one shared outline material: setting outlineWidth on each label made a material copy per patron
            // that was never freed, so the material count grew all session long
            t.fontSharedMaterial = OutlineMaterial();
            t.rectTransform.sizeDelta = rect;
            return t;
        }

        static Material outlineMaterial;

        static Material OutlineMaterial()
        {
            if (outlineMaterial != null) return outlineMaterial;
            outlineMaterial = new Material(UIKit.DefaultFont.material) { name = "TechLib Label Outline" };
            outlineMaterial.EnableKeyword("OUTLINE_ON");
            outlineMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.2f);
            outlineMaterial.SetColor(ShaderUtilities.ID_OutlineColor, Color.black);
            return outlineMaterial;
        }

        public void SetBubble(string text)
        {
            bool on = !string.IsNullOrEmpty(text);
            bubbleBg.SetActive(on);
            bubble.gameObject.SetActive(on);
            if (on)
            {
                bubble.text = text;
                bubble.fontSharedMaterial = UIKit.DefaultFont.material;   // no outline, and no material copy
                talkTime = 1.2f;
            }
        }

        /// <summary>Raises the right hand and waves (arrival).</summary>
        public void Wave() { waveTime = 0f; }

        /// <summary>A small happy hop (thanks).</summary>
        public void Hop() { hopTime = 0f; }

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
            idleTime += dt;

            // blink
            if (idleTime >= nextBlink)
            {
                faceRenderer.sharedMaterial = faceBlink;
                blinkUntil = idleTime + 0.12f;
                nextBlink = idleTime + 2f + (float)rng.NextDouble() * 3f;
            }
            else if (blinkUntil > 0f && idleTime >= blinkUntil)
            {
                faceRenderer.sharedMaterial = faceOpen;
                blinkUntil = 0f;
            }

            float lift = 0f;
            if (hopTime >= 0f)
            {
                hopTime += dt;
                lift = Mathf.Sin(Mathf.Clamp01(hopTime / 0.45f) * Mathf.PI) * 0.12f;
                if (hopTime > 0.45f) hopTime = -1f;
            }

            if (walking)
            {
                walkPhase += dt * walkSpeed * 4.2f;
                float s = Mathf.Sin(walkPhase);
                legL.localRotation = Quaternion.Euler(s * 28f, 0f, 0f);
                legR.localRotation = Quaternion.Euler(-s * 28f, 0f, 0f);
                armL.localRotation = carrying ? carryPose * Quaternion.Euler(-s * 6f, 0f, 0f) : Quaternion.Euler(-s * 24f, 0f, 4f);
                armR.localRotation = waveTime >= 0f ? WavePose(dt) : Quaternion.Euler(s * 24f, 0f, -4f);
                baseY = Mathf.Abs(Mathf.Cos(walkPhase)) * 0.04f;
                visual.localPosition = new Vector3(0f, baseY + lift, 0f);
                head.localRotation = Quaternion.Slerp(head.localRotation, Quaternion.identity, 6f * dt);
                return;
            }

            legL.localRotation = Quaternion.Slerp(legL.localRotation, Quaternion.identity, 10f * dt);
            legR.localRotation = Quaternion.Slerp(legR.localRotation, Quaternion.identity, 10f * dt);

            // role idle: students bounce, teachers tilt the head, IT people check the time, visitors look around
            float bounce = 0f, roll = 0f, yawWander = 0f;
            Quaternion armLTarget = carrying ? carryPose : Quaternion.Euler(0f, 0f, 5f);
            switch (character.Role)
            {
                case 0: bounce = Mathf.Abs(Mathf.Sin(idleTime * 2.6f)) * 0.014f; break;
                case 2: roll = Mathf.Sin(idleTime * 0.7f) * 5f; break;
                case 1: yawWander = Mathf.Sin(idleTime * 0.45f) * 14f; break;
                case 3:
                    if (gestureTime < 0f && idleTime > nextGesture && !carrying) gestureTime = 0f;
                    if (gestureTime >= 0f)
                    {
                        gestureTime += dt;
                        armLTarget = Quaternion.Euler(-80f, 0f, -35f);
                        if (gestureTime > 1.3f) { gestureTime = -1f; nextGesture = idleTime + 6f + (float)rng.NextDouble() * 4f; }
                    }
                    break;
            }

            armL.localRotation = Quaternion.Slerp(armL.localRotation, armLTarget, 10f * dt);
            armR.localRotation = waveTime >= 0f ? WavePose(dt) : Quaternion.Slerp(armR.localRotation, Quaternion.Euler(0f, 0f, -5f), 10f * dt);
            baseY = Mathf.Lerp(baseY, bounce, 10f * dt);
            visual.localPosition = new Vector3(0f, baseY + lift, 0f);
            float breathe = 1f + Mathf.Sin(idleTime * 2.2f) * 0.012f;
            torso.localScale = new Vector3(1f, breathe, 1f);

            // look at the player's camera, within limits; nod while talking
            float nod = 0f;
            if (talkTime > 0f) { talkTime -= dt; nod = Mathf.Sin(talkTime * 14f) * 4f; }
            var cam = Camera.main;
            if (cam != null)
            {
                Vector3 local = transform.InverseTransformPoint(cam.transform.position) - (head.parent.localPosition + head.localPosition) * character.Height;
                float yaw = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg + yawWander, -50f, 50f);
                float pitch = Mathf.Clamp(-Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg, -20f, 20f) + nod;
                if (gestureTime >= 0f) pitch = 18f;   // looking at the watch
                head.localRotation = Quaternion.Slerp(head.localRotation, Quaternion.Euler(pitch, yaw, roll), 4f * dt);
            }
        }

        Quaternion WavePose(float dt)
        {
            waveTime += dt;
            if (waveTime > 1.4f) { waveTime = -1f; return armR.localRotation; }
            float up = Mathf.Clamp01(waveTime / 0.2f) * Mathf.Clamp01((1.4f - waveTime) / 0.2f);
            return Quaternion.Euler(0f, 0f, Mathf.Lerp(-5f, 150f + Mathf.Sin(waveTime * 14f) * 18f, up));
        }
    }
}

using TMPro;
using UnityEngine;

namespace TechLib
{
    /// <summary>The shop noticeboard and the visuals of every purchasable library upgrade.</summary>
    public partial class LibraryWorld
    {
        readonly System.Collections.Generic.List<Material> wallMaterials = new System.Collections.Generic.List<Material>();
        Color defaultWallColor = Color.white;
        Renderer rugRenderer, lampBase, lampShade, terminalScreen;
        Light deskLamp;
        TextMeshPro terminalText;
        Transform upgradeRoot;
        readonly System.Collections.Generic.List<Mesh> upgradeBatches = new System.Collections.Generic.List<Mesh>();


        void BuildShopBoard()
        {
            var board = new GameObject("Shop Board").transform;
            board.SetParent(root, false);
            board.localPosition = new Vector3(6.1f, 1.65f, -6.92f);
            board.localRotation = Quaternion.Euler(0f, 180f, 0f);   // readable side (local -z) faces the room

            var frame = BoxTex("Frame", board, new Vector3(0f, 0f, 0.02f), new Vector3(1.5f, 1.2f, 0.06f), PixelArt.WoodPanel, Color.white, Vector2.one, true);
            frame.AddComponent<ShopBoard>();
            Box("Cork", board, new Vector3(0f, 0f, -0.015f), new Vector3(1.32f, 1.02f, 0.01f), new Color(0.72f, 0.5f, 0.3f), false);
            var header = Box("Header", board, new Vector3(0f, 0.42f, -0.025f), new Vector3(1.2f, 0.22f, 0.01f), Color.white, false);
            header.GetComponent<Renderer>().sharedMaterial = MakeEmissive(PixelArt.Gold, 0.4f);
            // lantern hanging beside the board
            Box("Lantern Body", board, new Vector3(0.88f, 0.35f, -0.08f), new Vector3(0.12f, 0.16f, 0.12f), PixelArt.WoodDeep, false);
            Prim(PrimitiveType.Cube, "Lantern Glow", board, new Vector3(0.88f, 0.35f, -0.08f), new Vector3(0.09f, 0.12f, 0.13f), MakeEmissive(PixelArt.Glow, 3f));
            Text3D(board, "LIBRARY SHOP", new Vector3(0f, 0.42f, -0.035f), Quaternion.identity, new Vector2(1.1f, 0.2f), 1.2f, new Color(0.2f, 0.12f, 0.05f)).fontStyle = FontStyles.Bold;
            // pinned notes
            Box("Note", board, new Vector3(-0.35f, 0.02f, -0.025f), new Vector3(0.45f, 0.4f, 0.01f), new Color(0.98f, 0.95f, 0.75f), false).transform.localRotation = Quaternion.Euler(0f, 0f, 4f);
            Box("Note", board, new Vector3(0.33f, -0.05f, -0.025f), new Vector3(0.45f, 0.45f, 0.01f), new Color(0.8f, 0.92f, 0.98f), false).transform.localRotation = Quaternion.Euler(0f, 0f, -3f);
            Text3D(board, "Spend your\ncoins here", new Vector3(-0.35f, 0.02f, -0.035f), Quaternion.Euler(0f, 0f, 4f), new Vector2(0.4f, 0.35f), 0.6f, new Color(0.2f, 0.15f, 0.1f));
            Text3D(board, "New: a cat,\nfish and a\nfireplace", new Vector3(0.33f, -0.05f, -0.035f), Quaternion.Euler(0f, 0f, -3f), new Vector2(0.4f, 0.4f), 0.6f, new Color(0.1f, 0.2f, 0.35f));
            Text3D(board, "<size=70%>[E] browse</size>", new Vector3(0f, -0.43f, -0.035f), Quaternion.identity, new Vector2(1f, 0.15f), 0.8f, new Color(0.2f, 0.12f, 0.05f));
        }

        /// <summary>Rebuilds every upgrade's visuals from the save data. Safe to call repeatedly.</summary>
        public void ApplyUpgrades(SaveData d)
        {
            if (upgradeRoot != null) Object.Destroy(upgradeRoot.gameObject);
            // the merged meshes of the old upgrades are not freed with their objects
            foreach (var mesh in upgradeBatches) if (mesh != null) Object.Destroy(mesh);
            upgradeBatches.Clear();
            upgradeRoot = new GameObject("Upgrades").transform;
            upgradeRoot.SetParent(root, false);
            var owned = d.ownedUpgrades;

            // wall theme: a tint over the plaster pixel texture. "as" gives null when the id is not a ThemeUpgrade.
            Color wall = defaultWallColor;
            var theme = Upgrades.Find(d.activeTheme) as ThemeUpgrade;
            if (theme != null) wall = theme.WallColor;
            foreach (var wm in wallMaterials) if (wm != null) wm.color = wall;

            // rug
            bool fancyRug = owned.Contains(Upgrades.FancyRug);
            if (rugRenderer != null) rugRenderer.material.color = fancyRug ? new Color(0.45f, 0.62f, 1.4f) : Color.white;
            if (fancyRug)
            {
                for (int i = 0; i < 4; i++)
                {
                    var diamond = Box("Rug Diamond", upgradeRoot, new Vector3(0f, 0.016f, 1.9f + i * 1.15f), new Vector3(0.6f, 0.004f, 0.6f), new Color(0.9f, 0.75f, 0.35f), false);
                    diamond.transform.localRotation = Quaternion.Euler(0f, 45f, 0f);
                }
                Box("Rug Stripe", upgradeRoot, new Vector3(-1.5f, 0.016f, 3.6f), new Vector3(0.08f, 0.004f, 4.6f), new Color(0.9f, 0.75f, 0.35f), false);
                Box("Rug Stripe", upgradeRoot, new Vector3(1.5f, 0.016f, 3.6f), new Vector3(0.08f, 0.004f, 4.6f), new Color(0.9f, 0.75f, 0.35f), false);
            }

            // desk lamp
            bool golden = owned.Contains(Upgrades.GoldenLamp);
            if (lampBase != null) lampBase.material.color = golden ? new Color(0.95f, 0.75f, 0.25f) : new Color(0.12f, 0.3f, 0.2f);
            if (lampShade != null)
            {
                var m = lampShade.material;
                Color glow = golden ? new Color(1f, 0.78f, 0.35f) : new Color(1f, 0.85f, 0.5f);
                m.color = glow;
                m.SetColor("_EmissionColor", glow * (golden ? 3f : 2.2f));
            }
            if (deskLamp != null)
            {
                deskLamp.intensity = golden ? 2.6f : 1.5f;
                deskLamp.range = golden ? 3.5f : 2.5f;
            }

            // catalog terminal
            bool pro = owned.Contains(Upgrades.CatalogPro);
            if (terminalScreen != null)
            {
                Color c = pro ? new Color(0.1f, 0.55f, 0.25f) : new Color(0.1f, 0.45f, 0.55f);
                terminalScreen.material.color = c;
                terminalScreen.material.SetColor("_EmissionColor", c * 1.2f);
            }
            if (terminalText != null)
                terminalText.text = pro ? "CATALOG\n<color=#9fffb0>PRO</color>\n<size=60%>[E] search</size>" : "LIBRARY\nCATALOG\n<size=60%>[E] search</size>";

            if (owned.Contains(Upgrades.DeskPlants))
            {
                BuildMiniPlant(new Vector3(-1.6f, 1.05f, 0.3f));
                BuildMiniPlant(new Vector3(1.66f, 1.05f, -0.02f));
            }
            if (owned.Contains(Upgrades.MorePosters))
            {
                BuildPoster(new Vector3(-7.95f, 1.8f, -2.4f), -90f, "Have you tried\nturning it\noff and on\nagain?", new Color(0.85f, 0.5f, 0.15f), upgradeRoot);
                BuildPoster(new Vector3(-7.95f, 1.8f, 2.4f), -90f, "SELECT *\nFROM books\nWHERE due\n< NOW();", new Color(0.15f, 0.5f, 0.6f), upgradeRoot);
                BuildPoster(new Vector3(7.95f, 1.8f, -2.4f), 90f, "// TODO:\nreturn\nthis book", new Color(0.3f, 0.3f, 0.35f), upgradeRoot);
                BuildPoster(new Vector3(7.95f, 1.8f, 2.4f), 90f, "Did you\nsave your\nwork?", new Color(0.6f, 0.2f, 0.45f), upgradeRoot);
            }
            if (owned.Contains(Upgrades.Fireplace)) BuildFireplace(new Vector3(-5.9f, 0f, 6.72f));
            if (owned.Contains(Upgrades.Aquarium)) BuildAquarium(new Vector3(5.9f, 0f, 6.65f));
            if (owned.Contains(Upgrades.Cat)) BuildCat(new Vector3(-0.42f, 1.05f, 0.22f));

            // the upgrades that never move join static batches too: a fully upgraded room draws like a new one
            BatchStaticMeshes(upgradeRoot, upgradeBatches);
        }

        void BuildMiniPlant(Vector3 pos)
        {
            var p = new GameObject("Desk Plant").transform;
            p.SetParent(upgradeRoot, false);
            p.localPosition = pos;
            Prim(PrimitiveType.Cylinder, "Pot", p, new Vector3(0f, 0.06f, 0f), new Vector3(0.12f, 0.06f, 0.12f), MakeMat(new Color(0.85f, 0.85f, 0.88f)));
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f;
                Prim(PrimitiveType.Sphere, "Leaf", p, new Vector3(Mathf.Cos(a) * 0.035f, 0.16f + i * 0.015f, Mathf.Sin(a) * 0.035f), new Vector3(0.09f, 0.11f, 0.09f), MakeMat(new Color(0.2f, 0.55f + i * 0.03f, 0.25f)));
            }
        }

        void BuildFireplace(Vector3 pos)
        {
            var f = new GameObject("Fireplace").transform;
            f.SetParent(upgradeRoot, false);
            f.localPosition = pos;
            var stone = new Color(0.55f, 0.52f, 0.5f);
            var body = Box("Stone", f, new Vector3(0f, 0.6f, 0f), new Vector3(1.6f, 1.2f, 0.5f), stone);
            body.name = "Fireplace Body";
            Box("Opening", f, new Vector3(0f, 0.42f, -0.252f), new Vector3(1.0f, 0.65f, 0.01f), new Color(0.05f, 0.03f, 0.02f), false);
            Box("Mantel", f, new Vector3(0f, 1.25f, -0.05f), new Vector3(1.9f, 0.1f, 0.62f), new Color(0.35f, 0.22f, 0.12f), false);
            Box("Chimney", f, new Vector3(0f, 2.45f, 0.08f), new Vector3(1.0f, 2.3f, 0.34f), stone * 0.95f, false);
            for (int i = 0; i < 3; i++)
                Prim(PrimitiveType.Cylinder, "Log", f, new Vector3(-0.2f + i * 0.2f, 0.16f, -0.32f), new Vector3(0.09f, 0.25f, 0.09f), MakeMat(new Color(0.3f, 0.18f, 0.08f))).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            var flicker = f.gameObject.AddComponent<FireFlicker>();
            flicker.flames = new Transform[4];
            for (int i = 0; i < flicker.flames.Length; i++)
                flicker.flames[i] = Prim(PrimitiveType.Sphere, "Flame", f, new Vector3(-0.24f + i * 0.16f, 0.32f, -0.32f), new Vector3(0.14f, 0.24f, 0.14f),
                    MakeEmissive(i % 2 == 0 ? new Color(1f, 0.55f, 0.1f) : new Color(1f, 0.8f, 0.25f), 3f)).transform;
            var light = new GameObject("Fire Light").AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.55f, 0.2f);
            light.range = 4.5f;
            light.intensity = 2.5f;
            light.transform.SetParent(f, false);
            light.transform.localPosition = new Vector3(0f, 0.5f, -0.7f);
            flicker.fireLight = light;

            // a candle on the mantel
            Prim(PrimitiveType.Cylinder, "Candle", f, new Vector3(0.6f, 1.36f, -0.1f), new Vector3(0.06f, 0.07f, 0.06f), MakeMat(new Color(0.95f, 0.92f, 0.85f)));
            Prim(PrimitiveType.Sphere, "Candle Flame", f, new Vector3(0.6f, 1.46f, -0.1f), new Vector3(0.03f, 0.05f, 0.03f), MakeEmissive(new Color(1f, 0.7f, 0.2f), 4f));
        }

        void BuildAquarium(Vector3 pos)
        {
            var a = new GameObject("Aquarium").transform;
            a.SetParent(upgradeRoot, false);
            a.localPosition = pos;
            var stand = Box("Stand", a, new Vector3(0f, 0.4f, 0f), new Vector3(1.6f, 0.8f, 0.6f), new Color(0.2f, 0.14f, 0.1f));
            stand.name = "Aquarium Stand";
            var water = Box("Water", a, new Vector3(0f, 1.22f, 0.24f), new Vector3(1.5f, 0.8f, 0.02f), Color.white, false);
            water.GetComponent<Renderer>().sharedMaterial = MakeEmissive(new Color(0.2f, 0.55f, 0.75f), 0.9f);
            Box("Sand", a, new Vector3(0f, 0.86f, 0f), new Vector3(1.5f, 0.08f, 0.5f), new Color(0.85f, 0.75f, 0.5f), false);
            var frame = new Color(0.1f, 0.1f, 0.12f);
            Box("Frame Top", a, new Vector3(0f, 1.63f, 0f), new Vector3(1.56f, 0.04f, 0.55f), frame, false);
            Box("Frame L", a, new Vector3(-0.76f, 1.22f, -0.25f), new Vector3(0.04f, 0.82f, 0.04f), frame, false);
            Box("Frame R", a, new Vector3(0.76f, 1.22f, -0.25f), new Vector3(0.04f, 0.82f, 0.04f), frame, false);
            for (int i = 0; i < 5; i++)
                Box("Weed", a, new Vector3(-0.6f + i * 0.3f, 1.05f, 0.1f), new Vector3(0.04f, 0.3f + (i % 2) * 0.15f, 0.04f), new Color(0.15f, 0.55f, 0.3f), false);
            Color[] fishColors = { new Color(1f, 0.5f, 0.1f), new Color(1f, 0.85f, 0.2f), new Color(0.9f, 0.25f, 0.3f), new Color(0.3f, 0.6f, 1f) };
            for (int i = 0; i < fishColors.Length; i++)
            {
                var fish = new GameObject("Fish").transform;
                fish.SetParent(a, false);
                Prim(PrimitiveType.Sphere, "Body", fish, Vector3.zero, new Vector3(0.12f, 0.07f, 0.04f), MakeMat(fishColors[i]));
                Prim(PrimitiveType.Cube, "Tail", fish, new Vector3(-0.07f, 0f, 0f), new Vector3(0.04f, 0.06f, 0.01f), MakeMat(fishColors[i] * 0.8f)).transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                var swim = fish.gameObject.AddComponent<FishSwim>();
                swim.center = new Vector3(0f, 1.1f + i * 0.12f, -0.05f + (i % 2) * 0.12f);
                swim.speed = 0.4f + i * 0.13f;
                swim.phase = i * 1.7f;
            }
        }

        void BuildCat(Vector3 pos)
        {
            var cat = new GameObject("Library Cat").transform;
            cat.SetParent(upgradeRoot, false);
            cat.localPosition = pos;
            cat.localRotation = Quaternion.Euler(0f, 160f, 0f);
            var fur = MakeMat(new Color(0.9f, 0.55f, 0.25f));
            var body = new GameObject("Body").transform;
            body.SetParent(cat, false);
            var torso = Prim(PrimitiveType.Capsule, "Torso", body, new Vector3(0f, 0.09f, 0f), new Vector3(0.17f, 0.15f, 0.17f), fur);
            torso.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            var head = Prim(PrimitiveType.Sphere, "Head", cat, new Vector3(0.19f, 0.09f, 0.03f), Vector3.one * 0.13f, fur);
            Prim(PrimitiveType.Cube, "Ear", head.transform, new Vector3(-0.2f, 0.45f, 0.25f), new Vector3(0.3f, 0.35f, 0.15f), fur).transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            Prim(PrimitiveType.Cube, "Ear", head.transform, new Vector3(-0.2f, 0.45f, -0.25f), new Vector3(0.3f, 0.35f, 0.15f), fur).transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            Prim(PrimitiveType.Cube, "Eye", head.transform, new Vector3(0.35f, 0.1f, 0.2f), new Vector3(0.15f, 0.04f, 0.15f), MakeMat(Color.black));
            Prim(PrimitiveType.Cube, "Eye", head.transform, new Vector3(0.35f, 0.1f, -0.2f), new Vector3(0.15f, 0.04f, 0.15f), MakeMat(Color.black));
            var tailPivot = new GameObject("Tail Pivot").transform;
            tailPivot.SetParent(cat, false);
            tailPivot.localPosition = new Vector3(-0.17f, 0.06f, 0f);
            var tail = Prim(PrimitiveType.Capsule, "Tail", tailPivot, new Vector3(-0.1f, 0f, 0.06f), new Vector3(0.04f, 0.1f, 0.04f), fur);
            tail.transform.localRotation = Quaternion.Euler(0f, 30f, 90f);
            var anim = cat.gameObject.AddComponent<CatIdle>();
            anim.body = body;
            anim.tail = tailPivot;
            Text3D(cat, "<size=60%>z z z</size>", new Vector3(0.25f, 0.3f, 0f), Quaternion.Euler(0f, 180f, 0f), new Vector2(0.3f, 0.1f), 0.5f, Color.white);
        }

        void BuildPoster(Vector3 pos, float yRot, string text, Color color, Transform parent)
        {
            var poster = new GameObject("Poster").transform;
            poster.SetParent(parent, false);
            poster.localPosition = pos;
            poster.localRotation = Quaternion.Euler(0f, yRot, 0f);
            BoxTex("Frame", poster, new Vector3(0f, 0f, 0.01f), new Vector3(0.96f, 1.3f, 0.03f), PixelArt.WoodPanel, Color.white, Vector2.one);
            BoxTex("Paper", poster, new Vector3(0f, 0f, -0.01f), new Vector3(0.84f, 1.18f, 0.01f), PixelArt.ParchmentTex, Color.white, new Vector2(1f, 1.3f));
            Box("Band", poster, new Vector3(0f, 0.48f, -0.017f), new Vector3(0.84f, 0.1f, 0.005f), Color.Lerp(color, PixelArt.WoodMid, 0.3f), false);
            var t = Text3D(poster, text, new Vector3(0f, -0.05f, -0.022f), Quaternion.identity, new Vector2(0.74f, 0.9f), 2.0f, PixelArt.Ink);
            t.fontStyle = FontStyles.Bold;
        }
    }

    /// <summary>
    /// Base class for the small looping animations of the upgrades. Update is the same for all of them;
    /// each derived class overrides Animate to move its own parts.
    /// </summary>
    public class IdleAnimation : MonoBehaviour
    {
        protected virtual void Update() { Animate(Time.time); }

        /// <summary>Moves the parts for this moment. t is the game time in seconds.</summary>
        protected virtual void Animate(float t) { }
    }

    public class FireFlicker : IdleAnimation
    {
        public Transform[] flames;
        public Light fireLight;
        public float baseIntensity = 2f;
        public float amount = 1.2f;
        Vector3[] baseScales;

        void Start()
        {
            baseScales = new Vector3[flames.Length];
            for (int i = 0; i < flames.Length; i++) baseScales[i] = flames[i].localScale;
        }

        protected override void Animate(float t)
        {
            for (int i = 0; i < flames.Length; i++)
            {
                float n = Mathf.PerlinNoise(t * 3f + i * 10f, i);
                flames[i].localScale = new Vector3(baseScales[i].x, baseScales[i].y * (0.7f + n * 0.6f), baseScales[i].z);
            }
            if (fireLight != null) fireLight.intensity = baseIntensity + Mathf.PerlinNoise(t * 4f + transform.position.x, 0.5f) * amount;
        }
    }

    public class FishSwim : IdleAnimation
    {
        public Vector3 center;
        public float speed = 0.5f;
        public float phase;

        protected override void Animate(float time)
        {
            float t = time * speed + phase;
            float x = Mathf.Sin(t) * 0.6f;
            float dir = Mathf.Cos(t);
            transform.localPosition = center + new Vector3(x, Mathf.Sin(t * 2.3f) * 0.04f, 0f);
            transform.localRotation = Quaternion.Euler(0f, dir >= 0f ? 0f : 180f, 0f);
        }
    }

    public class CatIdle : IdleAnimation
    {
        public Transform body, tail;

        protected override void Animate(float t)
        {
            if (body != null) body.localScale = new Vector3(1f, 1f + Mathf.Sin(t * 1.6f) * 0.04f, 1f);
            if (tail != null) tail.localRotation = Quaternion.Euler(0f, Mathf.Sin(t * 2.2f) * 25f, 0f);
        }
    }
}

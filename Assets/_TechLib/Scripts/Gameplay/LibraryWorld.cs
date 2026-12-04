using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TechLib
{
    /// <summary>
    /// Builds the 3D library at runtime: room, desk with catalog terminal, six category shelves holding one
    /// physical book per topic, decor, lighting and post-processing.
    ///
    /// Art hook: put a prefab in Resources/Models named Desk, Bookshelf, ReadingTable, Chair or Plant and it is
    /// used instead of the primitive version (gameplay colliders stay the same).
    /// </summary>
    public partial class LibraryWorld
    {
        public Vector3 playerStart = new Vector3(0f, 0f, -1.6f);
        public Vector3 deskSpot = new Vector3(0f, 0f, 1.25f);   // where the patron stands
        public Vector3 doorSpot = new Vector3(0f, 0f, 6.3f);
        public Transform root;
        public Transform deskBookSpot;
        public readonly Dictionary<string, BookObject> Books = new Dictionary<string, BookObject>();
        /// <summary>The sign of each shelf (the tutorial points at it).</summary>
        public readonly Dictionary<Category, Transform> SignAnchors = new Dictionary<Category, Transform>();
        /// <summary>The catalog terminal on the desk (the tutorial points at it).</summary>
        public Transform TerminalAnchor;

        static Material baseMaterial;
        static readonly Dictionary<string, Material> matCache = new Dictionary<string, Material>();

        static readonly Category[] leftShelves = { Category.BasicIT, Category.ComputerSystems, Category.Programming };
        static readonly Category[] rightShelves = { Category.ProgrammingLanguages, Category.Networking, Category.ITChallenge };
        static readonly float[] shelfZ = { -4.8f, 0f, 4.8f };
        const float BookW = 0.13f, BookH = 0.42f, BookD = 0.3f;
        public const int BooksPerRow = 5;          // real books on each LEVELS row
        public const float FirstSlotX = -1.4f;     // x of the left book on a row
        public const float SlotSpacing = 0.7f;     // distance between two books
        const int BoardCount = 5;                  // boards in each bookcase

        // ---------- material / primitive helpers ----------

        /// <summary>Color tinted over the neutral pixel grain, so even plain props look hand-pixeled.</summary>
        public static Material MakeMat(Color color) { return MakeMat(PixelArt.Grain, color, Vector2.one); }

        /// <summary>Pixel-art textured material (point filtered), cached by texture, tint and tiling.</summary>
        public static Material MakeMat(Texture2D tex, Color tint, Vector2 tiling)
        {
            string key = tex.name + "|" + ColorUtility.ToHtmlStringRGBA(tint) + "|" + tiling.x.ToString("0.##") + "x" + tiling.y.ToString("0.##");
            Material m;
            if (matCache.TryGetValue(key, out m) && m != null) return m;
            if (baseMaterial == null)
            {
                // Resources/Materials/LitBase keeps the plain (no emission) Lit shader variant in builds.
                // Without a material asset like it, a build keeps only the emission variant and plain surfaces render magenta.
                baseMaterial = Resources.Load<Material>("Materials/LitBase");
            }
            if (baseMaterial == null)
            {
                var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                baseMaterial = tmp.GetComponent<Renderer>().sharedMaterial;
                Object.Destroy(tmp);
            }
            m = new Material(baseMaterial);
            m.color = tint;
            m.SetTexture("_BaseMap", PixelArt.ForWorld(tex));   // mipmapped copy: no shimmer at a distance
            m.SetTextureScale("_BaseMap", tiling);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.12f);
            matCache[key] = m;
            return m;
        }

        static Vector2 AutoTiling(Vector3 scale)
        {
            // ~32 texture pixels per meter for the 16 px grain
            return new Vector2(Mathf.Max(1f, Mathf.Round(Mathf.Max(scale.x, scale.z) * 2f)), Mathf.Max(1f, Mathf.Round(scale.y * 2f)));
        }

        static readonly Dictionary<string, Material> emissiveCache = new Dictionary<string, Material>();

        /// <summary>
        /// Glowing material, cached by colour and intensity: the same glow is one material for the whole room
        /// (36 chandelier flames were 36 materials). Code that changes a glow at runtime uses renderer.material,
        /// which makes its own copy.
        /// </summary>
        public static Material MakeEmissive(Color color, float intensity)
        {
            string key = ColorUtility.ToHtmlStringRGBA(color) + "|" + intensity.ToString("0.###");
            Material m;
            if (emissiveCache.TryGetValue(key, out m) && m != null) return m;
            // Resources/Materials/EmissiveBase keeps the emission shader variant in builds.
            var template = Resources.Load<Material>("Materials/EmissiveBase");
            m = template != null ? new Material(template) : new Material(MakeMat(color));
            m.color = color;
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", color * intensity);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            emissiveCache[key] = m;
            return m;
        }

        static Mesh lowPolySphere;

        /// <summary>
        /// A sphere with 96 triangles. Unity's built-in sphere has 760, and the room has dozens of small ones
        /// (candle flames, leaves, fish, a globe); with the pixel style the difference does not show.
        /// </summary>
        static Mesh LowPolySphere()
        {
            if (lowPolySphere != null) return lowPolySphere;
            const int seg = 10, rings = 6;
            var verts = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            for (int r = 0; r <= rings; r++)
            {
                float v = r / (float)rings;
                float phi = v * Mathf.PI;
                for (int sIdx = 0; sIdx <= seg; sIdx++)
                {
                    float u = sIdx / (float)seg;
                    float theta = u * Mathf.PI * 2f;
                    var n = new Vector3(Mathf.Sin(phi) * Mathf.Cos(theta), Mathf.Cos(phi), Mathf.Sin(phi) * Mathf.Sin(theta));
                    verts.Add(n * 0.5f);
                    normals.Add(n);
                    uvs.Add(new Vector2(u, 1f - v));
                }
            }
            var tris = new List<int>();
            for (int r = 0; r < rings; r++)
                for (int sIdx = 0; sIdx < seg; sIdx++)
                {
                    int a = r * (seg + 1) + sIdx, b = a + seg + 1;
                    if (r > 0) { tris.Add(a); tris.Add(a + 1); tris.Add(b); }
                    if (r < rings - 1) { tris.Add(a + 1); tris.Add(b + 1); tris.Add(b); }
                }
            lowPolySphere = new Mesh { name = "TechLib Low-Poly Sphere" };
            lowPolySphere.SetVertices(verts);
            lowPolySphere.SetNormals(normals);
            lowPolySphere.SetUVs(0, uvs);
            lowPolySphere.SetTriangles(tris, 0);
            lowPolySphere.RecalculateBounds();
            return lowPolySphere;
        }

        public static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, bool collider = false)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (type == PrimitiveType.Sphere) go.GetComponent<MeshFilter>().sharedMesh = LowPolySphere();
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collider) Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        public static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 scale, Color color, bool collider = true)
        {
            return Prim(PrimitiveType.Cube, name, parent, pos, scale, MakeMat(PixelArt.Grain, color, AutoTiling(scale)), collider);
        }

        public static GameObject BoxTex(string name, Transform parent, Vector3 pos, Vector3 scale, Texture2D tex, Color tint, Vector2 tiling, bool collider = false)
        {
            return Prim(PrimitiveType.Cube, name, parent, pos, scale, MakeMat(tex, tint, tiling), collider);
        }

        static GameObject TryModel(string name, Transform parent, Vector3 localPos, Quaternion localRot)
        {
            var prefab = Resources.Load<GameObject>("Models/" + name);
            if (prefab == null) return null;
            var go = Object.Instantiate(prefab, parent);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
            foreach (var c in go.GetComponentsInChildren<Collider>()) Object.Destroy(c);
            return go;
        }

        static TextMeshPro Text3D(Transform parent, string text, Vector3 localPos, Quaternion localRot, Vector2 size, float maxSize, Color color)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
            var tmp = go.AddComponent<TextMeshPro>();
            tmp.font = UIKit.DefaultFont;
            tmp.text = text;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 0.1f;
            tmp.fontSizeMax = maxSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = color;
            tmp.rectTransform.sizeDelta = size;
            UIKit.MatchMaterial(tmp);   // ink text without the dark outline stays sharp
            return tmp;
        }

        // ---------- build ----------

        public void Build()
        {
            root = new GameObject("Library").transform;

            // warm, golden-hour ambience like the branding art
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.72f, 0.58f, 0.42f);
            RenderSettings.ambientEquatorColor = new Color(0.58f, 0.42f, 0.27f);
            RenderSettings.ambientGroundColor = new Color(0.28f, 0.18f, 0.1f);

            BuildRoom();
            BuildDesk();
            for (int i = 0; i < 3; i++)
            {
                BuildShelf(leftShelves[i], new Vector3(-7.3f, 0f, shelfZ[i]), 270f);
                BuildShelf(rightShelves[i], new Vector3(7.3f, 0f, shelfZ[i]), 90f);
            }
            BuildDecor();
            BuildLights();
            BuildPostProcessing();
            BatchStaticMeshes();
        }

        /// <summary>
        /// Merges the meshes that never move into static batches, so the room draws with far fewer draw calls.
        /// Books, flames, clock hands and text change at runtime, so they stay separate.
        /// Upgrades are built later (ApplyUpgrades) and are not part of the batches.
        /// </summary>
        void BatchStaticMeshes() { BatchStaticMeshes(root, null); }

        /// <summary>
        /// Static-batches the meshes under one part of the room that never move. combined, when given,
        /// collects the merged meshes, so a part that is built again (the upgrades) can free the old ones.
        /// </summary>
        void BatchStaticMeshes(Transform under, List<Mesh> combined)
        {
            var moving = new HashSet<Transform>();
            foreach (var book in under.GetComponentsInChildren<BookObject>(true)) moving.Add(book.transform);
            foreach (var clock in under.GetComponentsInChildren<WallClock>(true))
            {
                if (clock.hourHand != null) moving.Add(clock.hourHand);
                if (clock.minuteHand != null) moving.Add(clock.minuteHand);
            }
            foreach (var flicker in under.GetComponentsInChildren<FireFlicker>(true))
                if (flicker.flames != null)
                    foreach (var flame in flicker.flames)
                        if (flame != null) moving.Add(flame);
            foreach (var fish in under.GetComponentsInChildren<FishSwim>(true)) moving.Add(fish.transform);
            foreach (var cat in under.GetComponentsInChildren<CatIdle>(true)) moving.Add(cat.transform);

            var statics = new List<GameObject>();
            foreach (var mf in under.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null || mf.GetComponent<TMP_Text>() != null) continue;
                if (mf.GetComponent<MeshRenderer>() == null || IsUnder(mf.transform, moving)) continue;
                statics.Add(mf.gameObject);
            }
            if (statics.Count == 0) return;
            StaticBatchingUtility.Combine(statics.ToArray(), under.gameObject);
            if (combined == null) return;
            foreach (var go in statics)
            {
                var mesh = go.GetComponent<MeshFilter>().sharedMesh;
                if (mesh != null && mesh.name.StartsWith("Combined Mesh") && !combined.Contains(mesh)) combined.Add(mesh);
            }
        }

        static bool IsUnder(Transform t, HashSet<Transform> set)
        {
            for (var p = t; p != null; p = p.parent)
                if (set.Contains(p)) return true;
            return false;
        }

        void BuildRoom()
        {
            // The big surfaces are built from tiles. The web build lights each object with at most 8 nearby lamps;
            // one 16 m ceiling is reached by all the chandeliers, and the lamps that did not fit turned on and off
            // as the camera moved. A tile is reached only by the lamps near it. Each tile has whole texture repeats,
            // so the seams do not show. One invisible box per surface does the collisions.
            TiledBox("Floor", new Vector3(0f, -0.1f, 0f), new Vector3(16.4f, 0.2f, 14.4f), MakeMat(PixelArt.Planks, Color.white, new Vector2(4f, 4f)), 4, 4, true);
            TiledBox("Ceiling", new Vector3(0f, 3.7f, 0f), new Vector3(16.4f, 0.2f, 14.4f), MakeMat(PixelArt.WoodPanel, new Color(0.75f, 0.62f, 0.5f), new Vector2(2f, 2f)), 4, 4, true);
            // ceiling beams
            foreach (float bz in new[] { -6.2f, -2.4f, 2.4f, 6.2f })   // between the bookcases
                TiledBox("Beam", new Vector3(0f, 3.52f, bz), new Vector3(16f, 0.18f, 0.22f), MakeMat(PixelArt.Planks, new Color(0.75f, 0.6f, 0.5f), new Vector2(2f, 1f)), 4, 1, false);

            wallMaterials.Clear();
            WallPart("Wall Back", new Vector3(0f, 1.8f, -7.1f), new Vector3(16.4f, 3.7f, 0.2f), 4, 1);
            WallPart("Wall Left", new Vector3(-8.1f, 1.8f, 0f), new Vector3(0.2f, 3.7f, 14.4f), 1, 4);
            WallPart("Wall Right", new Vector3(8.1f, 1.8f, 0f), new Vector3(0.2f, 3.7f, 14.4f), 1, 4);
            // front wall is split around the archway opening (x -1.05 .. 1.05)
            WallPart("Wall Front L", new Vector3(-4.65f, 1.8f, 7.1f), new Vector3(7.1f, 3.7f, 0.2f), 2, 1);
            WallPart("Wall Front R", new Vector3(4.65f, 1.8f, 7.1f), new Vector3(7.1f, 3.7f, 0.2f), 2, 1);
            defaultWallColor = Color.white;

            // wainscoting (carved panels) + rail
            var panelTint = new Color(0.9f, 0.85f, 0.8f);
            TiledBox("Wainscot Back", new Vector3(0f, 0.5f, -6.98f), new Vector3(16f, 1f, 0.05f), MakeMat(PixelArt.WoodPanel, panelTint, new Vector2(4f, 1f)), 4, 1, false);
            BoxTex("Wainscot Front L", root, new Vector3(-4.6f, 0.5f, 6.98f), new Vector3(6.8f, 1f, 0.05f), PixelArt.WoodPanel, panelTint, new Vector2(7f, 1f));
            BoxTex("Wainscot Front R", root, new Vector3(4.6f, 0.5f, 6.98f), new Vector3(6.8f, 1f, 0.05f), PixelArt.WoodPanel, panelTint, new Vector2(7f, 1f));
            TiledBox("Wainscot Left", new Vector3(-7.98f, 0.5f, 0f), new Vector3(0.05f, 1f, 14f), MakeMat(PixelArt.WoodPanel, panelTint, new Vector2(2f, 1f)), 1, 7, false);
            TiledBox("Wainscot Right", new Vector3(7.98f, 0.5f, 0f), new Vector3(0.05f, 1f, 14f), MakeMat(PixelArt.WoodPanel, panelTint, new Vector2(2f, 1f)), 1, 7, false);
            Box("Rail Back", root, new Vector3(0f, 1.02f, -6.95f), new Vector3(16f, 0.06f, 0.08f), PixelArt.WoodDark, false);

            BuildArchway();
            // invisible wall across the archway: patrons walk out through it (they move without physics), the player cannot
            var blocker = new GameObject("Archway Blocker").AddComponent<BoxCollider>();
            blocker.transform.SetParent(root, false);
            blocker.transform.localPosition = new Vector3(0f, 1.6f, 7.0f);
            blocker.size = new Vector3(2.6f, 3.4f, 0.3f);
            foreach (float x in new[] { -4.2f, 4.2f }) BuildArchedWindow(x);

            // Rugs: red carpet with gold border (like the reference reading room)
            BoxTex("Rug Border", root, new Vector3(0f, 0.006f, 3.4f), new Vector3(4.2f, 0.01f, 5.8f), PixelArt.CarpetBorder, Color.white, new Vector2(8f, 11f));
            rugRenderer = BoxTex("Rug", root, new Vector3(0f, 0.01f, 3.4f), new Vector3(3.8f, 0.012f, 5.4f), PixelArt.Carpet, Color.white, new Vector2(3.8f, 5.4f)).GetComponent<Renderer>();
            BoxTex("Desk Rug", root, new Vector3(0f, 0.01f, -1.6f), new Vector3(3.4f, 0.012f, 1.6f), PixelArt.Carpet, new Color(0.85f, 0.8f, 0.8f), new Vector2(3.4f, 1.6f));
        }

        /// <summary>A wall built from tiles (see BuildRoom). All tiles of a wall share one material instance, so wall themes tint them all.</summary>
        void WallPart(string name, Vector3 pos, Vector3 scale, int tilesX, int tilesZ)
        {
            // each tile: 2 x 2 plaster repeats (about 2 m wide, as before)
            var mat = new Material(MakeMat(PixelArt.Plaster, Color.white, new Vector2(2f, 2f)));
            TiledBox(name, pos, scale, mat, tilesX, tilesZ, true);
            wallMaterials.Add(mat);
        }

        /// <summary>
        /// A box made of tilesX x tilesZ equal tiles (visual only), plus one invisible full-size collider when collider is true.
        /// The material's tiling is for one tile.
        /// </summary>
        void TiledBox(string name, Vector3 center, Vector3 size, Material mat, int tilesX, int tilesZ, bool collider)
        {
            var group = new GameObject(name).transform;
            group.SetParent(root, false);
            group.localPosition = center;
            var tile = new Vector3(size.x / tilesX, size.y, size.z / tilesZ);
            for (int ix = 0; ix < tilesX; ix++)
                for (int iz = 0; iz < tilesZ; iz++)
                {
                    var local = new Vector3((ix + 0.5f) * tile.x - size.x * 0.5f, 0f, (iz + 0.5f) * tile.z - size.z * 0.5f);
                    Prim(PrimitiveType.Cube, name + " Tile", group, local, tile, mat);
                }
            if (collider)
            {
                var box = group.gameObject.AddComponent<BoxCollider>();
                box.size = size;
            }
        }

        /// <summary>Grand stone archway over the entrance with the reference corridor art glowing behind it.</summary>
        void BuildArchway()
        {
            var stone = PixelArt.Stone;
            const float R = 1.05f, colTop = 2.2f, z = 6.86f;
            BoxTex("Arch Column L", root, new Vector3(-1.25f, colTop * 0.5f, z), new Vector3(0.4f, colTop, 0.45f), stone, Color.white, new Vector2(1f, 4f), true);
            BoxTex("Arch Column R", root, new Vector3(1.25f, colTop * 0.5f, z), new Vector3(0.4f, colTop, 0.45f), stone, Color.white, new Vector2(1f, 4f), true);
            Box("Column Cap L", root, new Vector3(-1.25f, colTop, z - 0.02f), new Vector3(0.52f, 0.1f, 0.52f), PixelArt.GoldDark, false);
            Box("Column Cap R", root, new Vector3(1.25f, colTop, z - 0.02f), new Vector3(0.52f, 0.1f, 0.52f), PixelArt.GoldDark, false);
            const int segs = 11;
            for (int i = 0; i < segs; i++)
            {
                float a = Mathf.PI * (i + 0.5f) / segs;
                var p = new Vector3(Mathf.Cos(a) * (R + 0.2f), colTop + Mathf.Sin(a) * (R + 0.2f), z);
                var seg = BoxTex("Arch Stone", root, p, new Vector3(0.36f, 0.4f, 0.45f), stone, Color.white, Vector2.one);
                seg.transform.localRotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg - 90f);
            }
            Box("Keystone", root, new Vector3(0f, colTop + R + 0.2f, z - 0.05f), new Vector3(0.3f, 0.42f, 0.5f), PixelArt.Gold, false);
            // fill above the arch up to the ceiling
            BoxTex("Arch Spandrel", root, new Vector3(0f, 3.25f, 7.1f), new Vector3(2.4f, 0.9f, 0.2f), PixelArt.Stone, new Color(0.9f, 0.85f, 0.8f), new Vector2(3f, 1f));
            for (int s = 0; s < 4; s++)
            {
                // stepped corners between the rectangular opening and the round arch (pixel staircase)
                float y = colTop + R * (0.35f + s * 0.18f);
                float half = Mathf.Sqrt(Mathf.Max(0f, R * R - (y - colTop) * (y - colTop)));
                float w = (1.05f - half) + 0.02f;
                BoxTex("Arch Corner", root, new Vector3(-1.05f + w * 0.5f - 0.01f, y + 0.09f, 7.0f), new Vector3(w, 0.2f, 0.18f), stone, Color.white, Vector2.one);
                BoxTex("Arch Corner", root, new Vector3(1.05f - w * 0.5f + 0.01f, y + 0.09f, 7.0f), new Vector3(w, 0.2f, 0.18f), stone, Color.white, Vector2.one);
            }

            // corridor backdrop: the branding art (Resources/Art/LibraryArch) seen through the arch
            var art = Resources.Load<Texture2D>("Art/LibraryArch");
            var back = Prim(PrimitiveType.Quad, "Corridor", root, new Vector3(0f, (colTop + R) * 0.5f, 7.08f), new Vector3(2.1f, colTop + R, 1f), null);
            back.transform.localRotation = Quaternion.identity;
            Material m;
            if (art != null)
            {
                m = MakeEmissive(Color.white, 0.9f);
                m.SetTexture("_BaseMap", art);
                m.SetTexture("_EmissionMap", art);
                var scale = new Vector2(0.3f, 0.62f);
                var offset = new Vector2(0.35f, 0.2f);
                m.SetTextureScale("_BaseMap", scale);
                m.SetTextureOffset("_BaseMap", offset);
                m.SetTextureScale("_EmissionMap", scale);
                m.SetTextureOffset("_EmissionMap", offset);
                m.color = new Color(0.6f, 0.5f, 0.4f);
            }
            else m = MakeEmissive(PixelArt.Glow, 1f);
            back.GetComponent<Renderer>().sharedMaterial = m;
            // the quad faces -z (towards the room) by default
        }

        /// <summary>Tall arched window with mullions, golden sky and a soft light shaft.</summary>
        void BuildArchedWindow(float x)
        {
            const float z = -6.97f, bottom = 0.95f, top = 2.55f, half = 0.8f;
            var sky = MakeEmissive(Color.white, 1.4f);
            sky.SetTexture("_BaseMap", PixelArt.ForWorld(PixelArt.WindowSky));
            sky.SetTexture("_EmissionMap", PixelArt.ForWorld(PixelArt.WindowSky));
            var pane = Prim(PrimitiveType.Cube, "Window", root, new Vector3(x, (bottom + top) * 0.5f, z), new Vector3(half * 2f, top - bottom, 0.04f), sky);
            // arched top as stacked strips (pixel staircase)
            for (int s = 0; s < 5; s++)
            {
                float y0 = s * 0.16f;
                float w = 2f * Mathf.Sqrt(Mathf.Max(0f, half * half - (y0 + 0.08f) * (y0 + 0.08f)));
                Prim(PrimitiveType.Cube, "Window Arch", root, new Vector3(x, top + y0 + 0.08f, z), new Vector3(w, 0.16f, 0.04f), sky);
            }
            var frameC = PixelArt.WoodMid;
            Box("Mullion V", root, new Vector3(x, (bottom + top + 0.7f) * 0.5f, z + 0.03f), new Vector3(0.07f, top - bottom + 0.7f, 0.05f), frameC, false);
            for (int i = 1; i <= 3; i++)
                Box("Mullion H", root, new Vector3(x, bottom + i * (top - bottom) / 4f, z + 0.03f), new Vector3(half * 2f, 0.06f, 0.05f), frameC, false);
            Box("Sill", root, new Vector3(x, bottom - 0.05f, z + 0.06f), new Vector3(half * 2f + 0.3f, 0.1f, 0.16f), PixelArt.WoodLight, false);
            Box("Frame L", root, new Vector3(x - half - 0.06f, (bottom + top) * 0.5f, z + 0.02f), new Vector3(0.12f, top - bottom, 0.08f), frameC, false);
            Box("Frame R", root, new Vector3(x + half + 0.06f, (bottom + top) * 0.5f, z + 0.02f), new Vector3(0.12f, top - bottom, 0.08f), frameC, false);

            // light shaft: additive transparent quad from the window down onto the floor
            var shaftTemplate = Resources.Load<Material>("Materials/LightShaft");
            if (shaftTemplate != null)
            {
                var shaft = Prim(PrimitiveType.Quad, "Light Shaft", root, new Vector3(x + 0.15f, 1.35f, -5.55f), new Vector3(1.5f, 3.6f, 1f), new Material(shaftTemplate));
                shaft.transform.localRotation = Quaternion.Euler(-50f, 0f, 0f);
                var sun = new GameObject("Window Sun").AddComponent<Light>();
                sun.type = LightType.Spot;
                sun.color = new Color(1f, 0.78f, 0.45f);
                sun.intensity = 6f;
                sun.range = 8f;
                sun.spotAngle = 55f;
                sun.transform.SetParent(root, false);
                sun.transform.localPosition = new Vector3(x, 2.6f, -6.7f);
                sun.transform.localRotation = Quaternion.Euler(40f, 0f, 0f);
            }
        }

        void BuildDesk()
        {
            var deskRoot = new GameObject("Desk").transform;
            deskRoot.SetParent(root, false);

            var desk = BoxTex("Desk Body", deskRoot, new Vector3(0f, 0.5f, 0f), new Vector3(3.4f, 1f, 0.9f), PixelArt.WoodPanel, Color.white, new Vector2(4f, 1f), true);
            desk.AddComponent<DeskCounter>();
            if (TryModel("Desk", deskRoot, Vector3.zero, Quaternion.identity) != null)
                desk.GetComponent<Renderer>().enabled = false;
            else
            {
                BoxTex("Desk Top", deskRoot, new Vector3(0f, 1.02f, 0f), new Vector3(3.6f, 0.06f, 1.05f), PixelArt.Planks, new Color(1f, 0.9f, 0.8f), new Vector2(3f, 1f));
                BoxTex("Front Panel", deskRoot, new Vector3(0f, 0.55f, 0.46f), new Vector3(3.2f, 0.75f, 0.03f), PixelArt.WoodPanel, new Color(1.1f, 1f, 0.9f), new Vector2(4f, 1f));
                Box("Desk Trim", deskRoot, new Vector3(0f, 0.96f, 0.47f), new Vector3(3.3f, 0.05f, 0.04f), PixelArt.Gold, false);
                for (int i = 0; i < 3; i++)
                {
                    Box("Drawer", deskRoot, new Vector3(1.2f, 0.25f + i * 0.26f, -0.46f), new Vector3(0.7f, 0.22f, 0.03f), new Color(0.45f, 0.29f, 0.16f), false);
                    Box("Handle", deskRoot, new Vector3(1.2f, 0.25f + i * 0.26f, -0.48f), new Vector3(0.18f, 0.03f, 0.02f), new Color(0.8f, 0.68f, 0.3f), false);
                }
            }

            // catalog terminal
            var monitor = Box("Catalog Terminal", deskRoot, new Vector3(-1.0f, 1.38f, -0.1f), new Vector3(0.72f, 0.48f, 0.06f), new Color(0.06f, 0.08f, 0.12f));
            monitor.AddComponent<CatalogTerminal>();
            TerminalAnchor = monitor.transform;
            var screen = Box("Screen", deskRoot, new Vector3(-1.0f, 1.38f, -0.135f), new Vector3(0.64f, 0.4f, 0.01f), Color.black, false);
            screen.GetComponent<Renderer>().sharedMaterial = MakeEmissive(new Color(0.1f, 0.45f, 0.55f), 1.2f);
            terminalScreen = screen.GetComponent<Renderer>();
            terminalText = Text3D(deskRoot, "LIBRARY\nCATALOG\n<size=60%>[E] search</size>", new Vector3(-1.0f, 1.38f, -0.145f), Quaternion.identity, new Vector2(0.58f, 0.36f), 0.9f, Color.white);
            Box("Stand", deskRoot, new Vector3(-1.0f, 1.12f, -0.08f), new Vector3(0.1f, 0.14f, 0.08f), new Color(0.1f, 0.1f, 0.12f), false);
            Box("Keyboard", deskRoot, new Vector3(-1.0f, 1.065f, -0.36f), new Vector3(0.5f, 0.025f, 0.16f), new Color(0.15f, 0.15f, 0.18f), false);

            // props
            Box("Stamp Pad", deskRoot, new Vector3(1.1f, 1.07f, -0.3f), new Vector3(0.22f, 0.04f, 0.15f), new Color(0.6f, 0.12f, 0.12f), false);
            Prim(PrimitiveType.Cylinder, "Bell Base", deskRoot, new Vector3(1.45f, 1.06f, 0.2f), new Vector3(0.12f, 0.01f, 0.12f), MakeMat(new Color(0.2f, 0.2f, 0.22f)));
            Prim(PrimitiveType.Sphere, "Bell", deskRoot, new Vector3(1.45f, 1.09f, 0.2f), new Vector3(0.1f, 0.07f, 0.1f), MakeMat(new Color(0.85f, 0.7f, 0.3f)));
            for (int i = 0; i < 4; i++)
                Box("Stack Book", deskRoot, new Vector3(1.4f, 1.08f + i * 0.055f, -0.25f), new Vector3(0.32f, 0.05f, 0.24f),
                    Color.HSVToRGB(i * 0.21f % 1f, 0.5f, 0.7f), false);
            // desk lamp
            lampBase = Prim(PrimitiveType.Cylinder, "Lamp Base", deskRoot, new Vector3(0.75f, 1.06f, 0.25f), new Vector3(0.16f, 0.01f, 0.16f), MakeMat(new Color(0.12f, 0.3f, 0.2f))).GetComponent<Renderer>();
            Prim(PrimitiveType.Cylinder, "Lamp Pole", deskRoot, new Vector3(0.75f, 1.25f, 0.25f), new Vector3(0.02f, 0.2f, 0.02f), MakeMat(new Color(0.8f, 0.68f, 0.3f)));
            // fabric lampshade (cone-like: a wide lower ring and a narrower top) over a glowing bulb
            var shade = Prim(PrimitiveType.Cylinder, "Lamp Shade", deskRoot, new Vector3(0.75f, 1.47f, 0.2f), new Vector3(0.24f, 0.06f, 0.24f), MakeMat(PixelArt.Hex("e7d3a6")));
            Prim(PrimitiveType.Cylinder, "Lamp Shade Top", deskRoot, new Vector3(0.75f, 1.54f, 0.2f), new Vector3(0.17f, 0.03f, 0.17f), MakeMat(PixelArt.Hex("d9c08a")));
            Prim(PrimitiveType.Cylinder, "Lamp Shade Rim", deskRoot, new Vector3(0.75f, 1.41f, 0.2f), new Vector3(0.25f, 0.008f, 0.25f), MakeMat(PixelArt.WoodDark));
            var bulb = Prim(PrimitiveType.Sphere, "Lamp Bulb", deskRoot, new Vector3(0.75f, 1.4f, 0.2f), Vector3.one * 0.07f, MakeEmissive(new Color(1f, 0.85f, 0.5f), 2.2f));
            lampShade = bulb.GetComponent<Renderer>();   // the glowing part (the Golden Lamp upgrade changes its glow)
            var lamp = new GameObject("Desk Lamp Light").AddComponent<Light>();
            deskLamp = lamp;
            lamp.type = LightType.Point;
            lamp.range = 2.5f;
            lamp.intensity = 1.5f;
            lamp.color = new Color(1f, 0.85f, 0.6f);
            lamp.transform.SetParent(shade.transform.parent, false);
            lamp.transform.localPosition = new Vector3(0.75f, 1.35f, 0.1f);

            // where a handed-over book is placed
            deskBookSpot = new GameObject("Book Spot").transform;
            deskBookSpot.SetParent(deskRoot, false);
            deskBookSpot.localPosition = new Vector3(0.2f, 1.05f + BookW * 0.5f, 0.15f);
            deskBookSpot.localRotation = Quaternion.Euler(0f, 90f, 90f);
        }

        void BuildShelf(Category category, Vector3 pos, float yRotation)
        {
            var shelf = new GameObject("Shelf " + category.Label()).transform;
            shelf.SetParent(root, false);
            shelf.position = pos;
            shelf.rotation = Quaternion.Euler(0f, yRotation, 0f);

            // Local +z points into the wall; books and spines face local -z (the room).
            // Tall carved bookcase (floor to near the ceiling) like the branding art.
            var body = BoxTex("Body", shelf, new Vector3(0f, 1.6f, 0.05f), new Vector3(3.6f, 3.2f, 0.5f), PixelArt.WoodPanel, new Color(0.8f, 0.7f, 0.65f), new Vector2(4f, 4f), true);
            body.AddComponent<ShelfSign>().category = category;
            foreach (float sx in new[] { -1.84f, 1.84f })
            {
                BoxTex("Pillar", shelf, new Vector3(sx, 1.62f, -0.14f), new Vector3(0.14f, 3.24f, 0.66f), PixelArt.WoodPanel, Color.white, new Vector2(1f, 6f));
                Box("Pillar Cap", shelf, new Vector3(sx, 3.2f, -0.16f), new Vector3(0.2f, 0.08f, 0.7f), PixelArt.GoldDark, false);
                Box("Pillar Base", shelf, new Vector3(sx, 0.06f, -0.16f), new Vector3(0.2f, 0.12f, 0.7f), PixelArt.WoodDark, false);
            }
            BoxTex("Crown", shelf, new Vector3(0f, 3.26f, -0.14f), new Vector3(3.9f, 0.12f, 0.7f), PixelArt.Planks, new Color(0.8f, 0.65f, 0.5f), new Vector2(4f, 1f));
            BoxTex("Plinth", shelf, new Vector3(0f, 0.04f, -0.14f), new Vector3(3.7f, 0.08f, 0.66f), PixelArt.Planks, new Color(0.6f, 0.5f, 0.4f), new Vector2(4f, 1f));

            var topics = TopicDatabase.ByCategory(category);
            float[] slots = { FirstSlotX, -0.7f, 0f, 0.7f, 1.4f };   // BooksPerRow slots, SlotSpacing apart

            for (int row = 0; row < BoardCount; row++)
            {
                float y = 0.35f + row * 0.6f;
                BoxTex("Board", shelf, new Vector3(0f, y - 0.28f, -0.14f), new Vector3(3.6f, 0.05f, 0.62f), PixelArt.Planks, Color.white, new Vector2(4f, 1f));
                // a whole row of pixel-art spines on one textured panel (replaces hundreds of filler boxes)
                BoxTex("Book Row", shelf, new Vector3(0f, y - 0.03f, -0.235f), new Vector3(3.5f, 0.48f, 0.07f),   // front at -0.27, clear of the body face (-0.2): no z-fighting
                    PixelArt.BookRow((int)category * 10 + row), new Color(0.72f, 0.68f, 0.64f), new Vector2(2f, 1f));   // darker, so the real books stand out

                // Row 2 (eye level) holds levels 1-5, row 1 holds levels 6-10.
                bool topicRow = row == 1 || row == 2;
                int firstTopic = row == 2 ? 0 : 5;
                if (topicRow)
                    for (int i = 0; i < slots.Length; i++)
                    {
                        int ti = firstTopic + i;
                        if (ti < topics.Count)
                            BuildBook(topics[ti], shelf, new Vector3(slots[i], y - 0.25f + BookH * 0.5f, -0.34f), row == 2 ? BookObject.UpperRow : BookObject.LowerRow);
                    }
                if (topicRow)
                {
                    // small brass tag on the front edge of the board: which levels this row holds
                    Box("Level Tag", shelf, new Vector3(-1.55f, y - 0.335f, -0.46f), new Vector3(0.42f, 0.09f, 0.02f), PixelArt.GoldDark, false);
                    var tag = Text3D(shelf, row == 2 ? "LEVELS 1-5" : "LEVELS 6-10", new Vector3(-1.55f, y - 0.335f, -0.472f), Quaternion.identity, new Vector2(0.4f, 0.08f), 0.5f, PixelArt.Ink);
                    tag.textWrappingMode = TextWrappingModes.NoWrap;
                }
            }

            // brass plaque on the crown
            // big brass sign hung on the FRONT of the crown, tilted down toward the player, so it reads from the floor
            var signRoot = new GameObject("Sign").transform;
            signRoot.SetParent(shelf, false);
            signRoot.localPosition = new Vector3(0f, 3.3f, -0.53f);
            signRoot.localRotation = Quaternion.Euler(-15f, 0f, 0f);
            var signPanel = Box("Plaque", signRoot, Vector3.zero, new Vector3(3.2f, 0.42f, 0.04f), Color.white, false);
            signPanel.GetComponent<Renderer>().sharedMaterial = MakeEmissive(PixelArt.Gold, 0.55f);
            Box("Plaque Rim", signRoot, new Vector3(0f, 0f, 0.025f), new Vector3(3.32f, 0.52f, 0.03f), PixelArt.WoodDeep, false);
            var sign = Text3D(signRoot, category.Label().ToUpperInvariant(), new Vector3(0f, 0f, -0.025f), Quaternion.identity, new Vector2(3.05f, 0.36f), 3.2f, PixelArt.Ink);
            sign.textWrappingMode = TextWrappingModes.NoWrap;
            sign.fontStyle = FontStyles.Bold;
            SignAnchors[category] = signRoot;
            // category color ribbon so shelves stay easy to tell apart
            Box("Ribbon", shelf, new Vector3(0f, 3.28f, -0.5f), new Vector3(2.5f, 0.06f, 0.02f), category.ShelfColor(), false);
        }

        static Material bandNormal, bandGlow;

        void BuildBook(TopicData topic, Transform shelf, Vector3 localPos, int shelfRow)
        {
            if (bandNormal == null) bandNormal = MakeEmissive(PixelArt.Gold, 0.4f);
            if (bandGlow == null) bandGlow = MakeEmissive(PixelArt.Glow, 2.2f);
            var go = new GameObject("Book " + topic.Title);
            go.transform.SetParent(shelf, false);
            go.transform.localPosition = localPos;
            var col = go.AddComponent<BoxCollider>();
            col.size = new Vector3(BookW, BookH, BookD);

            // leather cover in the bright category colour (the real books must stand out from the painted spine rows),
            // with a gold band at the top of the spine
            var cover = Color.Lerp(Color.Lerp(topic.Category.ShelfColor(), Color.white, 0.1f), Color.black, (topic.Level % 3) * 0.06f);
            Prim(PrimitiveType.Cube, "Cover", go.transform, Vector3.zero, new Vector3(BookW, BookH, BookD), MakeMat(PixelArt.BookCover(cover), Color.white, Vector2.one));
            Prim(PrimitiveType.Cube, "Pages", go.transform, new Vector3(0f, 0f, 0.012f), new Vector3(BookW * 0.86f, BookH * 0.94f, BookD * 0.94f), MakeMat(PixelArt.ParchmentTex, Color.white, Vector2.one));
            var band = Prim(PrimitiveType.Cube, "Gold Band", go.transform, new Vector3(0f, BookH * 0.4f, -BookD * 0.5f - 0.002f), new Vector3(BookW + 0.004f, 0.03f, 0.006f), bandNormal);

            var spine = Text3D(go.transform, topic.Title, new Vector3(0f, -0.02f, -BookD * 0.5f - 0.004f), Quaternion.Euler(0f, 0f, 90f),
                new Vector2(BookH * 0.7f, BookW * 0.86f), 0.6f, PixelArt.Cream);
            spine.textWrappingMode = TextWrappingModes.Normal;
            spine.fontStyle = FontStyles.Bold;

            var book = go.AddComponent<BookObject>();
            book.Band = band.GetComponent<Renderer>();
            book.BandNormal = bandNormal;
            book.BandGlow = bandGlow;
            book.Topic = topic;
            book.HomeParent = shelf;
            book.HomeLocalPos = localPos;
            book.HomeLocalRot = Quaternion.identity;
            book.ShelfRow = shelfRow;
            Books[topic.Id] = book;
        }

        void BuildDecor()
        {
            // Reading tables with chairs on both sides of the patron path
            foreach (float x in new[] { -3.4f, 3.4f })
            {
                var table = new GameObject("Reading Table").transform;
                table.SetParent(root, false);
                table.localPosition = new Vector3(x, 0f, 3.8f);
                var col = table.gameObject.AddComponent<BoxCollider>();
                col.center = new Vector3(0f, 0.4f, 0f);
                col.size = new Vector3(2.0f, 0.8f, 1.0f);

                if (TryModel("ReadingTable", table, Vector3.zero, Quaternion.identity) == null)
                {
                    BoxTex("Top", table, new Vector3(0f, 0.76f, 0f), new Vector3(2.0f, 0.06f, 1.0f), PixelArt.Planks, Color.white, new Vector2(2f, 1f));
                    BoxTex("Apron", table, new Vector3(0f, 0.66f, 0f), new Vector3(1.85f, 0.14f, 0.85f), PixelArt.WoodPanel, Color.white, new Vector2(4f, 1f));
                    foreach (var lx in new[] { -0.9f, 0.9f })
                        foreach (var lz in new[] { -0.42f, 0.42f })
                            Box("Leg", table, new Vector3(lx, 0.37f, lz), new Vector3(0.08f, 0.74f, 0.08f), PixelArt.WoodDark, false);
                }
                // stacked books, like the reference reading desk
                for (int b = 0; b < 4; b++)
                {
                    var stackCol = new[] { PixelArt.Teal, PixelArt.Cream, PixelArt.Red, PixelArt.Navy }[b];
                    var bk = BoxTex("Stacked Book", table, new Vector3(-0.7f, 0.82f + b * 0.06f, -0.2f), new Vector3(0.36f, 0.055f, 0.26f), PixelArt.BookCover(stackCol), Color.white, Vector2.one);
                    bk.transform.localRotation = Quaternion.Euler(0f, b * 7f - 10f, 0f);
                }
                if (x < 0f) BuildGlobe(table, new Vector3(0.3f, 0.79f, -0.3f));
                // open book + green banker's lamp
                Box("Open Page L", table, new Vector3(-0.18f, 0.8f, 0.05f), new Vector3(0.3f, 0.015f, 0.4f), new Color(0.96f, 0.93f, 0.84f), false).transform.localRotation = Quaternion.Euler(0f, 0f, 6f);
                Box("Open Page R", table, new Vector3(0.12f, 0.8f, 0.05f), new Vector3(0.3f, 0.015f, 0.4f), new Color(0.96f, 0.93f, 0.84f), false).transform.localRotation = Quaternion.Euler(0f, 0f, -6f);
                Box("Lamp Base", table, new Vector3(0.65f, 0.8f, -0.25f), new Vector3(0.18f, 0.03f, 0.12f), new Color(0.8f, 0.68f, 0.3f), false);
                Box("Lamp Pole", table, new Vector3(0.65f, 0.9f, -0.25f), new Vector3(0.025f, 0.2f, 0.025f), new Color(0.8f, 0.68f, 0.3f), false);
                var shade = Box("Lamp Shade", table, new Vector3(0.65f, 1.02f, -0.22f), new Vector3(0.36f, 0.08f, 0.14f), Color.white, false);
                shade.GetComponent<Renderer>().sharedMaterial = MakeEmissive(new Color(0.1f, 0.55f, 0.3f), 0.8f);
                var tl = new GameObject("Table Light").AddComponent<Light>();
                tl.type = LightType.Point;
                tl.range = 2.2f;
                tl.intensity = 1.2f;
                tl.color = new Color(1f, 0.85f, 0.6f);
                tl.transform.SetParent(table, false);
                tl.transform.localPosition = new Vector3(0.65f, 0.95f, -0.2f);

                foreach (var cz in new[] { -0.85f, 0.85f })
                    BuildChair(table, new Vector3(-0.4f, 0f, cz), cz > 0 ? 180f : 0f);
            }

            // Plants
            foreach (var p in new[] { new Vector3(-1.8f, 0f, 6.4f), new Vector3(1.8f, 0f, 6.4f), new Vector3(-6.3f, 0f, -6.55f), new Vector3(6.3f, 0f, -6.55f), new Vector3(-6.3f, 0f, 6.55f), new Vector3(6.3f, 0f, 6.55f) })   // clear of the shelf ends
                BuildPlant(p);

            // Posters
            // Posters: readable side faces local -z, so front-wall posters use 0 and back-wall posters 180.
            BuildPoster(new Vector3(-4.2f, 1.9f, 6.94f), 0f, "CTRL + S\n<size=55%>Save early, save often</size>", new Color(0.2f, 0.45f, 0.75f));
            BuildPoster(new Vector3(4.2f, 1.9f, 6.94f), 0f, "There's no place\nlike 127.0.0.1", new Color(0.65f, 0.25f, 0.3f));
            BuildPoster(new Vector3(-1.2f, 2.1f, -6.94f), 180f, "Comment\nyour\ncode.", new Color(0.2f, 0.55f, 0.35f));
            BuildPoster(new Vector3(1.2f, 2.1f, -6.94f), 180f, "8 bits\n= 1 byte", new Color(0.55f, 0.35f, 0.7f));

            BuildShopBoard();

            // Wall clock beside the archway (face and hands point at the room, local -z)
            var clock = new GameObject("Clock").transform;
            clock.SetParent(root, false);
            clock.localPosition = new Vector3(-2.7f, 2.75f, 6.95f);
            var face = Prim(PrimitiveType.Cylinder, "Face", clock, Vector3.zero, new Vector3(0.5f, 0.02f, 0.5f), MakeMat(PixelArt.Cream));
            face.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var rim = Prim(PrimitiveType.Cylinder, "Rim", clock, new Vector3(0f, 0f, 0.012f), new Vector3(0.58f, 0.015f, 0.58f), MakeMat(PixelArt.GoldDark));
            rim.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var wc = clock.gameObject.AddComponent<WallClock>();
            wc.hourHand = Hand(clock, 0.12f, 0.025f, -0.03f);
            wc.minuteHand = Hand(clock, 0.19f, 0.016f, -0.035f);
        }

        static Transform Hand(Transform clock, float length, float width, float z)
        {
            var pivot = new GameObject("Hand Pivot").transform;
            pivot.SetParent(clock, false);
            pivot.localPosition = new Vector3(0f, 0f, z);
            Box("Hand", pivot, new Vector3(0f, length * 0.5f, 0f), new Vector3(width, length, 0.005f), new Color(0.1f, 0.1f, 0.1f), false);
            return pivot;
        }

        void BuildChair(Transform parent, Vector3 pos, float yRot)
        {
            var chair = new GameObject("Chair").transform;
            chair.SetParent(parent, false);
            chair.localPosition = pos;
            chair.localRotation = Quaternion.Euler(0f, yRot, 0f);
            if (TryModel("Chair", chair, Vector3.zero, Quaternion.identity) != null) return;
            var c = PixelArt.WoodMid;
            Box("Seat", chair, new Vector3(0f, 0.45f, 0f), new Vector3(0.45f, 0.05f, 0.45f), c, false);
            Box("Back Frame", chair, new Vector3(0f, 0.8f, -0.2f), new Vector3(0.45f, 0.65f, 0.05f), c, false);
            Box("Back Cushion", chair, new Vector3(0f, 0.8f, -0.17f), new Vector3(0.34f, 0.5f, 0.03f), PixelArt.Red, false);
            foreach (var lx in new[] { -0.19f, 0.19f })
                foreach (var lz in new[] { -0.19f, 0.19f })
                    Box("Leg", chair, new Vector3(lx, 0.22f, lz), new Vector3(0.05f, 0.45f, 0.05f), PixelArt.WoodDark, false);
            Box("Cushion", chair, new Vector3(0f, 0.48f, 0f), new Vector3(0.4f, 0.03f, 0.4f), PixelArt.Red, false);
        }

        void BuildGlobe(Transform parent, Vector3 pos)
        {
            var g = new GameObject("Globe").transform;
            g.SetParent(parent, false);
            g.localPosition = pos;
            Prim(PrimitiveType.Cylinder, "Globe Base", g, new Vector3(0f, 0.02f, 0f), new Vector3(0.2f, 0.02f, 0.2f), MakeMat(PixelArt.WoodDark));
            Prim(PrimitiveType.Cylinder, "Globe Stem", g, new Vector3(0f, 0.1f, 0f), new Vector3(0.03f, 0.08f, 0.03f), MakeMat(PixelArt.GoldDark));
            var sphere = Prim(PrimitiveType.Sphere, "Globe Ball", g, new Vector3(0f, 0.32f, 0f), Vector3.one * 0.3f, MakeMat(PixelArt.Leaves, new Color(1.2f, 1.1f, 0.6f), new Vector2(2f, 1f)));
            sphere.transform.localRotation = Quaternion.Euler(0f, 0f, 23f);
            var ring = Prim(PrimitiveType.Cylinder, "Globe Ring", g, new Vector3(0f, 0.32f, 0f), new Vector3(0.36f, 0.005f, 0.36f), MakeMat(PixelArt.Gold));
            ring.transform.localRotation = Quaternion.Euler(90f, 0f, 23f);
        }

        void BuildPlant(Vector3 pos)
        {
            var plant = new GameObject("Plant").transform;
            plant.SetParent(root, false);
            plant.localPosition = pos;
            if (TryModel("Plant", plant, Vector3.zero, Quaternion.identity) != null) return;
            Prim(PrimitiveType.Cylinder, "Pot", plant, new Vector3(0f, 0.25f, 0f), new Vector3(0.45f, 0.25f, 0.45f), MakeMat(new Color(0.7f, 0.38f, 0.25f)));
            Prim(PrimitiveType.Cylinder, "Soil", plant, new Vector3(0f, 0.5f, 0f), new Vector3(0.4f, 0.01f, 0.4f), MakeMat(new Color(0.2f, 0.13f, 0.08f)));
            var rng = new System.Random((int)(pos.x * 10 + pos.z * 100));
            for (int i = 0; i < 7; i++)
            {
                float a = i / 7f * Mathf.PI * 2f;
                var leafPos = new Vector3(Mathf.Cos(a) * 0.15f, 0.75f + (float)rng.NextDouble() * 0.5f, Mathf.Sin(a) * 0.15f);
                var g = Color.Lerp(new Color(0.15f, 0.45f, 0.2f), new Color(0.3f, 0.6f, 0.25f), (float)rng.NextDouble());
                Prim(PrimitiveType.Sphere, "Leaves", plant, leafPos, new Vector3(0.38f, 0.32f, 0.38f), MakeMat(g));
            }
        }

        void BuildPoster(Vector3 pos, float yRot, string text, Color color)
        {
            var poster = new GameObject("Poster").transform;
            poster.SetParent(root, false);
            poster.localPosition = pos;
            poster.localRotation = Quaternion.Euler(0f, yRot, 0f);
            // the poster's readable side faces local -z; the wall is behind it. Parchment with a coloured header band.
            BoxTex("Frame", poster, new Vector3(0f, 0f, 0.01f), new Vector3(1.1f, 1.4f, 0.03f), PixelArt.WoodPanel, Color.white, Vector2.one);
            BoxTex("Paper", poster, new Vector3(0f, 0f, -0.01f), new Vector3(0.96f, 1.26f, 0.01f), PixelArt.ParchmentTex, Color.white, new Vector2(1f, 1.3f));
            Box("Band", poster, new Vector3(0f, 0.52f, -0.017f), new Vector3(0.96f, 0.12f, 0.005f), Color.Lerp(color, PixelArt.WoodMid, 0.3f), false);
            var t = Text3D(poster, text, new Vector3(0f, -0.05f, -0.022f), Quaternion.identity, new Vector2(0.82f, 0.95f), 2.2f, PixelArt.Ink);
            t.fontStyle = FontStyles.Bold;
        }

        void BuildLights()
        {
            var sun = new GameObject("Window Light").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 0.3f;
            sun.color = new Color(1f, 0.8f, 0.55f);
            sun.shadows = LightShadows.None;
            sun.transform.rotation = Quaternion.Euler(40f, 20f, 0f);
            sun.transform.SetParent(root, true);

            // ring chandeliers with candles (after the reference reading room)
            var lampPositions = new[] { new Vector3(0f, 3.0f, 0f), new Vector3(0f, 3.0f, 4.2f), new Vector3(-4.5f, 3.0f, -1.2f), new Vector3(4.5f, 3.0f, -1.2f), new Vector3(-4.5f, 3.0f, 3.9f), new Vector3(4.5f, 3.0f, 3.9f) };
            var gold = MakeMat(PixelArt.GoldDark);
            var wax = MakeMat(PixelArt.Cream);
            for (int i = 0; i < lampPositions.Length; i++)
            {
                var p = lampPositions[i];
                var ch = new GameObject("Chandelier").transform;
                ch.SetParent(root, false);
                ch.localPosition = p;
                Prim(PrimitiveType.Cylinder, "Chain", ch, new Vector3(0f, 0.32f, 0f), new Vector3(0.02f, 0.3f, 0.02f), MakeMat(PixelArt.WoodDeep));
                const int seg = 12;
                const float r = 0.42f;
                for (int s = 0; s < seg; s++)
                {
                    float a = s * Mathf.PI * 2f / seg;
                    var piece = Prim(PrimitiveType.Cube, "Ring", ch, new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r), new Vector3(0.24f, 0.05f, 0.05f), gold);
                    piece.transform.localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg + 90f, 0f);
                }
                for (int s = 0; s < 4; s++)
                {
                    float a = s * Mathf.PI * 0.5f + Mathf.PI * 0.25f;
                    var arm = Prim(PrimitiveType.Cube, "Arm", ch, new Vector3(Mathf.Cos(a) * r * 0.5f, 0.12f, Mathf.Sin(a) * r * 0.5f), new Vector3(0.03f, 0.03f, r), gold);
                    arm.transform.localRotation = Quaternion.Euler(-15f, -a * Mathf.Rad2Deg + 90f, 0f);
                }
                var flicker = ch.gameObject.AddComponent<FireFlicker>();
                flicker.flames = new Transform[6];
                for (int c = 0; c < 6; c++)
                {
                    float a = c * Mathf.PI * 2f / 6f;
                    var cp = new Vector3(Mathf.Cos(a) * r, 0.1f, Mathf.Sin(a) * r);
                    Prim(PrimitiveType.Cylinder, "Candle", ch, cp, new Vector3(0.05f, 0.08f, 0.05f), wax);
                    flicker.flames[c] = Prim(PrimitiveType.Sphere, "Flame", ch, cp + new Vector3(0f, 0.12f, 0f), new Vector3(0.04f, 0.07f, 0.04f), MakeEmissive(PixelArt.Flame, 4f)).transform;
                }

                var l = new GameObject("Candle Light").AddComponent<Light>();
                l.type = LightType.Point;
                l.range = 6f;    // smaller range: fewer lights reach each object
                l.intensity = 4f;
                l.color = new Color(1f, 0.72f, 0.42f);
                l.shadows = LightShadows.None;   // a point-light shadow draws the room 6 more times each frame
                l.transform.SetParent(ch, false);
                l.transform.localPosition = new Vector3(0f, -0.1f, 0f);
                flicker.fireLight = l;
                flicker.baseIntensity = 3.6f;
                flicker.amount = 0.8f;
            }
        }

        void BuildPostProcessing()
        {
            var go = new GameObject("Post Processing");
            go.transform.SetParent(root, false);
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 10f;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();

            // Only override the parameters we set (overriding everything breaks Bloom's defaults).
            // Golden-hour grade to match the branding art: warm filter, lifted warm shadows, soft glow.
            var bloom = profile.Add<Bloom>();
            // threshold above 1 so normal-brightness text and paper don't glow (a glow halo blurs letters);
            // lamps, flames and the lantern are emissive (2-4) and still bloom
            bloom.threshold.Override(1.1f);
            bloom.intensity.Override(0.75f);
            bloom.scatter.Override(0.65f);
            bloom.tint.Override(new Color(1f, 0.82f, 0.55f));
            // cheaper glow: start from a smaller image (a quarter on phones and tablets)
            bloom.highQualityFiltering.Override(false);
            bool touch = TouchInput.Active || Application.isMobilePlatform;
            bloom.downscale.Override(touch ? BloomDownscaleMode.Quarter : BloomDownscaleMode.Half);

            var tone = profile.Add<Tonemapping>();
            tone.mode.Override(TonemappingMode.ACES);

            var wb = profile.Add<WhiteBalance>();
            wb.temperature.Override(12f);   // warm, but books, faces and clothes keep their own colours
            wb.tint.Override(4f);

            var color = profile.Add<ColorAdjustments>();
            color.postExposure.Override(0.6f);   // a little brighter: books and signs read better
            color.contrast.Override(14f);
            color.saturation.Override(0f);
            color.colorFilter.Override(new Color(1f, 0.95f, 0.86f));

            var smh = profile.Add<ShadowsMidtonesHighlights>();
            smh.shadows.Override(new Vector4(1f, 0.85f, 0.7f, 0.05f));
            smh.highlights.Override(new Vector4(1f, 0.95f, 0.8f, 0f));

            var vignette = profile.Add<Vignette>();
            vignette.intensity.Override(0.34f);
            vignette.smoothness.Override(0.5f);
            vignette.color.Override(new Color(0.18f, 0.08f, 0.02f));

            volume.sharedProfile = profile;
        }
    }
}

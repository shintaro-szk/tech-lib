using System.Collections.Generic;
using UnityEngine;

namespace TechLib
{
    /// <summary>
    /// Generates every pixel-art texture, UI frame and icon in code, in one warm "golden library" palette
    /// (see the branding reference art in Resources/Art). Results are cached.
    /// </summary>
    public static class PixelArt
    {
        // ---------- palette ----------
        public static readonly Color Outline = Hex("1e1108");
        public static readonly Color WoodDeep = Hex("2e1a0c");
        public static readonly Color WoodDark = Hex("4a2a12");
        public static readonly Color WoodMid = Hex("6e4220");
        public static readonly Color WoodLight = Hex("9a6232");
        public static readonly Color WoodRim = Hex("c08245");
        public static readonly Color Gold = Hex("f2b84b");
        public static readonly Color GoldDark = Hex("b07a28");
        public static readonly Color Cream = Hex("f6dfa8");
        public static readonly Color Parchment = Hex("e9cf98");
        public static readonly Color ParchmentDark = Hex("c9a66a");
        public static readonly Color Ink = Hex("3a2210");
        public static readonly Color Red = Hex("8e2418");
        public static readonly Color RedDark = Hex("5c140e");
        public static readonly Color Green = Hex("2f5a32");
        public static readonly Color GreenLight = Hex("6f9a3a");
        public static readonly Color Teal = Hex("23565c");
        public static readonly Color Plum = Hex("5a2848");
        public static readonly Color Navy = Hex("26304e");
        public static readonly Color Glow = Hex("ffd66b");
        public static readonly Color Flame = Hex("ff9a2e");

        static readonly Color[] SpineColors = { Red, RedDark, Green, Teal, Plum, Navy, WoodLight, Hex("c79a4a"), Hex("d9c08a"), Hex("7a3a1a") };

        static readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

        public static Color Hex(string hex)
        {
            Color c;
            ColorUtility.TryParseHtmlString("#" + hex, out c);
            return c;
        }

        static Texture2D NewTex(int w, int h, bool repeat = true)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.filterMode = FilterMode.Point;
            t.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            return t;
        }

        static Texture2D Cached(string key, System.Func<Texture2D> make)
        {
            Texture2D t;
            if (!textures.TryGetValue(key, out t) || t == null)
            {
                t = make();
                t.name = key;
                t.Apply(false, false);
                textures[key] = t;
            }
            return t;
        }

        static readonly Dictionary<Texture2D, Texture2D> worldCopies = new Dictionary<Texture2D, Texture2D>();

        /// <summary>
        /// The version of a pixel texture for 3D surfaces: 4 times larger (each texel becomes a 4 x 4 block),
        /// with mipmaps, trilinear filtering and anisotropic filtering. Up close it still looks like crisp pixel art;
        /// far away and at flat angles it averages smoothly, so book spines and floor planks do not shimmer,
        /// flicker or pop in and out while the player moves. UI sprites keep the plain point-filtered texture.
        /// </summary>
        public static Texture2D ForWorld(Texture2D src)
        {
            if (src == null || !src.isReadable) return src;
            Texture2D t;
            if (worldCopies.TryGetValue(src, out t) && t != null) return t;
            const int up = 4;
            int w = src.width, h = src.height;
            var srcPx = src.GetPixels32();
            var px = new Color32[w * up * h * up];
            for (int y = 0; y < h * up; y++)
            {
                int sy = y / up;
                for (int x = 0; x < w * up; x++) px[y * w * up + x] = srcPx[sy * w + x / up];
            }
            t = new Texture2D(w * up, h * up, TextureFormat.RGBA32, true)
            {
                name = src.name + "_world",
                wrapMode = src.wrapMode,
                filterMode = FilterMode.Trilinear,
                anisoLevel = 4,
                mipMapBias = -0.3f   // a little sharper at mid distance
            };
            t.SetPixels32(px);
            t.Apply(true, true);
            worldCopies[src] = t;
            return t;
        }

        static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1274126177;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xffff) / 65535f;
            }
        }

        static Color Shade(Color c, float f) { return new Color(c.r * f, c.g * f, c.b * f, c.a); }

        // ---------- surface textures ----------

        /// <summary>Neutral pixel grain, tinted by the material color. Gives every surface a hand-pixeled feel.</summary>
        public static Texture2D Grain
        {
            get
            {
                return Cached("grain", () =>
                {
                    var t = NewTex(16, 16);
                    for (int y = 0; y < 16; y++)
                        for (int x = 0; x < 16; x++)
                        {
                            float n = Hash(x, y, 1);
                            float v = n < 0.12f ? 0.84f : n > 0.9f ? 1.08f : 0.96f;
                            if ((x + y * 3) % 7 == 0) v *= 0.95f;
                            t.SetPixel(x, y, new Color(v, v, v, 1f));
                        }
                    return t;
                });
            }
        }

        public static Texture2D Planks
        {
            get
            {
                return Cached("planks", () =>
                {
                    var t = NewTex(32, 32);
                    for (int row = 0; row < 4; row++)
                    {
                        int offset = (row % 2) * 13;
                        for (int y = row * 8; y < row * 8 + 8; y++)
                            for (int x = 0; x < 32; x++)
                            {
                                int plank = ((x + offset) / 16) % 2;
                                Color baseC = Color.Lerp(WoodMid, WoodLight, 0.25f + 0.35f * Hash(row, plank, 3));
                                float grain = Mathf.Sin((x + offset) * 0.7f + Hash(row, plank, 9) * 6f + (y % 8) * 1.3f);
                                Color c = Shade(baseC, grain > 0.85f ? 0.86f : 1f);
                                if (y % 8 == 7) c = WoodDeep;                       // seam between rows
                                else if ((x + offset) % 16 == 0) c = Shade(WoodDark, 1.1f); // plank end
                                else if (y % 8 == 0) c = Shade(baseC, 1.12f);       // top highlight
                                t.SetPixel(x, y, c);
                            }
                    }
                    return t;
                });
            }
        }

        public static Texture2D WoodPanel
        {
            get
            {
                return Cached("woodpanel", () =>
                {
                    var t = NewTex(32, 32);
                    for (int y = 0; y < 32; y++)
                        for (int x = 0; x < 32; x++)
                        {
                            bool frame = x < 3 || y < 3 || x > 28 || y > 28;
                            Color c = frame ? WoodMid : WoodDark;
                            float g = Mathf.Sin(y * 0.9f + Mathf.Sin(x * 0.4f) * 2f);
                            if (!frame && g > 0.8f) c = Shade(c, 0.85f);
                            if (x == 3 || y == 28) c = WoodDeep;         // inner shadow
                            if (x == 28 || y == 3) c = Shade(WoodMid, 1.15f); // inner highlight
                            if (x == 0 || y == 0) c = Shade(WoodLight, 1.0f);
                            if (x == 31 || y == 31) c = WoodDeep;
                            t.SetPixel(x, y, c);
                        }
                    return t;
                });
            }
        }

        public static Texture2D Plaster
        {
            get
            {
                return Cached("plaster", () =>
                {
                    var t = NewTex(32, 32);
                    Color a = Hex("e2c48c"), b = Hex("d4b27a");
                    for (int y = 0; y < 32; y++)
                        for (int x = 0; x < 32; x++)
                        {
                            // faint damask diamonds
                            int dx = Mathf.Abs((x % 16) - 8), dy = Mathf.Abs((y % 16) - 8);
                            Color c = (dx + dy == 6 || dx + dy == 2) ? b : a;
                            if (Hash(x, y, 5) > 0.93f) c = Shade(c, 0.94f);
                            t.SetPixel(x, y, c);
                        }
                    return t;
                });
            }
        }

        public static Texture2D Stone
        {
            get
            {
                return Cached("stone", () =>
                {
                    var t = NewTex(32, 32);
                    Color s = Hex("b8925e"), m = Hex("6a4a2a");
                    for (int y = 0; y < 32; y++)
                        for (int x = 0; x < 32; x++)
                        {
                            int row = y / 8;
                            int ox = (row % 2) * 8;
                            bool mortar = y % 8 == 0 || (x + ox) % 16 == 0;
                            Color c = mortar ? m : Shade(s, 0.88f + Hash((x + ox) / 16, row, 11) * 0.2f);
                            if (!mortar && y % 8 == 1) c = Shade(c, 1.1f);
                            if (!mortar && Hash(x, y, 4) > 0.9f) c = Shade(c, 0.9f);
                            t.SetPixel(x, y, c);
                        }
                    return t;
                });
            }
        }

        public static Texture2D Carpet
        {
            get
            {
                return Cached("carpet", () =>
                {
                    var t = NewTex(32, 32);
                    for (int y = 0; y < 32; y++)
                        for (int x = 0; x < 32; x++)
                        {
                            int dx = Mathf.Abs((x % 16) - 8), dy = Mathf.Abs((y % 16) - 8);
                            int d = dx + dy;
                            Color c = Red;
                            if (d == 7) c = GoldDark;
                            else if (d == 3) c = Gold;
                            else if (d < 2) c = Hex("d06a2a");
                            else if ((x + y) % 2 == 0 && d > 7) c = RedDark;
                            t.SetPixel(x, y, c);
                        }
                    return t;
                });
            }
        }

        public static Texture2D CarpetBorder
        {
            get
            {
                return Cached("carpetborder", () =>
                {
                    var t = NewTex(16, 16);
                    for (int y = 0; y < 16; y++)
                        for (int x = 0; x < 16; x++)
                        {
                            Color c = (x % 4 == 0 || y % 4 == 0) ? GoldDark : Gold;
                            if ((x / 4 + y / 4) % 2 == 0 && x % 4 != 0 && y % 4 != 0) c = Hex("d9963a");
                            t.SetPixel(x, y, c);
                        }
                    return t;
                });
            }
        }

        /// <summary>A shelf row of book spines, like the reference art. Height 32 px = one shelf row.</summary>
        public static Texture2D BookRow(int seed)
        {
            return Cached("bookrow" + seed, () =>
            {
                var t = NewTex(64, 32);
                for (int y = 0; y < 32; y++)
                    for (int x = 0; x < 64; x++)
                        t.SetPixel(x, y, Outline);
                int px = 0;
                int i = 0;
                while (px < 64)
                {
                    int w = 2 + (int)(Hash(i, seed, 21) * 4f);
                    int h = 22 + (int)(Hash(i, seed, 22) * 9f);
                    if (px + w > 64) w = 64 - px;
                    Color c = SpineColors[(int)(Hash(i, seed, 23) * SpineColors.Length) % SpineColors.Length];
                    bool lean = Hash(i, seed, 24) > 0.94f;
                    for (int x = px; x < px + w; x++)
                        for (int y = 0; y < h; y++)
                        {
                            int lx = x - px;
                            Color s = c;
                            if (lx == 0) s = Shade(c, 1.25f);            // highlight edge
                            else if (lx == w - 1) s = Shade(c, 0.7f);    // shadow edge
                            if (y == h - 4 || y == 4) s = Gold;          // gold bands
                            if (y == h - 6 && w > 2) s = GoldDark;
                            if (lean && y > h - 3) s = Outline;
                            t.SetPixel(x, y, s);
                        }
                    px += w + (Hash(i, seed, 25) > 0.85f ? 1 : 0);
                    i++;
                }
                return t;
            });
        }

        public static Texture2D BookCover(Color color)
        {
            return Cached("cover" + ColorUtility.ToHtmlStringRGB(color), () =>
            {
                var t = NewTex(16, 32, false);
                for (int y = 0; y < 32; y++)
                    for (int x = 0; x < 16; x++)
                    {
                        Color c = color;
                        if (x == 0 || y == 0 || x == 15 || y == 31) c = Shade(color, 0.6f);
                        else if (x == 1) c = Shade(color, 1.25f);
                        if ((y == 5 || y == 26) && x > 1 && x < 15) c = Gold;
                        if ((y == 6 || y == 25) && x > 1 && x < 15) c = GoldDark;
                        if (y > 10 && y < 21 && x > 3 && x < 12 && (x == 4 || x == 11 || y == 11 || y == 20)) c = Gold;
                        t.SetPixel(x, y, c);
                    }
                return t;
            });
        }

        public static Texture2D ParchmentTex
        {
            get
            {
                return Cached("parchment", () =>
                {
                    var t = NewTex(32, 32);
                    for (int y = 0; y < 32; y++)
                        for (int x = 0; x < 32; x++)
                        {
                            float n = Hash(x / 2, y / 2, 31);
                            Color c = n > 0.8f ? Shade(Parchment, 0.95f) : Parchment;
                            if (Hash(x, y, 32) > 0.97f) c = ParchmentDark;
                            t.SetPixel(x, y, c);
                        }
                    return t;
                });
            }
        }

        public static Texture2D Leaves
        {
            get
            {
                return Cached("leaves", () =>
                {
                    var t = NewTex(16, 16);
                    for (int y = 0; y < 16; y++)
                        for (int x = 0; x < 16; x++)
                        {
                            float n = Hash(x / 2, y / 2, 41);
                            Color c = n > 0.66f ? GreenLight : n > 0.3f ? Green : Hex("1d3a20");
                            t.SetPixel(x, y, c);
                        }
                    return t;
                });
            }
        }

        /// <summary>Golden-hour sky through a window: warm gradient with soft tree silhouettes.</summary>
        public static Texture2D WindowSky
        {
            get
            {
                return Cached("windowsky", () =>
                {
                    var t = NewTex(16, 32, false);
                    for (int y = 0; y < 32; y++)
                        for (int x = 0; x < 16; x++)
                        {
                            float k = y / 31f;
                            Color c = Color.Lerp(Hex("ffcf6a"), Hex("fff2c4"), k);
                            float tree = 6f + Mathf.Sin(x * 0.9f) * 2f + Hash(x, 0, 51) * 2f;
                            if (y < tree) c = Color.Lerp(Hex("d9a248"), Hex("e8b860"), y / tree);
                            if (Hash(x, y, 52) > 0.95f && y > tree) c = Hex("fff8dc");
                            t.SetPixel(x, y, c);
                        }
                    return t;
                });
            }
        }

        // ---------- UI sprites (9-slice) ----------

        static Sprite SlicedSprite(string key, int size, int border, System.Action<Texture2D> draw)
        {
            Sprite s;
            if (sprites.TryGetValue(key, out s) && s != null) return s;
            var t = NewTex(size, size, false);
            draw(t);
            t.Apply(false, false);
            t.name = key;
            s = Sprite.Create(t, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
            s.name = key;
            sprites[key] = s;
            return s;
        }

        /// <summary>Wood frame like the reference buttons: dark outline, warm rim, beveled board.</summary>
        public static Sprite WoodFrame(int state)   // 0 normal, 1 hover, 2 pressed, 3 disabled
        {
            return SlicedSprite("woodframe" + state, 24, 7, t =>
            {
                Color board = state == 1 ? Hex("7a4a22") : state == 2 ? Hex("3a2010") : state == 3 ? Hex("3d3026") : Hex("5a3418");
                Color rim = state == 1 ? Hex("e0a058") : state == 3 ? Hex("7a6a58") : WoodRim;
                for (int y = 0; y < 24; y++)
                    for (int x = 0; x < 24; x++)
                    {
                        int e = Mathf.Min(Mathf.Min(x, y), Mathf.Min(23 - x, 23 - y));
                        bool corner = (x < 2 || x > 21) && (y < 2 || y > 21);
                        Color c;
                        if (corner && e == 0) c = Color.clear;
                        else if (e == 0) c = Outline;
                        else if (e == 1) c = y > 11 ? Shade(rim, 1.1f) : rim;
                        else if (e == 2) c = Shade(rim, 0.75f);
                        else if (e == 3) c = WoodDeep;
                        else if (e == 4) c = Shade(board, state == 2 ? 0.8f : 1.2f);
                        else c = Shade(board, (y % 5 == 2 && Hash(x, y, 61) > 0.4f) ? 0.88f : 1f);
                        t.SetPixel(x, y, c);
                    }
            });
        }

        public static Sprite ParchmentFrame
        {
            get
            {
                return SlicedSprite("parchmentframe", 24, 7, t =>
                {
                    for (int y = 0; y < 24; y++)
                        for (int x = 0; x < 24; x++)
                        {
                            int e = Mathf.Min(Mathf.Min(x, y), Mathf.Min(23 - x, 23 - y));
                            bool corner = (x < 2 || x > 21) && (y < 2 || y > 21);
                            Color c;
                            if (corner && e == 0) c = Color.clear;
                            else if (e == 0) c = Outline;
                            else if (e == 1) c = WoodRim;
                            else if (e == 2) c = WoodMid;
                            else if (e == 3) c = WoodDeep;
                            else if (e == 4) c = ParchmentDark;
                            else c = Hash(x, y, 71) > 0.92f ? Shade(Parchment, 0.95f) : Parchment;
                            t.SetPixel(x, y, c);
                        }
                });
            }
        }

        public static Sprite Trough
        {
            get
            {
                return SlicedSprite("trough", 12, 4, t =>
                {
                    for (int y = 0; y < 12; y++)
                        for (int x = 0; x < 12; x++)
                        {
                            int e = Mathf.Min(Mathf.Min(x, y), Mathf.Min(11 - x, 11 - y));
                            t.SetPixel(x, y, e == 0 ? Outline : e == 1 ? WoodDeep : Hex("24140a"));
                        }
                });
            }
        }

        public static Sprite GoldFill
        {
            get
            {
                return SlicedSprite("goldfill", 12, 4, t =>
                {
                    for (int y = 0; y < 12; y++)
                        for (int x = 0; x < 12; x++)
                        {
                            int e = Mathf.Min(Mathf.Min(x, y), Mathf.Min(11 - x, 11 - y));
                            Color c = y > 7 ? Hex("ffd77a") : y < 4 ? GoldDark : Gold;
                            t.SetPixel(x, y, e == 0 ? Outline : c);
                        }
                });
            }
        }

        // ---------- icons (drawn from character grids) ----------

        static readonly Dictionary<char, Color> IconPalette = new Dictionary<char, Color>
        {
            { 'k', Outline }, { 'y', Glow }, { 'o', Flame }, { 'w', Cream }, { 'r', Red }, { 'R', RedDark },
            { 'g', GreenLight }, { 'G', Green }, { 't', Teal }, { 'b', WoodLight }, { 'B', WoodDark },
            { 'd', Gold }, { 'D', GoldDark }, { 'p', Parchment }, { 's', Hex("8a8a8a") }, { 'n', Navy },
        };

        static Sprite Icon(string key, string[] rows)
        {
            Sprite s;
            if (sprites.TryGetValue(key, out s) && s != null) return s;
            int h = rows.Length, w = rows[0].Length;
            var t = NewTex(w, h, false);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    char ch = x < rows[h - 1 - y].Length ? rows[h - 1 - y][x] : '.';
                    Color c;
                    t.SetPixel(x, y, IconPalette.TryGetValue(ch, out c) ? c : Color.clear);
                }
            t.Apply(false, false);
            s = Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
            s.name = key;
            sprites[key] = s;
            return s;
        }

        public static Sprite Lantern
        {
            get
            {
                return Icon("lantern", new[]
                {
                    "....kk....",
                    "...k..k...",
                    "..kkkkkk..",
                    ".kBBBBBBk.",
                    "kkkkkkkkkk",
                    "kByyyyyyBk",
                    "kByyooyyBk",
                    "kByoyyoyBk",
                    "kByyooyyBk",
                    "kByyyyyyBk",
                    "kkkkkkkkkk",
                    ".kBBBBBBk.",
                    "..kkkkkk..",
                });
            }
        }

        public static Sprite Books
        {
            get
            {
                return Icon("books", new[]
                {
                    ".kkk.......",
                    ".krk.kkk...",
                    ".krk.ktk.kk",
                    ".kdk.kdkkGk",
                    ".krk.ktkkGk",
                    ".krk.ktkkdk",
                    ".kdk.kdkkGk",
                    ".krk.ktkkGk",
                    ".krkkktkkGk",
                    "kkkkkkkkkkk",
                });
            }
        }

        public static Sprite Ivy
        {
            get
            {
                return Icon("ivy", new[]
                {
                    "..gg........",
                    ".gGGg..gg...",
                    ".gGGgggGGg..",
                    "..gg.GgGGgg.",
                    "...GG.ggg.G.",
                    "..gGGg..G...",
                    ".gGGGg.gGg..",
                    "..ggg..gGGg.",
                    "........gg..",
                });
            }
        }

        public static Sprite Coin
        {
            get
            {
                return Icon("coin", new[]
                {
                    "..kkkk..",
                    ".kddddk.",
                    "kdyddDdk",
                    "kdyDdDdk",
                    "kdyDdDdk",
                    "kddddDdk",
                    ".kDDDDk.",
                    "..kkkk..",
                });
            }
        }

        public static Sprite Trophy
        {
            get
            {
                return Icon("trophy", new[]
                {
                    "kkkkkkkkkkk",
                    "kdkdyyydkdk",
                    "kdkdyddDkdk",
                    ".kkddddDkk.",
                    "...kdddDk..",
                    "....kddk...",
                    ".....kk....",
                    "....kddk...",
                    "...kDDDDk..",
                    "...kkkkkk..",
                });
            }
        }

        public static Sprite OpenBook
        {
            get
            {
                return Icon("openbook", new[]
                {
                    "..kkkk....kkkk..",
                    ".kwwwwkkkkwwwwk.",
                    "kwwwwwwkkwwwwwwk",
                    "kwbbbbwkkwbbbbwk",
                    "kwwwwwwkkwwwwwwk",
                    "kwbbbwwkkwbbbbwk",
                    "kwwwwwwkkwwwwwwk",
                    "kwbbbbwkkwbbbwwk",
                    "kwwwwwwkkwwwwwwk",
                    "krrrrrrkkrrrrrrk",
                    ".kRRRRRkkRRRRRk.",
                    "..kkkkk..kkkkk..",
                });
            }
        }
    }
}

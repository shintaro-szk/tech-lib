using System.Collections.Generic;
using UnityEngine;

namespace TechLib
{
    /// <summary>
    /// Pixel-art textures for the patrons: a 16 x 16 face (open and closed eyes), the front of the top
    /// (collar, buttons, school patch, hoodie pocket...) and all-over cloth patterns. Results are cached.
    /// </summary>
    public static class CharacterArt
    {
        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();
        const int S = 16;

        static Texture2D Make(string key, System.Action<Color[]> paint)
        {
            Texture2D t;
            if (cache.TryGetValue(key, out t) && t != null) return t;
            var px = new Color[S * S];
            paint(px);
            t = new Texture2D(S, S, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = key };
            t.SetPixels(px);
            t.Apply(false, false);
            cache[key] = t;
            return t;
        }

        static void Set(Color[] px, int x, int y, Color c) { if (x >= 0 && x < S && y >= 0 && y < S) px[y * S + x] = c; }
        static void Fill(Color[] px, Color c) { for (int i = 0; i < px.Length; i++) px[i] = c; }
        static void Rect(Color[] px, int x0, int y0, int x1, int y1, Color c) { for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) Set(px, x, y, c); }
        static Color Mul(Color c, float f) { return new Color(c.r * f, c.g * f, c.b * f, 1f); }
        static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1274126177;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xffff) / 65535f;
            }
        }

        static void Grain(Color[] px, Color baseColor, int seed, float strength = 0.95f)
        {
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float n = Hash(x, y, seed);
                    px[y * S + x] = Mul(baseColor, n < 0.1f ? strength : 1f);
                }
        }

        // ---------- face ----------

        /// <summary>Front of the head: eyes, brows, nose, mouth and per-character details. y = 0 is the chin.</summary>
        public static Texture2D Face(PatronCharacter c, bool blink)
        {
            return Make("face_" + c.Name + (blink ? "_b" : "_o"), px =>
            {
                Color skin = c.Skin;
                Color shadow = Mul(skin, 0.86f);
                Color ink = PixelArt.Hex("1a100a");
                Color brow = Mul(c.HairColor, c.HairColor.grayscale > 0.6f ? 0.75f : 1f);
                Grain(px, skin, 3, 0.97f);
                // soft jaw shading
                for (int x = 0; x < S; x++) { Set(px, x, 0, shadow); }
                Set(px, 0, 1, shadow); Set(px, 15, 1, shadow);

                // eyes (x 4-5 and 10-11)
                int[] ex = { 4, 10 };
                foreach (int x0 in ex)
                {
                    if (blink)
                    {
                        Set(px, x0, 6, ink); Set(px, x0 + 1, 6, ink);
                    }
                    else
                    {
                        Set(px, x0, 7, Color.white); Set(px, x0 + 1, 7, ink);
                        Set(px, x0, 6, ink); Set(px, x0 + 1, 6, ink);
                        if (c.Girl) { Set(px, x0 - (x0 < 8 ? 1 : -2), 8, ink); }   // lash flick on the outer corner
                    }
                    // brows
                    Set(px, x0, 9, brow); Set(px, x0 + 1, 9, brow);
                    if (!c.Girl) Set(px, x0 + (x0 < 8 ? -1 : 2), 9, brow);
                }

                // nose and mouth
                Set(px, 7, 4, shadow); Set(px, 8, 4, Mul(skin, 0.8f));
                Color lip = c.Girl ? PixelArt.Hex("b2454e") : PixelArt.Hex("7a3328");
                Rect(px, 6, 2, 9, 2, lip);
                Set(px, 5, 3, lip); Set(px, 10, 3, lip);   // smile corners

                if (c.Has(Prop.Blush)) { Set(px, 3, 4, PixelArt.Hex("e58a7f")); Set(px, 12, 4, PixelArt.Hex("e58a7f")); }
                if (c.Has(Prop.Wrinkles)) { Set(px, 2, 7, shadow); Set(px, 13, 7, shadow); Set(px, 5, 1, shadow); Set(px, 10, 1, shadow); }

                if (c.Has(Prop.Beard))
                {
                    Color beard = c.HairColor;
                    for (int y = 0; y <= 3; y++)
                        for (int x = 2; x <= 13; x++)
                        {
                            bool mouth = y == 2 && x >= 6 && x <= 9;
                            if (!mouth && (y < 3 || x < 5 || x > 10)) Set(px, x, y, Mul(beard, Hash(x, y, 9) > 0.5f ? 1f : 0.85f));
                        }
                    Rect(px, 6, 3, 9, 3, beard);   // moustache
                }

                if (c.Has(Prop.Glasses))
                {
                    Color frame = c.Girl ? PixelArt.Hex("5a2848") : PixelArt.Hex("1a1a1a");
                    foreach (int x0 in ex)
                    {
                        for (int x = x0 - 1; x <= x0 + 2; x++) { Set(px, x, 5, frame); Set(px, x, 8, frame); }
                        Set(px, x0 - 1, 6, frame); Set(px, x0 - 1, 7, frame); Set(px, x0 + 2, 6, frame); Set(px, x0 + 2, 7, frame);
                    }
                    Set(px, 7, 7, frame); Set(px, 8, 7, frame);
                }
            });
        }

        // ---------- clothes ----------

        /// <summary>All-over cloth for the sides, back and sleeves: plaid, knit, floral or plain grain.</summary>
        public static Texture2D Cloth(TopStyle top, Color color)
        {
            return Make("cloth_" + top + "_" + ColorUtility.ToHtmlStringRGB(color), px => PaintCloth(px, top, color));
        }

        static void PaintCloth(Color[] px, TopStyle top, Color color)
        {
            switch (top)
            {
                case TopStyle.Flannel:
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                        {
                            bool v = x % 8 < 2, h = y % 8 < 2, thin = x % 8 == 5 || y % 8 == 5;
                            Color c = color;
                            if (v && h) c = Mul(color, 0.45f);
                            else if (v || h) c = Mul(color, 0.62f);
                            else if (thin) c = Color.Lerp(color, PixelArt.Hex("e8d9b0"), 0.45f);
                            px[y * S + x] = c;
                        }
                    break;
                case TopStyle.Cardigan:
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                            px[y * S + x] = Mul(color, ((x + (y % 2)) % 2 == 0) ? 1f : 0.88f);
                    break;
                case TopStyle.Dress:
                    Grain(px, color, 5);
                    for (int i = 0; i < 12; i++)
                    {
                        int x = (int)(Hash(i, 1, 21) * S), y = (int)(Hash(i, 2, 21) * S);
                        Color petal = i % 2 == 0 ? PixelArt.Hex("f2e2b8") : PixelArt.Hex("e88a9a");
                        Set(px, x, y, petal); Set(px, x + 1, y, Mul(petal, 0.85f));
                    }
                    break;
                default:
                    Grain(px, color, 7);
                    break;
            }
        }

        /// <summary>Front of the torso, with the style's collar, buttons, patch, pocket or lapels. y = 0 is the waist.</summary>
        public static Texture2D TopFront(PatronCharacter c)
        {
            return Make("front_" + c.Name, px =>
            {
                Color col = c.TopColor;
                Color dark = Mul(col, 0.72f);
                Color line = Mul(col, 0.55f);
                PaintCloth(px, c.Top, col);
                switch (c.Top)
                {
                    case TopStyle.Polo:
                    case TopStyle.CompanyPolo:
                        // collar wings and placket with two buttons
                        Rect(px, 3, 14, 6, 15, Mul(col, 0.93f)); Rect(px, 9, 14, 12, 15, Mul(col, 0.93f));
                        Set(px, 3, 13, line); Set(px, 4, 13, line); Set(px, 11, 13, line); Set(px, 12, 13, line);
                        Set(px, 7, 15, c.Skin); Set(px, 8, 15, c.Skin);
                        Rect(px, 7, 9, 8, 14, dark);
                        Set(px, 7, 12, PixelArt.Hex("d8d0c0")); Set(px, 7, 10, PixelArt.Hex("d8d0c0"));
                        if (c.Top == TopStyle.Polo)
                        {
                            // school patch: navy shield with a gold dot
                            Rect(px, 10, 9, 12, 11, PixelArt.Hex("1f2a4a")); Set(px, 11, 10, PixelArt.Hex("f2b84b")); Set(px, 11, 8, PixelArt.Hex("1f2a4a"));
                        }
                        else
                        {
                            // company logo: small white bracket mark
                            Set(px, 10, 10, Color.white); Set(px, 11, 11, Color.white); Set(px, 11, 9, Color.white); Set(px, 12, 10, Color.white);
                        }
                        // pants line hint at the waist
                        Rect(px, 0, 0, 15, 0, Mul(col, 0.85f));
                        break;
                    case TopStyle.Blouse:
                        // rounded collar and a school ribbon
                        Rect(px, 4, 14, 11, 15, Mul(col, 0.94f));
                        Set(px, 4, 13, line); Set(px, 11, 13, line); Set(px, 5, 13, line); Set(px, 10, 13, line);
                        Set(px, 7, 15, c.Skin); Set(px, 8, 15, c.Skin);
                        Color ribbon = c.BottomColor;
                        Rect(px, 6, 12, 9, 13, ribbon); Set(px, 7, 11, ribbon); Set(px, 8, 11, ribbon); Set(px, 7, 10, ribbon); Set(px, 8, 9, ribbon);
                        Set(px, 7, 13, Mul(ribbon, 1.3f));
                        break;
                    case TopStyle.Cardigan:
                        // open front over a cream blouse, with buttons on the edge
                        Rect(px, 6, 0, 9, 15, PixelArt.Hex("efe6d2"));
                        Set(px, 7, 15, c.Skin); Set(px, 8, 15, c.Skin); Set(px, 7, 14, c.Skin);
                        for (int y = 2; y < 14; y += 3) Set(px, 5, y, PixelArt.Hex("e8d9b0"));
                        for (int y = 0; y < S; y++) { Set(px, 5, y, y % 3 == 2 ? PixelArt.Hex("e8d9b0") : line); Set(px, 10, y, line); }
                        break;
                    case TopStyle.Hoodie:
                        // hood rim, drawstrings and kangaroo pocket
                        Rect(px, 3, 14, 12, 15, dark);
                        Set(px, 7, 15, c.Skin); Set(px, 8, 15, c.Skin);
                        for (int y = 9; y <= 13; y++) { Set(px, 6, y, PixelArt.Hex("e8e4dc")); Set(px, 9, y, PixelArt.Hex("e8e4dc")); }
                        Rect(px, 3, 2, 12, 6, Mul(col, 0.9f));
                        for (int x = 3; x <= 12; x++) Set(px, x, 6, line);
                        for (int y = 2; y <= 6; y++) { Set(px, 3, y, line); Set(px, 12, y, line); }
                        Rect(px, 0, 0, 15, 1, dark);   // ribbed hem
                        break;
                    case TopStyle.Flannel:
                        Rect(px, 7, 0, 8, 13, Mul(col, 0.5f));
                        for (int y = 2; y < 14; y += 3) Set(px, 7, y, PixelArt.Hex("e8d9b0"));
                        Rect(px, 3, 14, 6, 15, Mul(col, 0.6f)); Rect(px, 9, 14, 12, 15, Mul(col, 0.6f));
                        Set(px, 7, 15, c.Skin); Set(px, 8, 15, c.Skin); Set(px, 7, 14, PixelArt.Hex("2a2b30")); Set(px, 8, 14, PixelArt.Hex("2a2b30"));
                        break;
                    case TopStyle.Blazer:
                        // white shirt and a tie in the V of the lapels
                        for (int y = 6; y < S; y++)
                        {
                            int half = (y - 6) / 2;
                            for (int x = 7 - half; x <= 8 + half; x++) Set(px, x, y, PixelArt.Hex("eeeae2"));
                            Set(px, 7 - half - 1, y, line); Set(px, 8 + half + 1, y, line);
                        }
                        Rect(px, 7, 7, 8, 14, PixelArt.Hex("8e2418")); Set(px, 7, 15, PixelArt.Hex("8e2418")); Set(px, 8, 15, PixelArt.Hex("8e2418"));
                        Set(px, 7, 4, PixelArt.Hex("c9a66a")); Set(px, 7, 2, PixelArt.Hex("c9a66a"));
                        Rect(px, 11, 10, 13, 10, line);   // breast pocket
                        break;
                    case TopStyle.Dress:
                        Rect(px, 6, 14, 9, 15, c.Skin); Set(px, 7, 13, c.Skin); Set(px, 8, 13, c.Skin);
                        Rect(px, 0, 1, 15, 1, Mul(col, 0.6f));   // belt
                        Set(px, 7, 1, PixelArt.Hex("f2b84b"));
                        break;
                    case TopStyle.Shirt:
                        Rect(px, 6, 15, 9, 15, c.Skin); Set(px, 5, 15, line); Set(px, 10, 15, line);
                        // printed store logo: a little shop awning
                        Rect(px, 5, 8, 10, 9, PixelArt.Hex("f2b84b")); Rect(px, 6, 6, 9, 7, PixelArt.Hex("eeeae2"));
                        Set(px, 5, 9, PixelArt.Hex("8e2418")); Set(px, 7, 9, PixelArt.Hex("8e2418")); Set(px, 9, 9, PixelArt.Hex("8e2418"));
                        break;
                }
            });
        }
    }
}

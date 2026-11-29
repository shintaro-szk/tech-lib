using UnityEngine;

namespace TechLib
{
    public enum Accessory { Backpack, Glasses, Badge, Hat }

    /// <summary>A kind of library visitor: how they talk, what they look like and how tricky their questions are.</summary>
    public class PatronProfile
    {
        public string Label;
        public string[] Openers;
        public Color Outfit;
        public Accessory Accessory;
        public float EarlyWeight;   // chance weight at the start of the game
        public float LateWeight;    // chance weight near the end of the content
        public bool PrefersHardQuestions;
    }

    /// <summary>Patron names grouped so a patron's name always matches how they look.</summary>
    public static class PatronNames
    {
        public static readonly string[] Boys =
            { "Shintaro", "Paul", "Sean", "Vincent", "Nicolai", "Marco", "Daniel", "Kenji", "Rafael", "Lucas", "Adrian", "Miguel" };
        public static readonly string[] Girls =
            { "Stephanie", "Grace", "Trixy", "Mae", "Anne", "Jhamille", "Sofia", "Clara", "Bianca", "Nina", "Hana", "Isabel" };

        /// <summary>Roughly half of the patrons are girls; the same seed always gives the same answer.</summary>
        public static bool IsGirl(int seed)
        {
            return new System.Random(seed * 13 + 5).Next(2) == 1;
        }

        /// <summary>
        /// Spreads neighbouring seeds (topic 0, 1, 2...) far apart. System.Random gives nearly the same first
        /// values for nearby seeds, which made every patron look alike; a scrambled seed gives real variety.
        /// </summary>
        public static int Scramble(int seed)
        {
            unchecked
            {
                uint h = (uint)seed;
                h ^= h >> 16; h *= 0x7feb352dU;
                h ^= h >> 15; h *= 0x846ca68bU;
                h ^= h >> 16;
                return (int)(h & 0x7fffffff);
            }
        }

        public static string For(bool girl, int seed)
        {
            var list = girl ? Girls : Boys;
            return list[((seed % list.Length) + list.Length) % list.Length];
        }
    }

    public static class PatronProfiles
    {
        public static readonly PatronProfile[] All =
        {
            new PatronProfile
            {
                Label = "Student", Accessory = Accessory.Backpack, Outfit = new Color(0.25f, 0.55f, 0.9f),
                EarlyWeight = 4f, LateWeight = 2f,
                Openers = new[] { "Hi! It's for my class project.", "Hello! I have a quiz tomorrow.", "Hey! Our teacher asked us to research this." }
            },
            new PatronProfile
            {
                Label = "Curious Visitor", Accessory = Accessory.Hat, Outfit = new Color(0.9f, 0.6f, 0.25f),
                EarlyWeight = 3f, LateWeight = 1f,
                Openers = new[] { "Excuse me, I've always wondered about this.", "Hello! Just curious, really.", "Hi there! Something I keep hearing about:" }
            },
            new PatronProfile
            {
                Label = "Teacher", Accessory = Accessory.Glasses, Outfit = new Color(0.55f, 0.35f, 0.7f),
                EarlyWeight = 1f, LateWeight = 3f, PrefersHardQuestions = true,
                Openers = new[] { "Good day. I'm preparing tomorrow's lesson.", "Hello, I'm putting together notes for my students." }
            },
            new PatronProfile
            {
                Label = "IT Professional", Accessory = Accessory.Badge, Outfit = new Color(0.2f, 0.25f, 0.3f),
                EarlyWeight = 0.5f, LateWeight = 3f, PrefersHardQuestions = true,
                Openers = new[] { "Hey, I need a quick refresher.", "Morning. Quick one for work:", "Hi, I'm double-checking something for a project." }
            },
        };

        /// <summary>Picks a profile; harder visitors show up more often as progress grows (0..1).</summary>
        public static int Pick(float progress, System.Random rng)
        {
            float total = 0f;
            foreach (var p in All) total += Mathf.Lerp(p.EarlyWeight, p.LateWeight, progress);
            float r = (float)rng.NextDouble() * total;
            for (int i = 0; i < All.Length; i++)
            {
                r -= Mathf.Lerp(All[i].EarlyWeight, All[i].LateWeight, progress);
                if (r <= 0f) return i;
            }
            return 0;
        }
    }
}

using UnityEngine;

namespace TechLib
{
    /// <summary>The four kinds of library visitors. The order matches PatronProfiles.All and the saved profileIndex.</summary>
    public enum PatronRole { Student, Visitor, Teacher, Pro }

    /// <summary>
    /// How often a kind of patron comes (struct: a small value that is copied, not shared).
    /// Early is the weight at the start of the game, Late is the weight near the end of the content.
    /// </summary>
    public struct SpawnWeight
    {
        public float Early;
        public float Late;

        public SpawnWeight(float early, float late)
        {
            Early = early;
            Late = late;
        }

        /// <summary>The weight at this point of the game (progress 0..1).</summary>
        public float At(float progress) { return Mathf.Lerp(Early, Late, progress); }
    }

    /// <summary>A kind of library visitor: its label, how often it comes and how tricky its questions are.</summary>
    public class PatronProfile
    {
        public string Label;
        public SpawnWeight Weight;
        public bool PrefersHardQuestions;

        // constructor overloading: the short form is for patrons with normal questions,
        // and it calls the full form with ": this(...)" (constructor chaining)
        public PatronProfile(string label, float earlyWeight, float lateWeight)
            : this(label, earlyWeight, lateWeight, false)
        {
        }

        public PatronProfile(string label, float earlyWeight, float lateWeight, bool prefersHardQuestions)
        {
            Label = label;
            Weight = new SpawnWeight(earlyWeight, lateWeight);
            PrefersHardQuestions = prefersHardQuestions;
        }
    }

    public static class PatronProfiles
    {
        public static readonly PatronProfile[] All =
        {
            new PatronProfile("Student", 4f, 2f),
            new PatronProfile("Curious Visitor", 3f, 1f),
            new PatronProfile("Teacher", 1f, 3f, true),
            new PatronProfile("IT Professional", 0.5f, 3f, true),
        };

        /// <summary>Picks a profile; harder visitors show up more often as progress grows (0..1).</summary>
        public static int Pick(float progress, System.Random rng)
        {
            float total = 0f;
            foreach (var p in All) total += p.Weight.At(progress);
            float r = (float)rng.NextDouble() * total;
            for (int i = 0; i < All.Length; i++)
            {
                r -= All[i].Weight.At(progress);
                if (r <= 0f) return i;
            }
            return 0;
        }
    }
}

using UnityEngine;

namespace TechLib
{
    public enum PatronRole { Student, Visitor, Teacher, Pro }

    public struct SpawnWeight
    {
        public float Early;
        public float Late;

        public SpawnWeight(float early, float late)
        {
            Early = early;
            Late = late;
        }

        public float At(float progress) { return Mathf.Lerp(Early, Late, progress); }
    }

    public class PatronProfile
    {
        public string Label;
        public SpawnWeight Weight;
        public bool PrefersHardQuestions;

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

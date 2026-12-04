using System;
using System.Collections.Generic;
using UnityEngine;

namespace TechLib
{
    public class Rank
    {
        public string Title;
        public int MinScore;

        public Rank(string title, int minScore)
        {
            Title = title;
            MinScore = minScore;
        }
    }

    public static class Ranks
    {
        public static readonly Rank[] All =
        {
            new Rank("Intern", 0),
            new Rank("Library Assistant", 1000),
            new Rank("Librarian", 3000),
            new Rank("Senior Librarian", 6000),
            new Rank("Head Librarian", 10000),
            new Rank("IT Sage", 16000),
        };

        public static int IndexFor(int score)
        {
            int i = 0;
            while (i + 1 < All.Length && score >= All[i + 1].MinScore) i++;
            return i;
        }

        public static Rank For(int score) { return All[IndexFor(score)]; }

        public static float Progress(int score)
        {
            int i = IndexFor(score);
            if (i + 1 >= All.Length) return 1f;
            return (score - All[i].MinScore) / (float)(All[i + 1].MinScore - All[i].MinScore);
        }
    }

    public class Achievement
    {
        public string Id;
        public string Title;
        public string Description;
        public Func<SaveData, bool> Check;

        public Achievement(string id, string title, string description, Func<SaveData, bool> check)
        {
            Id = id;
            Title = title;
            Description = description;
            Check = check;
        }
    }

    public static class Achievements
    {
        public static readonly List<Achievement> All = new List<Achievement>();

        static Achievements()
        {
            Add("first-patron", "First Patron", "Serve your first patron.", d => d.patronsServed >= 1);
            Add("perfect", "Perfect Service", "Serve a patron with no mistakes.", d => d.perfectCount >= 1);
            Add("streak-5", "On a Roll", "Reach a streak of 5 perfect patrons.", d => d.bestStreak >= 5);
            Add("streak-10", "Ten in a Row", "Reach a streak of 10 perfect patrons.", d => d.bestStreak >= 10);
            Add("speed", "Speed Reader", "Serve a patron in under 20 seconds.", d => d.fastestServe < 20f);
            Add("served-10", "Regular Helper", "Serve 10 patrons.", d => d.patronsServed >= 10);
            Add("served-25", "Library Favorite", "Serve 25 patrons.", d => d.patronsServed >= 25);
            Add("served-60", "Full Round", "Serve 60 patrons.", d => d.patronsServed >= 60);
            Add("points-1000", "First 1,000 Points", "Earn 1,000 points in total.", d => d.totalScore >= 1000);
            Add("spender", "Big Spender", "Buy 3 library upgrades.", d => d.ownedUpgrades.Count >= 3);
            foreach (Category c in Enum.GetValues(typeof(Category)))
            {
                var cat = c;
                Add("expert-" + c, c.Label() + " Expert", "Learn every " + c.Label() + " topic.",
                    d => LearnedWholeCategory(d, cat));
            }
        }

        static void Add(string id, string title, string desc, Func<SaveData, bool> check)
        {
            All.Add(new Achievement(id, title, desc, check));
        }

        static bool LearnedWholeCategory(SaveData d, Category category)
        {
            foreach (var topic in TopicDatabase.ByCategory(category))
            {
                if (!d.learnedIds.Contains(topic.Id)) return false;
            }
            return true;
        }

        public static List<Achievement> UnlockNew(SaveData d)
        {
            var result = new List<Achievement>();
            foreach (var a in All)
                if (!d.unlockedBadges.Contains(a.Id) && a.Check(d))
                {
                    d.unlockedBadges.Add(a.Id);
                    result.Add(a);
                }
            return result;
        }
    }

    public class Upgrade
    {
        public string Id;
        public string Name;
        public string Description;
        public int Price;

        public Upgrade(string id, string name, int price, string description)
        {
            Id = id;
            Name = name;
            Price = price;
            Description = description;
        }

        public virtual bool IsTheme { get { return false; } }
    }

    public class ThemeUpgrade : Upgrade
    {
        public Color WallColor;

        public ThemeUpgrade(string id, string name, int price, string description, Color wallColor)
            : base(id, name, price, description)
        {
            WallColor = wallColor;
        }

        public override bool IsTheme { get { return true; } }
    }

    public static class Upgrades
    {
        public const string DeskPlants = "desk-plants";
        public const string GoldenLamp = "golden-lamp";
        public const string FancyRug = "fancy-rug";
        public const string MorePosters = "more-posters";
        public const string CatalogPro = "catalog-pro";
        public const string Fireplace = "fireplace";
        public const string Aquarium = "aquarium";
        public const string Cat = "library-cat";
        public const string ThemeMint = "theme-mint";
        public const string ThemeLavender = "theme-lavender";
        public const string ThemeNavy = "theme-navy";

        public static readonly Upgrade[] All =
        {
            new Upgrade(DeskPlants, "Desk Plants", 40, "Two small potted plants for your desk."),
            new Upgrade(GoldenLamp, "Golden Desk Lamp", 60, "A brass lamp with a warmer, brighter light."),
            new Upgrade(MorePosters, "Poster Pack", 70, "Four more IT posters for the side walls."),
            new Upgrade(FancyRug, "Royal Rug", 80, "A blue reading rug with gold diamonds."),
            new ThemeUpgrade(ThemeMint, "Wall Theme: Mint", 100, "Paints the walls mint green.", new Color(0.72f, 0.95f, 0.8f)),
            new ThemeUpgrade(ThemeLavender, "Wall Theme: Lavender", 100, "Paints the walls light purple.", new Color(0.88f, 0.78f, 1f)),
            new ThemeUpgrade(ThemeNavy, "Wall Theme: Navy", 120, "Paints the walls dark blue.", new Color(0.38f, 0.45f, 0.72f)),
            new Upgrade(CatalogPro, "Catalog Pro", 150, "The catalog also tells you the book's position on the row."),
            new Upgrade(Fireplace, "Fireplace Corner", 200, "A fireplace in the corner by the door."),
            new Upgrade(Aquarium, "Aquarium", 250, "A fish tank with swimming fish."),
            new Upgrade(Cat, "Library Cat", 300, "A cat that naps on your desk."),
        };

        public static Upgrade Find(string id)
        {
            foreach (var u in All)
            {
                if (string.Equals(u.Id, id, StringComparison.Ordinal)) return u;
            }
            return null;
        }
    }
}

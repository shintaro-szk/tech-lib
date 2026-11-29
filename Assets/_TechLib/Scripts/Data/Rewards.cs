using System;
using System.Collections.Generic;
using System.Linq;

namespace TechLib
{
    public class Rank
    {
        public string Title;
        public int MinScore;
    }

    public static class Ranks
    {
        public static readonly Rank[] All =
        {
            new Rank { Title = "Intern", MinScore = 0 },
            new Rank { Title = "Library Assistant", MinScore = 1000 },
            new Rank { Title = "Librarian", MinScore = 3000 },
            new Rank { Title = "Senior Librarian", MinScore = 6000 },
            new Rank { Title = "Head Librarian", MinScore = 10000 },
            new Rank { Title = "IT Sage", MinScore = 16000 },
        };

        public static int IndexFor(int score)
        {
            int i = 0;
            while (i + 1 < All.Length && score >= All[i + 1].MinScore) i++;
            return i;
        }

        public static Rank For(int score) { return All[IndexFor(score)]; }

        /// <summary>Progress 0..1 toward the next rank (1 at the top rank).</summary>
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
    }

    public static class Achievements
    {
        public static readonly List<Achievement> All = new List<Achievement>();

        static Achievements()
        {
            Add("first-patron", "First Patron", "Serve your first patron.", d => d.patronsServed >= 1);
            Add("perfect", "Perfect Service", "Serve a patron with no mistakes.", d => d.perfectCount >= 1);
            Add("streak-5", "On a Roll", "Reach a streak of 5 perfect patrons.", d => d.bestStreak >= 5);
            Add("streak-10", "Unstoppable", "Reach a streak of 10 perfect patrons.", d => d.bestStreak >= 10);
            Add("speed", "Speed Reader", "Serve a patron in under 20 seconds.", d => d.fastestServe < 20f);
            Add("served-10", "Regular Helper", "Serve 10 patrons.", d => d.patronsServed >= 10);
            Add("served-25", "Library Favorite", "Serve 25 patrons.", d => d.patronsServed >= 25);
            Add("served-60", "Every Shelf Explored", "Serve 60 patrons.", d => d.patronsServed >= 60);
            Add("points-1000", "First 1,000 Points", "Earn 1,000 points in total.", d => d.totalScore >= 1000);
            Add("spender", "Big Spender", "Buy 3 library upgrades.", d => d.ownedUpgrades.Count >= 3);
            foreach (Category c in Enum.GetValues(typeof(Category)))
            {
                var cat = c;
                Add("expert-" + c, c.Label() + " Expert", "Learn every " + c.Label() + " topic.",
                    d => TopicDatabase.ByCategory(cat).All(t => d.learnedIds.Contains(t.Id)));
            }
        }

        static void Add(string id, string title, string desc, Func<SaveData, bool> check)
        {
            All.Add(new Achievement { Id = id, Title = title, Description = desc, Check = check });
        }

        /// <summary>Unlocks every newly earned badge and returns them.</summary>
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
        public bool IsTheme;
    }

    /// <summary>Cosmetic library upgrades bought with coins. Visuals live in LibraryWorld.ApplyUpgrades.</summary>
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
            new Upgrade { Id = DeskPlants, Name = "Desk Plants", Price = 40, Description = "Two little plants to brighten your desk." },
            new Upgrade { Id = GoldenLamp, Name = "Golden Desk Lamp", Price = 60, Description = "A shiny brass lamp with a warmer glow." },
            new Upgrade { Id = MorePosters, Name = "Poster Pack", Price = 70, Description = "More IT posters for the side walls." },
            new Upgrade { Id = FancyRug, Name = "Royal Rug", Price = 80, Description = "A patterned blue-and-gold reading rug." },
            new Upgrade { Id = ThemeMint, Name = "Wall Theme: Mint", Price = 100, IsTheme = true, Description = "Fresh mint-green walls." },
            new Upgrade { Id = ThemeLavender, Name = "Wall Theme: Lavender", Price = 100, IsTheme = true, Description = "Calm lavender walls." },
            new Upgrade { Id = ThemeNavy, Name = "Wall Theme: Navy", Price = 120, IsTheme = true, Description = "Cozy deep-navy walls." },
            new Upgrade { Id = CatalogPro, Name = "Catalog Pro", Price = 150, Description = "The catalog also tells you the book's position on the row." },
            new Upgrade { Id = Fireplace, Name = "Fireplace Corner", Price = 200, Description = "A crackling fireplace by the door." },
            new Upgrade { Id = Aquarium, Name = "Aquarium", Price = 250, Description = "A fish tank with swimming fish." },
            new Upgrade { Id = Cat, Name = "Library Cat", Price = 300, Description = "A sleepy cat that naps on your desk." },
        };

        public static Upgrade Find(string id) { return All.FirstOrDefault(u => u.Id == id); }
    }
}

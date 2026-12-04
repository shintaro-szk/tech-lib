using System.Collections.Generic;
using UnityEngine;

namespace TechLib
{
    public enum HairStyle { Spiky, Fade, SidePart, Messy, Bob, Long, Ponytail, TwinBuns, Bun, Wavy, Cap }
    public enum TopStyle { Polo, CompanyPolo, Blouse, Cardigan, Hoodie, Flannel, Blazer, Dress, Shirt }
    public enum BottomStyle { Pants, Skirt, LongSkirt, Shorts }

    [System.Flags]
    public enum Prop
    {
        None = 0, Backpack = 1, IdLace = 2, Glasses = 4, Laptop = 8, Folder = 16, Headset = 32, NeckHeadset = 64,
        Tumbler = 128, Tote = 256, Cane = 512, Earphones = 1024, Shawl = 2048, Beard = 4096, Blush = 8192, HairClip = 16384,
        Wrinkles = 32768
    }

    /// <summary>
    /// One member of the library's regular cast. Name, gender, role, look and voice always go together,
    /// so players learn to recognize each patron when they come back.
    /// </summary>
    public class PatronCharacter
    {
        public string Name;
        public bool Girl;
        public PatronRole Role;   // same order as PatronProfiles.All
        public string Title;      // shown under the name, for example "BSIT 2nd year"
        public float Height = 1f;

        public Color Skin, HairColor, TopColor, BottomColor, PropColor;
        public HairStyle Hair;
        public TopStyle Top;
        public BottomStyle Bottom;
        public Prop Props;

        public string Greeting, Ask, Thanks;
        public string RightBook, GotIt, Happy;   // the right book, after the answer, on the summary screen
        public string[] Openers;

        public bool Has(Prop p) { return (Props & p) != 0; }

        public bool LongSleeves
        {
            get { return Top == TopStyle.Cardigan || Top == TopStyle.Hoodie || Top == TopStyle.Flannel || Top == TopStyle.Blazer; }
        }
    }

    /// <summary>The regular patrons of the Tech Library: students, teachers, IT workers and curious visitors.</summary>
    public static class PatronCast
    {
        const PatronRole Student = PatronRole.Student, Visitor = PatronRole.Visitor, Teacher = PatronRole.Teacher, Pro = PatronRole.Pro;

        // skin tones, from light to dark
        static readonly Color Light = PixelArt.Hex("f2cba6"), Fair = PixelArt.Hex("e6b088"), Morena = PixelArt.Hex("c68a5e"),
            Tan = PixelArt.Hex("a96d45"), Deep = PixelArt.Hex("7d4c2e");
        // hair
        static readonly Color Black = PixelArt.Hex("17110d"), DarkBrown = PixelArt.Hex("33200f"), Brown = PixelArt.Hex("553318"),
            Auburn = PixelArt.Hex("6b2a17"), Grey = PixelArt.Hex("bdb6ad");
        // clothes (cool and neutral colours, so patrons stand out from the warm room)
        static readonly Color UniformWhite = PixelArt.Hex("eeeae2"), Navy = PixelArt.Hex("1f2a4a"), Slate = PixelArt.Hex("3b4250"),
            Teal = PixelArt.Hex("1f6b70"), Forest = PixelArt.Hex("2d5a3a"), Plum = PixelArt.Hex("5e2c55"), Sky = PixelArt.Hex("5b8fc9"),
            Charcoal = PixelArt.Hex("2a2b30"), Denim = PixelArt.Hex("35507a"), Rose = PixelArt.Hex("c4566e"), Mint = PixelArt.Hex("7fbf9f"),
            Maroon = PixelArt.Hex("6e1f2a"), Khaki = PixelArt.Hex("8a8468"), Lilac = PixelArt.Hex("8f7bb8");

        public static readonly PatronCharacter[] All =
        {
            // ---------- students ----------
            new PatronCharacter
            {
                Name = "Shintaro", Role = Student, Title = "BSIT 2nd year",
                Skin = Fair, Hair = HairStyle.Spiky, HairColor = Black,
                Top = TopStyle.Polo, TopColor = UniformWhite, Bottom = BottomStyle.Pants, BottomColor = Navy,
                Props = Prop.Backpack | Prop.IdLace | Prop.Earphones, PropColor = Charcoal,
                Greeting = "Hi po!", Ask = "Quiz later po!", Thanks = "Salamat po!",
                RightBook = "Ito nga po!", GotIt = "Gets ko na po!", Happy = "Ready na ako sa quiz!",
                Openers = new[] { "Hi po! We have a quiz later and I crammed all night.", "Hello po! Our prof gave us a surprise lab exercise.", "Hi po! Quick one before my next class:" }
            },
            new PatronCharacter
            {
                Name = "Sean", Role = Student, Title = "SHS, ICT strand", Height = 0.96f,
                Skin = Tan, Hair = HairStyle.Fade, HairColor = Black,
                Top = TopStyle.Polo, TopColor = UniformWhite, Bottom = BottomStyle.Pants, BottomColor = Slate,
                Props = Prop.Backpack | Prop.IdLace, PropColor = Sky,
                Greeting = "Good morning po!", Ask = "Help po?", Thanks = "Thanks po!",
                RightBook = "Yes, ito po!", GotIt = "Ah, okay po!", Happy = "Ayos, may report na kami!",
                Openers = new[] { "Good morning po! It's for our ICT strand activity.", "Hi po! Our group report is next period.", "Hello po! My groupmates sent me here to research this." }
            },
            new PatronCharacter
            {
                Name = "Mae", Girl = true, Role = Student, Title = "BSCS freshman", Height = 0.95f,
                Skin = Morena, Hair = HairStyle.Ponytail, HairColor = DarkBrown,
                Top = TopStyle.Blouse, TopColor = UniformWhite, Bottom = BottomStyle.Skirt, BottomColor = Navy,
                Props = Prop.Tote | Prop.IdLace | Prop.Blush, PropColor = Mint,
                Greeting = "Um, hello po.", Ask = "Can you help po?", Thanks = "Thank you po!",
                RightBook = "Oh, ito po pala.", GotIt = "Mas gets ko na po.", Happy = "Thank you po, really.",
                Openers = new[] { "Um, hello po. I'm a freshman and still a bit lost.", "Hi po! Our CS prof mentioned this today.", "Good afternoon po! I want to review before our long exam." }
            },
            new PatronCharacter
            {
                Name = "Trixy", Girl = true, Role = Student, Title = "SHS, ICT strand", Height = 0.92f,
                Skin = Light, Hair = HairStyle.TwinBuns, HairColor = Brown,
                Top = TopStyle.Blouse, TopColor = UniformWhite, Bottom = BottomStyle.Skirt, BottomColor = Maroon,
                Props = Prop.Backpack | Prop.Blush | Prop.HairClip, PropColor = Rose,
                Greeting = "Hiii po!", Ask = "Help po, please!", Thanks = "Yay, salamat po!",
                RightBook = "Yay, ito po 'yon!", GotIt = "Ohh, gets!", Happy = "Ang galing po!",
                Openers = new[] { "Hiii po! Our teacher said this library has the best books.", "Hello po! I'm making a reviewer for our quiz.", "Hi po! My classmates and I are curious about this." }
            },
            new PatronCharacter
            {
                Name = "Jhamille", Girl = true, Role = Student, Title = "BSIT 4th year, capstone",
                Skin = Morena, Hair = HairStyle.Long, HairColor = Black,
                Top = TopStyle.Blouse, TopColor = UniformWhite, Bottom = BottomStyle.Skirt, BottomColor = Charcoal,
                Props = Prop.Laptop | Prop.IdLace, PropColor = Slate,
                Greeting = "Hi po, again!", Ask = "Capstone help po?", Thanks = "Lifesaver, thanks!",
                RightBook = "Yes, this one po.", GotIt = "Okay, I can answer the panel now.", Happy = "One less thing to worry about.",
                Openers = new[] { "Hi po! Our capstone defense is next week.", "Hello po! The panel asked about this in our pre-defense.", "Good evening po! I need this for our documentation." }
            },

            // ---------- curious visitors ----------
            new PatronCharacter
            {
                Name = "Anne", Girl = true, Role = Visitor, Title = "Office worker",
                Skin = Fair, Hair = HairStyle.Wavy, HairColor = Auburn,
                Top = TopStyle.Dress, TopColor = Teal, Bottom = BottomStyle.Skirt, BottomColor = Teal,
                Props = Prop.Tote, PropColor = PixelArt.Hex("d8c7a0"),
                Greeting = "Hello!", Ask = "Do you have a minute?", Thanks = "Thanks, that helps a lot!",
                RightBook = "Oh, that's the one!", GotIt = "Now I get it.", Happy = "Finally, I can follow those meetings.",
                Openers = new[] { "Hello! My boss keeps saying this in meetings.", "Hi! My new job uses a lot of tech words.", "Excuse me! I saw this on the news and got curious." }
            },
            new PatronCharacter
            {
                Name = "Marco", Role = Visitor, Title = "Small business owner", Height = 1.02f,
                Skin = Tan, Hair = HairStyle.Cap, HairColor = Black,
                Top = TopStyle.Shirt, TopColor = Forest, Bottom = BottomStyle.Shorts, BottomColor = Khaki,
                PropColor = Maroon,
                Greeting = "Magandang araw!", Ask = "Quick question lang.", Thanks = "Salamat, ha!",
                RightBook = "Ayan, 'yan nga!", GotIt = "Ah, ganun pala.", Happy = "Sulit ang punta ko!",
                Openers = new[] { "Good day! I'm putting my small store online.", "Hello! My nephew set up our shop's computer and I want to understand it.", "Hi! A customer asked me about this and I had no answer." }
            },
            new PatronCharacter
            {
                Name = "Lola Cora", Girl = true, Role = Visitor, Title = "Retired teacher", Height = 0.88f,
                Skin = Morena, Hair = HairStyle.Bun, HairColor = Grey,
                Top = TopStyle.Cardigan, TopColor = Lilac, Bottom = BottomStyle.LongSkirt, BottomColor = Slate,
                Props = Prop.Glasses | Prop.Cane | Prop.Shawl | Prop.Wrinkles | Prop.Blush, PropColor = PixelArt.Hex("e4d6b8"),
                Greeting = "Hello, anak!", Ask = "Help an old teacher?", Thanks = "God bless you, anak!",
                RightBook = "Ay, ito nga, anak.", GotIt = "Naintindihan ko na, anak.", Happy = "Matutuwa ang apo ko!",
                Openers = new[] { "Hello, anak! My grandchildren talk about this all the time.", "Good afternoon! I taught math for 30 years, and now I want to learn IT.", "Hi, anak! I want to keep up with my apo." }
            },
            new PatronCharacter
            {
                Name = "Kenji", Role = Visitor, Title = "Gamer and streamer",
                Skin = Light, Hair = HairStyle.Messy, HairColor = DarkBrown,
                Top = TopStyle.Hoodie, TopColor = Charcoal, Bottom = BottomStyle.Pants, BottomColor = Denim,
                Props = Prop.Headset, PropColor = PixelArt.Hex("3fd0c0"),
                Greeting = "Yo!", Ask = "Help a gamer out?", Thanks = "GG, thanks!",
                RightBook = "Yep, that's it!", GotIt = "Oh, that's actually simple.", Happy = "Gonna tell my chat about this.",
                Openers = new[] { "Yo! My stream keeps lagging and I want to know why.", "Hey! My chat asked me about this live.", "Hi! I'm building my own gaming PC." }
            },

            // ---------- teachers ----------
            new PatronCharacter
            {
                Name = "Grace", Girl = true, Role = Teacher, Title = "Ma'am Grace, IT instructor",
                Skin = Fair, Hair = HairStyle.Bun, HairColor = DarkBrown,
                Top = TopStyle.Cardigan, TopColor = Forest, Bottom = BottomStyle.LongSkirt, BottomColor = Charcoal,
                Props = Prop.Glasses | Prop.Folder, PropColor = Rose,
                Greeting = "Good day!", Ask = "Can you find me a book?", Thanks = "Thank you, dear.",
                RightBook = "Yes, this is the one.", GotIt = "Good, that's clear.", Happy = "This will help my class.",
                Openers = new[] { "Good day! I'm preparing tomorrow's lesson.", "Hello! My students keep asking me about this.", "Hi! I'm updating my lecture slides for next semester." }
            },
            new PatronCharacter
            {
                Name = "Vincent", Role = Teacher, Title = "Sir Vincent, programming prof", Height = 1.03f,
                Skin = Morena, Hair = HairStyle.SidePart, HairColor = Black,
                Top = TopStyle.Blazer, TopColor = Navy, Bottom = BottomStyle.Pants, BottomColor = Charcoal,
                Props = Prop.Glasses | Prop.Folder, PropColor = Sky,
                Greeting = "Good morning.", Ask = "I need one book.", Thanks = "Thank you.",
                RightBook = "Correct book.", GotIt = "That works.", Happy = "Good. I can use this in class.",
                Openers = new[] { "Good morning. I'm writing a long exam for my programming class.", "Hello. I want a better example for my lecture.", "Hi. My students got this wrong in the last quiz." }
            },

            // ---------- IT professionals ----------
            new PatronCharacter
            {
                Name = "Paul", Role = Pro, Title = "Network engineer",
                Skin = Deep, Hair = HairStyle.Fade, HairColor = Black,
                Top = TopStyle.CompanyPolo, TopColor = Teal, Bottom = BottomStyle.Pants, BottomColor = Khaki,
                Props = Prop.IdLace | Prop.NeckHeadset, PropColor = Charcoal,
                Greeting = "Uy, hello!", Ask = "Quick one for work.", Thanks = "Thanks, boss!",
                RightBook = "Ayos, 'yan na!", GotIt = "Got it, boss.", Happy = "Back to the client now.",
                Openers = new[] { "Hey, I'm on call today and need a quick refresher.", "Hi! A client's network is acting up.", "Morning! I'm double-checking something before a site visit." }
            },
            new PatronCharacter
            {
                Name = "Stephanie", Girl = true, Role = Pro, Title = "Software developer",
                Skin = Light, Hair = HairStyle.Bob, HairColor = Black,
                Top = TopStyle.Hoodie, TopColor = Plum, Bottom = BottomStyle.Pants, BottomColor = Charcoal,
                Props = Prop.Tumbler | Prop.IdLace, PropColor = Mint,
                Greeting = "Hi!", Ask = "Got a minute?", Thanks = "Thanks! I owe you a coffee.",
                RightBook = "That's the one!", GotIt = "Okay, that clears it up.", Happy = "Saved me a long search.",
                Openers = new[] { "Hi! Our sprint review is this afternoon.", "Hello! I'm onboarding a new junior developer today.", "Hey! Someone left a comment on my code about this." }
            },
            new PatronCharacter
            {
                Name = "Nicolai", Role = Pro, Title = "System administrator", Height = 1.05f,
                Skin = Fair, Hair = HairStyle.Messy, HairColor = Brown,
                Top = TopStyle.Flannel, TopColor = Maroon, Bottom = BottomStyle.Pants, BottomColor = Denim,
                Props = Prop.Beard | Prop.Tote, PropColor = Charcoal,
                Greeting = "Morning.", Ask = "Need a refresher.", Thanks = "Thanks. Back to the server room.",
                RightBook = "That'll do.", GotIt = "Right. Makes sense.", Happy = "Now I can finish the docs.",
                Openers = new[] { "Morning. A server alert woke me up at 3 AM.", "Hi. I'm writing documentation for the team.", "Hey. Quick one before the maintenance window:" }
            },
        };

        static readonly Dictionary<PatronRole, List<PatronCharacter>> byRole = new Dictionary<PatronRole, List<PatronCharacter>>();

        /// <summary>
        /// The patron for this visit. The role comes from the save (PatronProfiles.Pick); the member of that role
        /// steps with every patron, so the same face does not come twice in a row.
        /// </summary>
        const int CycleStep = 3;   // each new round starts 3 faces later, so the order feels new

        public static PatronCharacter For(PatronRole role, int topicIndex, int cycle)
        {
            List<PatronCharacter> list;
            if (!byRole.TryGetValue(role, out list))
            {
                list = new List<PatronCharacter>();
                foreach (var c in All) if (c.Role == role) list.Add(c);
                if (list.Count == 0) list.Add(All[0]);
                byRole[role] = list;
            }
            int i = topicIndex + cycle * CycleStep;
            return list[((i % list.Count) + list.Count) % list.Count];
        }
    }
}

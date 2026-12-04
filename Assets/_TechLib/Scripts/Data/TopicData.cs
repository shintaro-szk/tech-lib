using System;

namespace TechLib
{
    public enum Category
    {
        BasicIT,
        ComputerSystems,
        Programming,
        ProgrammingLanguages,
        Networking,
        ITChallenge
    }

    public static class CategoryExtensions
    {
        public static string Label(this Category c)
        {
            switch (c)
            {
                case Category.BasicIT: return "Basic IT";
                case Category.ComputerSystems: return "Computer Systems";
                case Category.Programming: return "Programming";
                case Category.ProgrammingLanguages: return "IT Programming Languages";
                case Category.Networking: return "Networking";
                case Category.ITChallenge: return "IT Challenge";
                default: return c.ToString();
            }
        }

        public static UnityEngine.Color ShelfColor(this Category c)
        {
            switch (c)
            {
                case Category.BasicIT: return new UnityEngine.Color(0.25f, 0.6f, 0.9f);
                case Category.ComputerSystems: return new UnityEngine.Color(0.9f, 0.55f, 0.2f);
                case Category.Programming: return new UnityEngine.Color(0.35f, 0.75f, 0.4f);
                case Category.ProgrammingLanguages: return new UnityEngine.Color(0.7f, 0.4f, 0.85f);
                case Category.Networking: return new UnityEngine.Color(0.2f, 0.75f, 0.75f);
                default: return new UnityEngine.Color(0.9f, 0.3f, 0.35f);
            }
        }
    }

    [Serializable]
    public class FollowUp
    {
        public string Question;
        public string[] Choices;
        public int CorrectIndex;

        public FollowUp() { }

        public FollowUp(string question, string[] choices, int correctIndex)
        {
            Question = question;
            Choices = choices;
            CorrectIndex = correctIndex;
        }
    }

    [Serializable]
    public class TopicData
    {
        public System.Collections.Generic.List<FollowUp> ExtraFollowUps = new System.Collections.Generic.List<FollowUp>();

        public int FollowUpCount { get { return 1 + ExtraFollowUps.Count; } }

        public FollowUp GetFollowUp(int index)
        {
            if (index <= 0 || index > ExtraFollowUps.Count)
                return new FollowUp(Question, Choices, CorrectIndex);
            return ExtraFollowUps[index - 1];
        }

        public TopicData Q(string question, string[] choices, int correct)
        {
            ExtraFollowUps.Add(new FollowUp(question, choices, correct));
            return this;
        }

        public int Level;

        public string Id;
        public Category Category;
        public string Title;
        public string[] Requests;
        public string BookText;
        public string Explanation;
        public string Question;
        public string[] Choices;
        public int CorrectIndex;

        public TopicData() { }

        public TopicData(string id, string title, string[] requests, string bookText, string explanation,
                         string question, string[] choices, int correctIndex)
        {
            Id = id;
            Title = title;
            Requests = requests;
            BookText = bookText;
            Explanation = explanation;
            Question = question;
            Choices = choices;
            CorrectIndex = correctIndex;
        }
    }
}

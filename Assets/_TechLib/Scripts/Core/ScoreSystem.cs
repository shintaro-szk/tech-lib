using System.Collections.Generic;
using UnityEngine;

namespace TechLib
{
    /// <summary>
    /// One row of the service summary, saved as the text "label|value" (struct: a small pair of values).
    /// The four special labels below are saved in old summaries too, so their text must never change.
    /// </summary>
    public struct SummaryLine
    {
        public const string TotalLabel = "TOTAL";
        public const string CoinsLabel = "COINS";
        public const string BadgeLabel = "BADGE";
        public const string RankLabel = "RANK";

        public string Label;
        public string Value;

        public SummaryLine(string label, string value)
        {
            Label = label;
            Value = value;
        }

        public static SummaryLine Parse(string line)
        {
            string[] parts = line.Split('|');
            return new SummaryLine(parts[0], parts.Length > 1 ? parts[1] : "");
        }

        public override string ToString() { return Label + "|" + Value; }
    }

    public class ServiceResult
    {
        public string Title;
        public List<string> Lines = new List<string>();   // "label|value"
        public int Points;
        public int Coins;
        public bool Perfect;
        public List<Achievement> NewBadges = new List<Achievement>();
        public Rank NewRank;   // null unless the player ranked up
    }

    /// <summary>
    /// Scores one patron at a time. Mistakes never subtract points; they only skip bonuses and reset the streak.
    /// All state lives in SaveData so resuming a session keeps the timer and mistakes.
    /// </summary>
    public class ScoreSystem
    {
        public const int BasePoints = 50;
        public const int BookBonus = 50;
        public const int AnswerBonus = 50;
        public const int SpeedBonus = 50;
        public const float FastTime = 45f;
        public const float SlowTime = 120f;
        public const float HardMultiplier = 1.2f;
        public const float StreakStep = 0.1f;      // each perfect patron in a row adds x0.1
        public const float MaxStreakMultiplier = 2f;
        public const float PointsPerCoin = 10f;

        static SaveData D { get { return SaveSystem.Data; } }

        public void BeginPatron()
        {
            D.curWrongBooks = 0;
            D.curWrongAnswers = 0;
            D.curServeTime = 0f;
        }

        public void Tick(float dt) { D.curServeTime += dt; }
        public void WrongBook() { D.curWrongBooks++; }
        public void WrongAnswer() { D.curWrongAnswers++; }

        public static float StreakMultiplier(int streak) { return Mathf.Min(MaxStreakMultiplier, 1f + StreakStep * streak); }

        public static int SpeedPoints(float seconds)
        {
            if (seconds <= FastTime) return SpeedBonus;
            if (seconds >= SlowTime) return 0;
            return Mathf.RoundToInt(SpeedBonus * (SlowTime - seconds) / (SlowTime - FastTime));
        }

        public ServiceResult CompletePatron(PatronProfile profile, string patronName)
        {
            var d = D;
            var r = new ServiceResult();
            int rankBefore = Ranks.IndexFor(d.totalScore);

            bool bookFirst = d.curWrongBooks == 0;
            bool answerFirst = d.curWrongAnswers == 0;
            int speed = SpeedPoints(d.curServeTime);

            int subtotal = BasePoints + (bookFirst ? BookBonus : 0) + (answerFirst ? AnswerBonus : 0) + speed;
            r.Lines.Add("Helped " + patronName + "|+" + BasePoints);
            r.Lines.Add("Right book on the first try|" + (bookFirst ? "+" + BookBonus : "-"));
            r.Lines.Add("Answered on the first try|" + (answerFirst ? "+" + AnswerBonus : "-"));
            r.Lines.Add("Speed (" + Mathf.RoundToInt(d.curServeTime) + "s)|+" + speed);

            float mult = 1f;
            if (profile.PrefersHardQuestions)
            {
                mult *= HardMultiplier;
                r.Lines.Add(profile.Label + " (tough questions)|x" + HardMultiplier.ToString("0.0"));
            }

            r.Perfect = bookFirst && answerFirst;
            d.streak = r.Perfect ? d.streak + 1 : 0;
            if (r.Perfect) d.perfectCount++;
            d.bestStreak = Mathf.Max(d.bestStreak, d.streak);
            float streakMult = StreakMultiplier(d.streak);
            if (d.streak > 0) r.Lines.Add("Perfect streak x" + d.streak + "|x" + streakMult.ToString("0.0"));
            else r.Lines.Add("Streak reset (a mistake happened)|x1.0");
            mult *= streakMult;

            r.Points = Mathf.RoundToInt(subtotal * mult);
            r.Coins = Mathf.Max(1, Mathf.RoundToInt(r.Points / PointsPerCoin));
            r.Title = r.Perfect ? "Perfect Service!" : "Service Complete";

            d.totalScore += r.Points;
            d.coins += r.Coins;
            d.patronsServed++;
            if (d.curServeTime < d.fastestServe) d.fastestServe = d.curServeTime;

            r.NewBadges = Achievements.UnlockNew(d);
            int rankAfter = Ranks.IndexFor(d.totalScore);
            if (rankAfter > rankBefore) r.NewRank = Ranks.All[rankAfter];

            // remembered so the same summary is shown again if the player leaves and resumes
            d.summaryTitle = r.Title;
            d.summaryLines = new List<string>(r.Lines);
            d.summaryLines.Add(new SummaryLine(SummaryLine.TotalLabel, "+" + r.Points).ToString());
            d.summaryLines.Add(new SummaryLine(SummaryLine.CoinsLabel, "+" + r.Coins).ToString());
            foreach (var b in r.NewBadges) d.summaryLines.Add(new SummaryLine(SummaryLine.BadgeLabel, b.Title).ToString());
            if (r.NewRank != null) d.summaryLines.Add(new SummaryLine(SummaryLine.RankLabel, r.NewRank.Title).ToString());
            return r;
        }
    }
}

using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TechLib
{
    /// <summary>Score HUD, service summary, rank-up banner, shop and badges.</summary>
    public partial class LibraryUI
    {
        TextMeshProUGUI rankText, scoreText, coinText, streakText;
        RectTransform rankFill;
        GameObject bannerRoot;
        TextMeshProUGUI bannerTitle, bannerSub;
        Coroutine countRoutine, bannerRoutine;
        int shownScore = -1, shownCoins = -1;

        static readonly Color Gold = new Color(1f, 0.82f, 0.3f);

        void BuildScoreHud()
        {
            var panel = UIKit.MakeWood(hud.transform, "Score");
            var rt = panel.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-24f, -24f);
            rt.sizeDelta = new Vector2(360f, 220f);
            var v = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(34, 30, 28, 24);
            v.spacing = 4f;
            v.childControlWidth = v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            var ivy = UIKit.MakeIcon(panel.transform, PixelArt.Ivy, 4f);
            ivy.rectTransform.anchorMin = ivy.rectTransform.anchorMax = new Vector2(0f, 1f);
            ivy.rectTransform.anchoredPosition = new Vector2(26f, -10f);

            rankText = UIKit.MakeText(panel.transform, "", 24f, UIKit.AccentColor, TextAlignmentOptions.Left);
            var bar = UIKit.MakeRect(panel.transform, "Rank Bar");
            bar.gameObject.AddComponent<LayoutElement>().preferredHeight = 14f;
            var bg = UIKit.Skin(UIKit.MakePanel(bar, "Bg", Color.white), PixelArt.Trough, 2f);
            UIKit.Stretch(bg.rectTransform);
            var fill = UIKit.Skin(UIKit.MakePanel(bar, "Fill", Color.white), PixelArt.GoldFill, 2f);
            rankFill = fill.rectTransform;
            rankFill.anchorMin = Vector2.zero;
            rankFill.anchorMax = new Vector2(0f, 1f);
            rankFill.offsetMin = rankFill.offsetMax = Vector2.zero;

            scoreText = UIKit.MakeText(panel.transform, "", 34f, UIKit.TextColor, TextAlignmentOptions.Left);
            scoreText.fontStyle = FontStyles.Bold;
            coinText = UIKit.MakeText(panel.transform, "", 28f, Gold, TextAlignmentOptions.Left);
            coinText.margin = new Vector4(40f, 0f, 0f, 0f);
            var coin = UIKit.MakeIcon(coinText.transform, PixelArt.Coin, 4f);
            coin.rectTransform.anchorMin = coin.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            coin.rectTransform.anchoredPosition = new Vector2(16f, 0f);
            streakText = UIKit.MakeText(panel.transform, "", 24f, PixelArt.Flame, TextAlignmentOptions.Left);

            // "Achievement Unlocked!" banner (wood bar with a trophy), on its own canvas above the modal overlay
            var bannerCanvas = UIKit.MakeCanvas("Banner", 40);
            bannerCanvas.transform.SetParent(transform, false);
            Destroy(bannerCanvas.GetComponent<GraphicRaycaster>());
            var b = UIKit.MakeWood(bannerCanvas.transform, "Banner");
            UIKit.Skin(b, PixelArt.WoodFrame(1), 5f);
            b.raycastTarget = false;
            b.rectTransform.anchorMin = b.rectTransform.anchorMax = new Vector2(0.5f, 0.86f);
            b.rectTransform.sizeDelta = new Vector2(980f, 180f);
            var bv = b.gameObject.AddComponent<VerticalLayoutGroup>();
            bv.padding = new RectOffset(150, 110, 30, 26);
            bv.childControlWidth = bv.childControlHeight = true;
            bv.childForceExpandWidth = true;
            bv.childForceExpandHeight = false;
            var trophy = UIKit.MakeIcon(b.transform, PixelArt.Trophy, 8f);
            trophy.rectTransform.anchorMin = trophy.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            trophy.rectTransform.anchoredPosition = new Vector2(84f, 0f);
            var bl = UIKit.MakeIcon(b.transform, PixelArt.Lantern, 6f);
            bl.rectTransform.anchorMin = bl.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            bl.rectTransform.anchoredPosition = new Vector2(-62f, 0f);
            var bi = UIKit.MakeIcon(b.transform, PixelArt.Ivy, 6f);
            bi.rectTransform.anchorMin = bi.rectTransform.anchorMax = new Vector2(0f, 1f);
            bi.rectTransform.anchoredPosition = new Vector2(40f, -14f);
            bannerTitle = UIKit.MakeText(b.transform, "", 50f, Gold);
            bannerTitle.fontStyle = FontStyles.Bold;
            bannerSub = UIKit.MakeText(b.transform, "", 28f, UIKit.TextColor);
            bannerRoot = b.gameObject;
            bannerRoot.SetActive(false);
        }

        /// <summary>Updates the score HUD; numbers count up when they increase.</summary>
        public void SetScore(SaveData d, bool animate)
        {
            var rank = Ranks.For(d.totalScore);
            rankText.text = "Rank: <b>" + rank.Title + "</b>";
            rankFill.anchorMax = new Vector2(Ranks.Progress(d.totalScore), 1f);
            streakText.text = d.streak > 0
                ? "Streak x" + d.streak + "  <size=80%>(" + ScoreSystem.StreakMultiplier(d.streak).ToString("0.0") + "x points)</size>"
                : "<color=#c9a66a>No streak yet</color>";

            if (!animate || shownScore < 0)
            {
                shownScore = d.totalScore;
                shownCoins = d.coins;
                WriteNumbers();
                return;
            }
            if (countRoutine != null) StopCoroutine(countRoutine);
            countRoutine = StartCoroutine(CountUp(d.totalScore, d.coins));
        }

        void WriteNumbers()
        {
            scoreText.text = shownScore.ToString("N0") + " <size=60%>pts</size>";
            coinText.text = shownCoins.ToString("N0") + " <size=75%>coins</size>";
        }

        IEnumerator CountUp(int score, int coins)
        {
            int s0 = shownScore, c0 = shownCoins;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / 0.9f;
                float k = 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f);
                shownScore = Mathf.RoundToInt(Mathf.Lerp(s0, score, k));
                shownCoins = Mathf.RoundToInt(Mathf.Lerp(c0, coins, k));
                WriteNumbers();
                yield return null;
            }
            shownScore = score;
            shownCoins = coins;
            WriteNumbers();
        }

        public void ShowBanner(string title, string subtitle, float seconds = 3.5f)
        {
            if (bannerRoutine != null) StopCoroutine(bannerRoutine);
            bannerRoutine = StartCoroutine(BannerRoutine(title, subtitle, seconds));
        }

        IEnumerator BannerRoutine(string title, string subtitle, float seconds)
        {
            bannerTitle.text = title;
            bannerSub.text = subtitle;
            bannerRoot.SetActive(true);
            var appear = bannerRoot.GetComponent<UIAppear>();
            if (appear != null) Destroy(appear);
            bannerRoot.AddComponent<UIAppear>().scaleTarget = bannerRoot.transform;
            yield return new WaitForSecondsRealtime(seconds);
            bannerRoot.SetActive(false);
        }

        /// <summary>Points breakdown after a patron. Lines are "label|value" (see ScoreSystem).</summary>
        public void ShowSummary(string title, System.Collections.Generic.List<string> lines, Action onContinue)
        {
            var board = Modal.Open(title, 900f, 820f);
            var p = UIKit.MakeScrollArea(board, 6f);   // the rows scroll on a short screen, so the text keeps its size
            foreach (string text in lines)
            {
                SummaryLine line = SummaryLine.Parse(text);
                string value = line.Value;
                switch (line.Label)
                {
                    case SummaryLine.TotalLabel:
                    {
                        UIKit.AddSpacer(p, 6f);
                        var row = UIKit.MakeRow(p, 56f);
                        UIKit.MakeText(row, "<b>Points earned</b>", 36f, UIKit.TextColor, TextAlignmentOptions.Left);
                        UIKit.MakeText(row, "<b>" + value + "</b>", 40f, UIKit.AccentColor, TextAlignmentOptions.Right);
                        break;
                    }
                    case SummaryLine.CoinsLabel:
                    {
                        var row = UIKit.MakeRow(p, 44f);
                        UIKit.MakeText(row, "Coins", 30f, UIKit.TextColor, TextAlignmentOptions.Left);
                        UIKit.MakeText(row, value, 32f, Gold, TextAlignmentOptions.Right);
                        break;
                    }
                    case SummaryLine.BadgeLabel:
                    {
                        var t = UIKit.MakeText(p, "Badge unlocked: <b>" + value + "</b>", 28f, Gold);
                        t.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;
                        break;
                    }
                    case SummaryLine.RankLabel:
                    {
                        var t = UIKit.MakeText(p, "New rank: <b>" + value + "</b>", 30f, UIKit.AccentColor);
                        t.gameObject.AddComponent<LayoutElement>().preferredHeight = 42f;
                        break;
                    }
                    default:
                    {
                        var row = UIKit.MakeRow(p, 44f);
                        bool missed = value == "-";
                        UIKit.MakeText(row, line.Label, 30f, missed ? UIKit.MutedColor : UIKit.TextColor, TextAlignmentOptions.Left);
                        UIKit.MakeText(row, missed ? "<size=80%>missed</size>" : value, 30f, missed ? UIKit.MutedColor : UIKit.AccentColor, TextAlignmentOptions.Right);
                        break;
                    }
                }
            }
            UIKit.MakeButton(board, "Next patron", onContinue, 70f, 32f);
        }

        public void ShowShop(SaveData d, Func<Upgrade, string> buy, Action onClose, float scrollTo = 1f)
        {
            var p = Modal.Open("Library Shop", 1150f, 940f);
            UIKit.MakeText(p, "You have <color=#ffd24d>" + d.coins.ToString("N0") + " coins</color>. Serve patrons to earn more.", 30f, UIKit.MutedColor);
            // the items scroll on a short screen, so the text keeps its full size
            var list = UIKit.MakeScrollArea(p, 12f);
            foreach (var u in Upgrades.All)
            {
                var up = u;
                bool owned = d.ownedUpgrades.Contains(u.Id);
                bool active = u.IsTheme && d.activeTheme == u.Id;
                var row = UIKit.MakeRow(list, 86f, 16f);
                var info = UIKit.MakeText(row, "<b>" + u.Name + "</b>\n<size=80%><color=#c9a66a>" + u.Description + "</color></size>", 32f, UIKit.TextColor, TextAlignmentOptions.Left);
                info.enableAutoSizing = true;   // a long description gets a little smaller instead of spilling out of its row
                info.fontSizeMin = 24f;
                info.fontSizeMax = 32f;
                info.gameObject.AddComponent<LayoutElement>().flexibleWidth = 3f;

                string label;
                if (u.IsTheme && owned) label = active ? "Remove" : "Apply";
                else if (owned) label = "Owned";
                else label = u.Price + " coins";
                var btn = UIKit.MakeButton(row, label, () =>
                {
                    string msg = buy(up);
                    // build the shop again with the new coins, at the same scroll position
                    var sr = list.GetComponentInParent<ScrollRect>();
                    float scroll = sr != null ? sr.verticalNormalizedPosition : 1f;
                    ShowShop(SaveSystem.Data, buy, onClose, scroll);
                    if (!string.IsNullOrEmpty(msg)) Toast(msg);
                }, 64f, 28f);
                var btnLe = btn.gameObject.GetComponent<LayoutElement>();
                btnLe.flexibleWidth = 1f;
                btnLe.minWidth = 190f;   // "120 coins" stays on one line next to a long description
                btn.interactable = !(owned && !u.IsTheme) && (owned || d.coins >= u.Price);
            }
            UIKit.MakeButton(p, "Close", onClose, 64f, 30f);
            if (scrollTo < 1f) StartCoroutine(RestoreScroll(list, scrollTo));
        }

        /// <summary>Puts a rebuilt list back at its old scroll position (after its layout is done).</summary>
        static IEnumerator RestoreScroll(RectTransform list, float position)
        {
            yield return null;
            if (list == null) yield break;
            var sr = list.GetComponentInParent<ScrollRect>();
            if (sr != null) sr.verticalNormalizedPosition = position;
        }

        public void ShowBadges(Action onBack)
        {
            var d = SaveSystem.Data;
            var p = Modal.Open("Badges & Stats", 1150f, 920f);
            var rank = Ranks.For(d.totalScore);
            UIKit.MakeText(p,
                "Rank: <b>" + rank.Title + "</b>   |   Score " + d.totalScore.ToString("N0") + "   |   Patrons " + d.patronsServed +
                "\nPerfect " + d.perfectCount + "   |   Best streak " + d.bestStreak + "   |   Badges " + d.unlockedBadges.Count + " / " + Achievements.All.Count,
                28f, UIKit.MutedColor);

            // two wide columns of badges that scroll on a short screen, so the text keeps its full size
            var list = UIKit.MakeScrollArea(p, 0f);
            var grid = UIKit.MakeRect(list, "Grid");
            var g = grid.gameObject.AddComponent<GridLayoutGroup>();
            g.cellSize = new Vector2(490f, 128f);
            g.spacing = new Vector2(14f, 12f);
            g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            g.constraintCount = 2;
            g.childAlignment = TextAnchor.UpperCenter;
            foreach (var a in Achievements.All)
            {
                bool got = d.unlockedBadges.Contains(a.Id);
                var cell = got ? UIKit.MakeParchment(grid, "Badge") : UIKit.Skin(UIKit.MakePanel(grid, "Badge", Color.white), PixelArt.Trough, 3f);
                var t = UIKit.MakeText(cell.transform,
                    (got ? "<color=#3a2210>" : "<color=#d2b88c>(locked) ") + a.Title + "</color>\n<size=85%><color=" + (got ? "#6e4220" : "#b49a74") + ">" + a.Description + "</color></size>",
                    30f, UIKit.TextColor, TextAlignmentOptions.Left);
                t.fontSharedMaterial = UIKit.CleanFontMaterial;   // dark ink on parchment/troughs: no outline
                t.enableAutoSizing = true;                         // a long description gets a little smaller instead of overflowing
                t.fontSizeMin = 22f;
                t.fontSizeMax = 30f;
                UIKit.Stretch(t.rectTransform, 18f);
                if (got)
                {
                    t.margin = new Vector4(58f, 0f, 0f, 0f);
                    var icon = UIKit.MakeIcon(cell.transform, PixelArt.Trophy, 4f);
                    icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(0f, 0.5f);
                    icon.rectTransform.anchoredPosition = new Vector2(44f, 0f);
                }
            }
            UIKit.MakeButton(p, "Back", onBack, 64f, 30f);
        }
    }
}

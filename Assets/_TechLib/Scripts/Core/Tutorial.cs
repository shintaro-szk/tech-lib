using System;
using UnityEngine;

namespace TechLib
{
    /// <summary>
    /// The guided tutorial for new players. It starts with three short welcome pages, then guides the first
    /// patron step by step ("Step 3 of 8"). A gold marker floats over the thing to use next (the patron, the
    /// catalog computer or the correct shelf sign). Each step ends when the player does the real action.
    /// The player can hide the card, skip the tutorial, and replay it from Pause > How to Play.
    /// </summary>
    public class Tutorial : MonoBehaviour
    {
        public enum Step { Look, Walk, Talk, Catalog, Shelf, CheckBook, Give, Answer, Done }
        public enum Event { TalkedToPatron, OpenedCatalog, PickedUpBook, HandedOver }
        const int StepCount = 8;
        const float LookDegreesNeeded = 100f;   // the Look step ends after this much turning
        const float WalkDistanceNeeded = 2.5f;  // the Walk step ends after this many meters

        // what the tutorial needs from the game
        public LibraryUI ui;
        public Transform player;
        public LibraryWorld world;
        public Func<PatronNPC> patron;
        public Func<TopicData> current;
        public Func<BookObject> held;
        public Func<bool> canWalk;        // true while the player walks around (no pop-up open)
        public Func<bool> patronAtDesk;
        public Func<Phase> phase;         // request, follow-up, explanation or summary

        public bool Running { get; private set; }
        Step step;
        float lastYaw, turned;
        Vector3 lastPos;
        float walked;
        Transform marker;
        string shownText;

        static bool Touch { get { return TouchInput.Active; } }
        static string Use { get { return Touch ? "tap <b>USE</b>" : "press <b>E</b>"; } }

        public void Begin()
        {
            Running = true;
            step = Step.Look;
            turned = 0f;
            walked = 0f;
            lastYaw = player.eulerAngles.y;
            lastPos = player.position;
            shownText = null;
            EnsureMarker();
        }

        /// <summary>Stops the tutorial (finished or skipped) and saves that it is done.</summary>
        public void Stop(bool completed)
        {
            if (!Running) return;
            Running = false;
            SaveSystem.Data.tutorialDone = true;
            SaveSystem.Save();
            ui.SetTutorialCard(null, null, null);
            if (marker != null) marker.gameObject.SetActive(false);
            if (completed) ui.Toast("Tutorial complete. Spend your coins at the Library Shop board behind your desk.", 4.5f);
        }

        public void Notify(Event e)
        {
            if (!Running) return;
            switch (e)
            {
                case Event.TalkedToPatron: if (step <= Step.Talk) Advance(Step.Catalog); break;
                case Event.OpenedCatalog: if (step <= Step.Catalog) Advance(Step.Shelf); break;
                case Event.PickedUpBook: if (step <= Step.Shelf) Advance(Step.CheckBook); break;
                case Event.HandedOver: if (step <= Step.Give) Advance(Step.Answer); break;
            }
        }

        /// <summary>Called when the patron's service is complete (after the summary).</summary>
        public void ServiceComplete()
        {
            if (Running) Stop(true);
        }

        void Advance(Step next)
        {
            if (next > step) step = next;
            shownText = null;
            if (step == Step.Walk) { walked = 0f; lastPos = player.position; }
            AudioManager.Play(Sfx.Click, 0.5f);
        }

        void Update()
        {
            if (!Running) return;

            // progress that the game state already shows (for example after a reload or a replay mid-service)
            Phase ph = phase();
            if (ph != Phase.Request && step < Step.Answer) step = Step.Answer;
            var book = held();
            if (book != null && step < Step.CheckBook) step = Step.CheckBook;
            // the book went back to the shelf: find the right one again
            if (book == null && ph == Phase.Request && (step == Step.CheckBook || step == Step.Give)) { step = Step.Shelf; shownText = null; }

            // look and walk steps measure the player's own movement
            float yaw = player.eulerAngles.y;
            turned += Mathf.Abs(Mathf.DeltaAngle(lastYaw, yaw));
            lastYaw = yaw;
            Vector3 p = player.position; p.y = 0f;
            Vector3 lp = lastPos; lp.y = 0f;
            walked += Vector3.Distance(p, lp);
            lastPos = player.position;
            if (step == Step.Look && turned > LookDegreesNeeded) Advance(Step.Walk);
            if (step == Step.Walk && walked > WalkDistanceNeeded) Advance(Step.Talk);
            if (step == Step.CheckBook && book != null && book.Topic == current() && canWalk()) Advance(Step.Give);

            string body;
            Transform target = null;
            Vector3 offset = Vector3.zero;
            var cur = current();
            switch (step)
            {
                case Step.Look:
                    body = Touch ? "Swipe on the right side of the screen to look around." : "Move the mouse to look around.";
                    break;
                case Step.Walk:
                    body = Touch ? "Walk with the stick on the left side of the screen." : "Walk with the <b>W A S D</b> keys. Jump with <b>Space</b>.";
                    break;
                case Step.Talk:
                    body = patronAtDesk()
                        ? "A patron is at your desk. Their request is at the top of the screen. Look at them and " + Use + " to talk."
                        : "A patron is walking to your desk. Wait for them.";
                    target = PatronTarget(out offset);
                    break;
                case Step.Catalog:
                    body = "Where is the book? Look at the computer on your desk and " + Use + ". Type a word from the request, and the catalog shows the shelf.";
                    target = world.TerminalAnchor;
                    offset = new Vector3(0f, 0.55f, 0f);
                    break;
                case Step.Shelf:
                    body = "Go to the <b>" + cur.Category.Label() + "</b> shelf (the gold marker is over its sign). Look at a book on a <b>LEVELS</b> row and " + Use + " to pick it up.";
                    target = ShelfTarget(cur, out offset);
                    break;
                case Step.CheckBook:
                    if (book != null && book.Topic != cur)
                    {
                        body = "This is not the requested book. " + (Touch ? "Tap <b>PUT BACK</b>" : "Press <b>Q</b>") + " and try another book on the <b>" + cur.Category.Label() + "</b> shelf.";
                        target = ShelfTarget(cur, out offset);
                    }
                    else body = "Read the book. If it matches the request, choose <b>Keep this book</b>.";
                    break;
                case Step.Give:
                    body = "Bring the book to the patron. Look at them and " + Use + " to give it.";
                    target = PatronTarget(out offset);
                    break;
                default:
                    body = "Answer the patron's question with what you read. Then read the explanation and press <b>Continue</b>.";
                    break;
            }

            int n = Mathf.Min((int)step + 1, StepCount);
            string header = "Tutorial: step " + n + " of " + StepCount;
            if (body != shownText)
            {
                shownText = body;
                ui.SetTutorialCard(header, body, () => Stop(false));
            }
            UpdateMarker(target, offset);
        }

        Transform PatronTarget(out Vector3 offset)
        {
            offset = new Vector3(0f, 2.75f, 0f);
            var p = patron();
            return p != null && p.gameObject.activeInHierarchy ? p.transform : null;
        }

        Transform ShelfTarget(TopicData topic, out Vector3 offset)
        {
            Transform sign;
            offset = Vector3.zero;
            if (topic == null || !world.SignAnchors.TryGetValue(topic.Category, out sign)) return null;
            offset = -sign.forward * 0.45f + Vector3.down * 0.62f;   // in front of the sign, just below it
            return sign;
        }

        // ---------- marker ----------

        void EnsureMarker()
        {
            if (marker != null) return;
            marker = new GameObject("Tutorial Marker").transform;
            var glow = LibraryWorld.MakeEmissive(PixelArt.Glow, 2.5f);
            var gem = LibraryWorld.Prim(PrimitiveType.Cube, "Gem", marker, Vector3.zero, Vector3.one * 0.16f, glow);
            gem.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
            var tip = LibraryWorld.Prim(PrimitiveType.Cube, "Tip", marker, new Vector3(0f, -0.2f, 0f), new Vector3(0.07f, 0.07f, 0.07f), glow);
            tip.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
            marker.gameObject.SetActive(false);
        }

        void UpdateMarker(Transform target, Vector3 offset)
        {
            bool show = target != null && canWalk();
            if (marker.gameObject.activeSelf != show) marker.gameObject.SetActive(show);
            if (!show) return;
            float t = Time.unscaledTime;
            marker.position = target.position + offset + Vector3.up * (Mathf.Sin(t * 3f) * 0.08f);
            marker.rotation = Quaternion.Euler(0f, t * 90f, 0f);
        }

        void OnDestroy()
        {
            if (marker != null) Destroy(marker.gameObject);
        }

        // ---------- welcome pages ----------

        /// <summary>Three short pages before the first patron. onDone runs after the last page or Skip.</summary>
        public static void ShowWelcome(LibraryUI ui, Action onStart, Action onSkip)
        {
            bool touch = TouchInput.Active;
            var titles = new[] { "Your First Day", "Serving a Patron", "Controls" };
            var pages = new[]
            {
                "You are the new librarian of the <b>Tech Library</b>.\n\nPeople come to your desk with questions about IT. Some are students with a quiz tomorrow, some are teachers, and some just got curious.\n\nFind the book they need, then help them understand it.",
                "<b>1.</b> Read the patron's request at the top of the screen.\n<b>2.</b> Find the book on the shelves. The catalog computer on your desk tells you where it is.\n<b>3.</b> Read the book, and give it to the patron.\n<b>4.</b> Answer the patron's question, and read the short explanation.\n\nYou earn points and coins. Mistakes do not remove points.",
                touch
                    ? "<b>Stick (left side)</b>: walk\n<b>Swipe (right side)</b>: look around\n<b>USE</b>: pick up a book, talk, give a book, use the computer\n<b>READ</b> / <b>PUT BACK</b>: the book you hold\n<b>JOURNAL</b>: topics you learned\n<b>PAUSE</b>: menu, settings, Return to Desk"
                    : "<b>W A S D</b>: walk     <b>Mouse</b>: look     <b>Space</b>: jump\n<b>E</b>: pick up a book, talk, give a book, use the computer\n<b>R</b> / <b>Q</b>: read or put back the book you hold\n<b>J</b>: journal     <b>Esc</b> or <b>P</b>: menu, settings, Return to Desk\n<b>1</b>: hide or show the tutorial card     <b>2</b>: skip the tutorial\n\nIn a browser, click the game to look around with the mouse."
            };
            ShowPage(ui, titles, pages, 0, onStart, onSkip);
        }

        static void ShowPage(LibraryUI ui, string[] titles, string[] pages, int i, Action onStart, Action onSkip)
        {
            bool last = i == pages.Length - 1;
            ui.ShowWelcomePage(titles[i], pages[i], (i + 1) + " / " + pages.Length,
                last ? "Start the tutorial" : "Next",
                () => { if (last) onStart(); else ShowPage(ui, titles, pages, i + 1, onStart, onSkip); },
                "Skip tutorial", onSkip);
        }
    }
}

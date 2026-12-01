using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace TechLib
{
    public enum GameState { Arriving, Walking, Reading, Terminal, Journal, Shop, FollowUp, Explanation, Summary, Leaving, Paused, Welcome }

    /// <summary>
    /// Drives the Library scene: builds the world, spawns patrons and runs the service loop
    /// request -> pick a physical book -> read it -> hand it over at the desk -> follow-up question ->
    /// explanation -> next patron. There is deliberately no scoring.
    /// </summary>
    public class LibraryGame : MonoBehaviour
    {
        LibraryWorld world;
        LibraryUI ui;
        FirstPersonController player;
        Transform handAnchor;
        PatronNPC patron;

        GameState state;
        GameState stateBeforePause;
        int topicIndex;
        Phase phase;
        BookObject held;
        bool patronAtDesk;
        System.Random rng;
        readonly ScoreSystem score = new ScoreSystem();
        Tutorial tutorial;
        BookObject highlighted;
#if UNITY_WEBGL && !UNITY_EDITOR
        const float LockReleaseGrace = 0.4f;   // seconds
        bool wasMouseLocked;
        float lockLostPauseTime = -10f;
#endif

        TopicData Current { get { return TopicDatabase.All[topicIndex]; } }
        SaveData Data { get { return SaveSystem.Data; } }
        PatronProfile Profile { get { return PatronProfiles.All[Mathf.Clamp(Data.profileIndex, 0, PatronProfiles.All.Length - 1)]; } }
        // Look, gender and name all come from the same seed, so they stay together after save/resume.
        /// <summary>The cast member for this visit: the role comes from the save, the person steps with each patron.</summary>
        PatronCharacter Character { get { return PatronCast.For(Mathf.Clamp(Data.profileIndex, 0, PatronProfiles.All.Length - 1), topicIndex, Data.cycle); } }
        string PatronName { get { return Character.Name; } }

        // ---------- setup ----------

        void Awake()
        {
            Time.timeScale = 1f;
            SaveSystem.ApplySettings();
            var unused = AudioManager.Instance;
            rng = new System.Random();

            world = new LibraryWorld();
            world.Build();
            world.ApplyUpgrades(Data);
            BuildPlayer();

            ui = new GameObject("UI").AddComponent<LibraryUI>();
            ui.Build();
            ui.SetScore(Data, false);

            tutorial = gameObject.AddComponent<Tutorial>();
            tutorial.ui = ui;
            tutorial.player = player.transform;
            tutorial.world = world;
            tutorial.patron = () => patron;
            tutorial.current = () => Current;
            tutorial.held = () => held;
            tutorial.canWalk = () => state == GameState.Walking || state == GameState.Arriving || state == GameState.Leaving;
            tutorial.patronAtDesk = () => patronAtDesk;
            tutorial.phase = () => (int)phase;
        }

        void Start()
        {
            var d = Data;
            bool resuming = d.hasProgress;
            topicIndex = Mathf.Clamp(d.topicIndex, 0, TopicDatabase.All.Count - 1);
            phase = (Phase)Mathf.Clamp(d.phase, 0, 3);
            if (d.profileIndex < 0) NewPatronIdentity();

            BookObject heldBook;
            if (!string.IsNullOrEmpty(d.heldBookId) && world.Books.TryGetValue(d.heldBookId, out heldBook))
                Hold(heldBook, true);

            SpawnPatron();
            player.SetControl(true);

            switch (phase)
            {
                case Phase.FollowUp:
                    PlacePatronAtDesk();
                    PutCurrentBookOnDesk(true);
                    OpenFollowUp();
                    break;
                case Phase.Explanation:
                    PlacePatronAtDesk();
                    PutCurrentBookOnDesk(true);
                    OpenExplanation();
                    break;
                case Phase.Summary:
                    // already scored before the player left: just show the same summary again
                    PlacePatronAtDesk();
                    PutCurrentBookOnDesk(true);
                    ShowSummary(d.summaryTitle, d.summaryLines);
                    break;
                default:
                    StartCoroutine(PatronArrives(resuming));
                    break;
            }

            // new players: welcome pages, then the guided tutorial with the first patron
            if (!d.tutorialDone)
            {
                if (phase == Phase.Request) ShowWelcome(false);
                else tutorial.Begin();
            }
        }

        // ---------- tutorial ----------

        /// <summary>The welcome pages. fromPause: opened with Pause > How to Play.</summary>
        void ShowWelcome(bool fromPause)
        {
            if (!fromPause)
            {
                stateBeforePause = state;
                state = GameState.Welcome;
                player.SetControl(false);
            }
            Tutorial.ShowWelcome(ui, () => EndWelcome(fromPause, true), () => EndWelcome(fromPause, false));
        }

        void EndWelcome(bool fromPause, bool startTutorial)
        {
            ui.CloseModal();
            Time.timeScale = 1f;
            if (fromPause) state = stateBeforePause;
            else state = patronAtDesk ? GameState.Walking : GameState.Arriving;
            player.SetControl(true);
            if (startTutorial)
            {
                Data.tutorialDone = false;
                tutorial.Begin();
            }
            else if (!tutorial.Running && !Data.tutorialDone)
            {
                Data.tutorialDone = true;
                SaveSystem.Save();
            }
        }

        /// <summary>Puts the player back at the start point behind the desk (Pause > Return to Desk, or after a fall).</summary>
        void ReturnToDesk()
        {
            player.Teleport(world.playerStart, 0f);
        }

        /// <summary>Safety net: a player who gets outside the room (or falls) comes back to the desk.</summary>
        void CheckOutOfBounds()
        {
            Vector3 p = player.transform.position;
            if (p.y < -2f || Mathf.Abs(p.x) > 8.3f || Mathf.Abs(p.z) > 7.4f)
            {
                ReturnToDesk();
                ui.Toast("You were brought back to the library.", 3f);
            }
        }

        void BuildPlayer()
        {
            var go = new GameObject("Player");
            go.transform.position = world.playerStart;
            var cc = go.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            player = go.AddComponent<FirstPersonController>();

            Camera cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                camGo.tag = "MainCamera";
                cam = camGo.GetComponent<Camera>();
            }
            cam.transform.SetParent(go.transform, false);
            cam.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            cam.transform.localRotation = Quaternion.identity;
            cam.nearClipPlane = 0.03f;
            cam.fieldOfView = 65f;
            var camData = cam.GetUniversalAdditionalCameraData();
            camData.renderPostProcessing = true;
            camData.antialiasing = AntialiasingMode.None;   // crisp pixels
            cam.backgroundColor = new Color(0.2f, 0.12f, 0.06f);
            cam.gameObject.AddComponent<PixelCamera>();   // pixel size from Settings (default: soft)
            player.cameraTransform = cam.transform;

            handAnchor = new GameObject("Hand").transform;
            handAnchor.SetParent(cam.transform, false);
            handAnchor.localPosition = new Vector3(0.32f, -0.3f, 0.6f);
            handAnchor.localRotation = Quaternion.Euler(-8f, 70f, 4f);
        }

        // ---------- patrons ----------

        void NewPatronIdentity()
        {
            float progress = topicIndex / (float)Mathf.Max(1, TopicDatabase.All.Count - 1);
            Data.profileIndex = PatronProfiles.Pick(progress, rng);
            int count = Current.FollowUpCount;
            Data.followUpIndex = Profile.PrefersHardQuestions ? count - 1 : rng.Next(count);
        }

        void SpawnPatron()
        {
            if (patron != null) Destroy(patron.gameObject);
            patron = PatronNPC.Create(world.root, Character);
            patron.Teleport(world.doorSpot, Quaternion.Euler(0f, 180f, 0f));
        }

        void PlacePatronAtDesk()
        {
            patron.Teleport(world.deskSpot, Quaternion.Euler(0f, 180f, 0f));
            patronAtDesk = true;
        }

        string RequestLine()
        {
            var topic = Current;
            var openers = Character.Openers;
            string opener = openers[(topicIndex + Data.cycle) % openers.Length];
            return opener + " " + topic.Requests[(topicIndex + Data.cycle) % topic.Requests.Length];
        }

        IEnumerator PatronArrives(bool instant)
        {
            state = GameState.Arriving;
            patronAtDesk = false;
            if (instant)
            {
                PlacePatronAtDesk();
            }
            else
            {
                score.BeginPatron();   // new patron: reset timer and mistakes
                AudioManager.Play(Sfx.Chime, 0.7f);
                patron.Teleport(world.doorSpot, Quaternion.Euler(0f, 180f, 0f));
                patron.SetBubble(Character.Greeting);
                patron.Wave();
                yield return patron.WalkTo(world.deskSpot, Quaternion.Euler(0f, 180f, 0f));
                patronAtDesk = true;
            }

            patron.SetBubble(Character.Ask);
            ui.ShowRequest(PatronName + " (" + Character.Title + ") asks:", RequestLine());
            if (state == GameState.Arriving) state = GameState.Walking;
        }

        IEnumerator NextPatron()
        {
            state = GameState.Leaving;
            ui.CloseModal();
            ui.HideRequest();
            player.SetControl(true);

            // the patron takes the book and leaves
            BookObject given;
            if (world.Books.TryGetValue(Current.Id, out given))
                given.MoveTo(patron.HandSlot, Vector3.zero, Quaternion.identity, 0.35f);
            patron.SetBubble(Character.Thanks);
            patron.Hop();
            patronAtDesk = false;
            yield return new WaitForSeconds(0.6f);
            patron.SetBubble(null);
            yield return patron.WalkTo(world.doorSpot + new Vector3(0f, 0f, 0.4f), Quaternion.identity);
            AudioManager.Play(Sfx.Chime, 0.4f);
            if (given != null) given.ReturnHome(0f);   // the book is restocked
            patron.gameObject.SetActive(false);

            topicIndex++;
            if (topicIndex >= TopicDatabase.All.Count)
            {
                topicIndex = 0;
                Data.cycle++;
                ui.Toast("You've helped with every topic in the library! A new round of patrons is on the way.", 5f);
            }
            phase = Phase.Request;
            NewPatronIdentity();
            SaveProgress();

            yield return new WaitForSeconds(1.5f);
            SpawnPatron();
            yield return PatronArrives(false);
        }

        // ---------- update / input ----------

        void Update()
        {
            CheckOutOfBounds();

            // serve timer: runs while the patron waits, pauses while reading, in menus or paused
            if (phase == Phase.Request && patronAtDesk && (state == GameState.Walking || state == GameState.Terminal))
                score.Tick(Time.deltaTime);

            // touch screens: show the on-screen controls only while the player can walk and act
            bool canWalk = state == GameState.Walking || state == GameState.Arriving || state == GameState.Leaving;
            ui.Touch.Playing = canWalk;
            ui.Touch.HoldingBook = held != null;
            ui.SetTouchLayout(TouchInput.Active);
            ui.SetPauseButtonVisible(canWalk);

            // keyboard and touch both work; on a touch-only device the keyboard can be missing
            var kb = Keyboard.current;

#if UNITY_WEBGL && !UNITY_EDITOR
            // In a browser, Esc first releases the mouse lock, and the game may not see the key press.
            // When the lock is lost during play, open the Pause menu.
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            bool playing = state == GameState.Walking || state == GameState.Arriving || state == GameState.Leaving;
            if (wasMouseLocked && !locked && playing)
            {
                wasMouseLocked = false;
                lockLostPauseTime = Time.unscaledTime;
                Pause();
                return;
            }
            wasMouseLocked = locked;
            // The same Esc press can also arrive as a key press. Do not let it close the pause at once.
            bool escIsLockRelease = Time.unscaledTime - lockLostPauseTime < LockReleaseGrace;
#else
            const bool escIsLockRelease = false;
#endif

            // P also pauses and resumes (only while walking or paused: in the catalog, P is a letter to type)
            bool pauseKey = kb != null && kb.pKey.wasPressedThisFrame && Application.isFocused && (canWalk || state == GameState.Paused);
            if ((Pressed(kb, Key.Escape, TouchAction.Pause) || pauseKey) && !(state == GameState.Paused && escIsLockRelease))
            {
                switch (state)
                {
                    case GameState.Walking:
                    case GameState.Arriving:
                    case GameState.Leaving:
                        Pause();
                        return;
                    case GameState.Reading:
                    case GameState.Terminal:
                    case GameState.Journal:
                    case GameState.Shop:
                        CloseModal();
                        return;
                    case GameState.Paused:
                        Resume();
                        return;
                }
            }

            if (!canWalk)
            {
                ui.SetPrompt("");
                SetHighlighted(null);
                return;
            }

            if (Pressed(kb, Key.J, TouchAction.Journal)) { OpenJournal(); return; }
            // While walking, the mouse is locked and cannot click the HUD buttons: number keys do it.
            // 1 hides or shows the tutorial card, 2 skips the tutorial (Pause > How to Play replays it).
            if (kb != null && Application.isFocused && ui.TutorialVisible)
            {
                if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) ui.ToggleTutorialCollapsed();
                else if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) { ui.SkipTutorial(); return; }
            }
            if (Pressed(kb, Key.R, TouchAction.Read) && held != null) { OpenHeldBook(); return; }
            if (Pressed(kb, Key.Q, TouchAction.PutBack) && held != null)
            {
                AudioManager.Play(Sfx.Place, 0.6f);
                ReturnHeld();
                return;
            }

            Interactable target = Look();
            SetHighlighted(target != null && target.kind == InteractKind.Book ? target.GetComponent<BookObject>() : null);
            // browser: the mouse is not locked yet (for example just after Resume): a click locks it again
            if (!TouchInput.Active && !Browser.PointerLocked && Application.isFocused)
                ui.SetPrompt("<b>Click to look around</b>");
            else
                ui.SetPrompt(CachedPrompt(target));
            if (Pressed(kb, Key.E, TouchAction.Use) && target != null) Interact(target);
        }

        /// <summary>True when the key was pressed this frame or the touch button was tapped.</summary>
        void SetHighlighted(BookObject book)
        {
            if (book != null && !book.AtHome) book = null;
            if (book == highlighted) return;
            if (highlighted != null) highlighted.SetHighlight(false);
            highlighted = book;
            if (highlighted != null) highlighted.SetHighlight(true);
        }

        static bool Pressed(Keyboard kb, Key key, TouchAction action)
        {
            bool keyPressed = kb != null && kb[key].wasPressedThisFrame;
            bool touchPressed = TouchInput.Consume(action);   // always read, so a tap is used once
            return keyPressed || touchPressed;
        }

        /// <summary>The name of the interact control in prompts: the E key, or the USE button on touch screens.</summary>
        static string UseKey { get { return TouchInput.Active ? "USE:" : "[E]"; } }

        Interactable Look()
        {
            var camT = player.cameraTransform;
            RaycastHit hit;
            if (Physics.Raycast(camT.position, camT.forward, out hit, 3.2f, ~0, QueryTriggerInteraction.Ignore))
                return hit.collider.GetComponentInParent<Interactable>();
            return null;
        }

        bool CanServe { get { return patronAtDesk && phase == Phase.Request && state == GameState.Walking; } }

        // the prompt text is built again only when something in it changes (no new strings each frame)
        Interactable promptTarget;
        BookObject promptHeld;
        bool promptTouch, promptCanServe, promptValid;
        int promptCoins;
        string promptText = "";

        string CachedPrompt(Interactable t)
        {
            bool touch = TouchInput.Active;
            bool canServe = CanServe;
            if (promptValid && t == promptTarget && held == promptHeld && touch == promptTouch && canServe == promptCanServe && Data.coins == promptCoins)
                return promptText;
            promptTarget = t;
            promptHeld = held;
            promptTouch = touch;
            promptCanServe = canServe;
            promptCoins = Data.coins;
            promptValid = true;
            promptText = PromptFor(t);
            return promptText;
        }

        string PromptFor(Interactable t)
        {
            if (t == null) return "";
            switch (t.kind)
            {
                case InteractKind.Book:
                    var book = t.GetComponent<BookObject>();
                    return book != null ? "<b>" + book.Topic.Title + "</b>\n<size=75%>" + UseKey + " Pick up and read</size>" : "";
                case InteractKind.Shelf:
                    return "<size=80%>" + t.category.Label() + " shelf - look at a book to pick it up</size>";
                case InteractKind.Terminal:
                    return UseKey + " Search the library catalog";
                case InteractKind.Shop:
                    return UseKey + " Open the Library Shop  <size=75%>(" + Data.coins + " coins)</size>";
                default:
                    if (!CanServe) return "";
                    return held != null ? UseKey + " Give \"" + held.Topic.Title + "\" to " + PatronName : UseKey + " Talk to " + PatronName;
            }
        }

        void Interact(Interactable t)
        {
            switch (t.kind)
            {
                case InteractKind.Book:
                    var book = t.GetComponent<BookObject>();
                    if (book != null && book.AtHome) PickUp(book);
                    break;
                case InteractKind.Terminal:
                    OpenCatalog();
                    break;
                case InteractKind.Shop:
                    OpenShop();
                    break;
                case InteractKind.Desk:
                case InteractKind.Patron:
                    if (!CanServe) return;
                    if (held == null)
                    {
                        ui.Toast("Find the right book on the shelves first.");
                        tutorial.Notify(Tutorial.Event.TalkedToPatron);
                    }
                    else HandOver();
                    break;
            }
        }

        // ---------- books ----------

        void Hold(BookObject book, bool instant)
        {
            held = book;
            book.MoveTo(handAnchor, Vector3.zero, Quaternion.identity, instant ? 0f : 0.3f);
            ui.SetHolding(book.Topic);
        }

        void ReturnHeld()
        {
            if (held == null) return;
            held.ReturnHome();
            held = null;
            ui.SetHolding(null);
            SaveProgress();
        }

        void PickUp(BookObject book)
        {
            if (held != null) ReturnHeld();   // swap books
            AudioManager.Play(Sfx.Pickup);
            Hold(book, false);
            tutorial.Notify(Tutorial.Event.PickedUpBook);
            SaveProgress();
            OpenReader(book.Topic, true);
        }

        void OpenReader(TopicData topic, bool fromPickup)
        {
            state = GameState.Reading;
            player.SetControl(false);
            if (fromPickup)
            {
                ui.ShowReader(topic, "Keep this book", () =>
                {
                    CloseModal();
                    ui.Toast(patronAtDesk && phase == Phase.Request
                        ? "Bring it to the desk if it matches " + PatronName + "'s request."
                        : "You're holding \"" + topic.Title + "\".");
                }, "Put it back", () =>
                {
                    AudioManager.Play(Sfx.Place, 0.6f);
                    ReturnHeld();
                    CloseModal();
                });
            }
            else
            {
                ui.ShowReader(topic, null, null, "Close", CloseModal);
            }
        }

        void OpenHeldBook() { OpenReader(held.Topic, false); }

        void PutCurrentBookOnDesk(bool instant)
        {
            BookObject b;
            if (world.Books.TryGetValue(Current.Id, out b))
                b.MoveTo(world.deskBookSpot, Vector3.zero, Quaternion.identity, instant ? 0f : 0.35f);
        }

        void CloseModal()
        {
            ui.CloseModal();
            state = GameState.Walking;
            player.SetControl(true);
        }

        // ---------- catalog / journal ----------

        void OpenCatalog()
        {
            tutorial.Notify(Tutorial.Event.OpenedCatalog);
            state = GameState.Terminal;
            player.SetControl(false);
            ui.ShowCatalog(TopicDatabase.Search, t =>
            {
                BookObject b;
                bool found = world.Books.TryGetValue(t.Id, out b);
                int row = found ? b.ShelfRow : 1;
                string where = "Shelf: " + t.Category.Label() + ", " + (row == 1 ? "upper (eye-level) row" : "lower row");
                if (found && Data.ownedUpgrades.Contains(Upgrades.CatalogPro))
                {
                    int slot = Mathf.RoundToInt((b.HomeLocalPos.x + 1.4f) / 0.7f) + 1;
                    where += "  <color=#9fffb0>book " + slot + " of 5 from the left</color>";
                }
                return where;
            }, CloseModal);
        }

        void OpenJournal()
        {
            bool fromPause = state == GameState.Paused;
            if (!fromPause) { state = GameState.Journal; player.SetControl(false); }
            System.Action close = fromPause ? (System.Action)ShowPauseMenu : CloseModal;
            ShowJournalPage(null, close);
        }

        void ShowJournalPage(Category? category, System.Action close)
        {
            ui.ShowJournal(category, (topic, cat) =>
                ui.ShowReader(topic, null, null, "Back", () => ShowJournalPage(cat, close)), close);
        }

        // ---------- hand over, follow-up, explanation ----------

        void HandOver()
        {
            if (held.Topic.Id == Current.Id)
            {
                AudioManager.Play(Sfx.Place);
                held = null;
                ui.SetHolding(null);
                PutCurrentBookOnDesk(false);
                phase = Phase.FollowUp;
                SaveProgress();
                tutorial.Notify(Tutorial.Event.HandedOver);
                ui.HideRequest();
                patron.SetBubble("Perfect!");
                OpenFollowUp();
            }
            else
            {
                score.WrongBook();
                AudioManager.Play(Sfx.Wrong, 0.6f);
                patron.SetBubble("Hmm, not this one...");
                ui.Toast("\"" + held.Topic.Title + "\"? That's not quite what I asked for. Could you check again?", 4f);
                ReturnHeld();
            }
        }

        void OpenFollowUp()
        {
            state = GameState.FollowUp;
            player.SetControl(false);
            patron.SetBubble("One question...");
            ui.HideRequest();
            ui.ShowFollowUp(PatronName, Current.GetFollowUp(Data.followUpIndex), () =>
            {
                SaveSystem.MarkLearned(Current.Id);
                phase = Phase.Explanation;
                SaveProgress();
                OpenExplanation();
            }, () =>
            {
                score.WrongAnswer();
                SaveProgress();
            });
        }

        void OpenExplanation()
        {
            state = GameState.Explanation;
            player.SetControl(false);
            patron.SetBubble("That makes sense!");
            ui.ShowExplanation(Current, CompleteService);
        }

        /// <summary>Scores the patron exactly once (phase moves to Summary before anything else can happen).</summary>
        void CompleteService()
        {
            if (phase != Phase.Explanation) return;
            var result = score.CompletePatron(Profile, PatronName);
            phase = Phase.Summary;
            SaveProgress();

            AudioManager.Play(Sfx.Coin);
            ui.SetScore(Data, true);
            if (result.NewRank != null)
            {
                AudioManager.Play(Sfx.Fanfare);
                ui.ShowBanner("Rank up!", "You are now a " + result.NewRank.Title + ".");
            }
            else if (result.NewBadges.Count > 0)
            {
                AudioManager.Play(Sfx.Fanfare, 0.6f);
                ui.ShowBanner("Achievement Unlocked!", result.NewBadges[0].Title + (result.NewBadges.Count > 1 ? " (+" + (result.NewBadges.Count - 1) + " more)" : ""));
            }
            ShowSummary(Data.summaryTitle, Data.summaryLines);
        }

        void ShowSummary(string title, System.Collections.Generic.List<string> lines)
        {
            state = GameState.Summary;
            player.SetControl(false);
            patron.SetBubble("Thanks a lot!");
            ui.ShowSummary(string.IsNullOrEmpty(title) ? "Service Complete" : title, lines, () =>
            {
                tutorial.ServiceComplete();
                StartCoroutine(NextPatron());
            });
        }

        // ---------- shop ----------

        void OpenShop()
        {
            bool fromPause = state == GameState.Paused;
            if (!fromPause) { state = GameState.Shop; player.SetControl(false); }
            System.Action close = fromPause ? (System.Action)ShowPauseMenu : CloseModal;
            ui.ShowShop(Data, Buy, close);
        }

        /// <summary>Buys an upgrade, or applies/removes an owned wall theme. Returns a message.</summary>
        string Buy(Upgrade u)
        {
            var d = Data;
            bool owned = d.ownedUpgrades.Contains(u.Id);
            if (owned && u.IsTheme)
            {
                d.activeTheme = d.activeTheme == u.Id ? "" : u.Id;
            }
            else if (!owned)
            {
                if (d.coins < u.Price) return "Not enough coins yet.";
                d.coins -= u.Price;
                d.ownedUpgrades.Add(u.Id);
                if (u.IsTheme) d.activeTheme = u.Id;
                AudioManager.Play(Sfx.Coin);
                var badges = Achievements.UnlockNew(d);
                if (badges.Count > 0)
                {
                    AudioManager.Play(Sfx.Fanfare, 0.6f);
                    ui.ShowBanner("Achievement Unlocked!", badges[0].Title);
                }
            }
            world.ApplyUpgrades(d);
            ui.SetScore(d, true);
            SaveSystem.Save();
            return u.Name + (owned ? " updated." : " purchased!");
        }

        // ---------- pause / leave / save ----------

        void Pause()
        {
            stateBeforePause = state;
            state = GameState.Paused;
            Time.timeScale = 0f;
            player.SetControl(false);
            ui.SetPrompt("");
            SaveProgress();
            ShowPauseMenu();
        }

        void ShowPauseMenu()
        {
            ui.ShowPause(Resume, OpenJournal, OpenShop, () => SettingsUI.Open(ui.Modal, ShowPauseMenu, () =>
            {
                // progress was reset: restart the library from the first patron
                Time.timeScale = 1f;
                SceneManager.LoadScene(MainMenuBootstrap.LibrarySceneName);
            }), () =>
            {
                ReturnToDesk();
                Resume();
                ui.Toast("You are back at your desk.", 2.5f);
            }, () => ShowWelcome(true), Leave);
        }

        void Resume()
        {
            SaveSystem.EnterFullscreenIfWanted();   // the browser left fullscreen (Firefox, Safari): go back on this click
            ui.CloseModal();
            Time.timeScale = 1f;
            state = stateBeforePause;
            player.SetControl(true);
        }

        void Leave()
        {
            SaveProgress();
            SaveSystem.Flush();   // written now, before the scene changes
            Time.timeScale = 1f;
            SceneManager.LoadScene(MainMenuBootstrap.MenuSceneName);
        }

        void SaveProgress()
        {
            var d = Data;
            d.hasProgress = true;
            d.topicIndex = topicIndex;
            d.phase = (int)phase;
            d.heldBookId = held != null ? held.Topic.Id : "";
            SaveSystem.Save();
        }

        void OnApplicationQuit()
        {
            if (world != null) SaveProgress();
            SaveSystem.Flush();
        }
    }
}

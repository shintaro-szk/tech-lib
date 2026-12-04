using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace TechLib
{
    /// <summary>Step of the current patron interaction that is persisted.</summary>
    public enum Phase
    {
        Request = 0,      // patron is waiting for a book
        FollowUp = 1,     // book handed over, patron asks a question
        Explanation = 2,  // educational pop-up is showing
        Summary = 3       // service summary (points earned) is showing; already scored
    }

    [Serializable]
    public class SaveData
    {
        // progress
        public bool hasProgress;
        public int topicIndex;
        public int phase;
        public string heldBookId = "";
        public int cycle;
        public int followUpIndex;
        public int profileIndex = -1;
        public List<string> learnedIds = new List<string>();
        public bool tutorialDone;

        // scoring and rewards
        public int totalScore;
        public int coins;
        public int streak;
        public int bestStreak;
        public int perfectCount;
        public int patronsServed;
        public float fastestServe = 9999f;
        public List<string> ownedUpgrades = new List<string>();
        public List<string> unlockedBadges = new List<string>();
        public string activeTheme = "";
        // current patron (kept so resuming doesn't change the result)
        public int curWrongBooks;
        public int curWrongAnswers;
        public float curServeTime;
        // last service summary (shown again if the player resumes on it)
        public string summaryTitle = "";
        public List<string> summaryLines = new List<string>();

        // settings
        public float volume = 1f;         // master
        public float musicVolume = 1f;
        public float sfxVolume = 1f;
        public float sensitivity = SaveSystem.DefaultSensitivity;
        public bool fullscreen = true;
        public int pixelSize = 1;          // screen pixels per rendered pixel: 1 off, 2 soft, 3 retro
        public int settingsVersion = SaveSystem.SettingsVersion;   // old saves read 0 and get the new defaults once

        /// <summary>A new save with default values (JsonUtility also fills this one from the file).</summary>
        public SaveData() { }

        /// <summary>
        /// A new save with no progress that keeps the settings of another save.
        /// ": this()" first runs the default constructor, then the settings are copied.
        /// </summary>
        public SaveData(SaveData settingsFrom) : this()
        {
            volume = settingsFrom.volume;
            musicVolume = settingsFrom.musicVolume;
            sfxVolume = settingsFrom.sfxVolume;
            sensitivity = settingsFrom.sensitivity;
            fullscreen = settingsFrom.fullscreen;
            pixelSize = settingsFrom.pixelSize;
            settingsVersion = settingsFrom.settingsVersion;
        }
    }

    public static class SaveSystem
    {
        /// <summary>Look sensitivity slider range. The default is 20 % of the slider.</summary>
        public const float MinSensitivity = 0.05f, MaxSensitivity = 0.4f;
        public const float DefaultSensitivity = MinSensitivity + 0.2f * (MaxSensitivity - MinSensitivity);   // 0.12
        /// <summary>Increase this to give every save a new set of default settings once.</summary>
        public const int SettingsVersion = 2;

        static SaveData data;
        const string SaveFileName = "techlib_save.json";
        static string FilePath { get { return Path.Combine(Application.persistentDataPath, SaveFileName); } }
#if UNITY_WEBGL && !UNITY_EDITOR
        // In a browser, PlayerPrefs is stored in IndexedDB and is written at once by PlayerPrefs.Save().
        const string WebKey = "techlib_save";
#endif

        static string ReadRaw()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return PlayerPrefs.HasKey(WebKey) ? PlayerPrefs.GetString(WebKey) : null;
#else
            return File.Exists(FilePath) ? File.ReadAllText(FilePath) : null;
#endif
        }

        static void WriteRaw(string json)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            PlayerPrefs.SetString(WebKey, json);
            PlayerPrefs.Save();
#else
            File.WriteAllText(FilePath, json);
#endif
        }

        public static event Action SettingsChanged;

        public static SaveData Data
        {
            get
            {
                if (data == null) Load();
                return data;
            }
        }

        public static void Load()
        {
            data = new SaveData();
            try
            {
                string raw = ReadRaw();
                if (!string.IsNullOrEmpty(raw))
                {
                    // a field that is missing in the file keeps the value from the constructor;
                    // settingsVersion must read 0 for an old save, so clear it before reading
                    data = new SaveData { settingsVersion = 0 };
                    JsonUtility.FromJsonOverwrite(raw, data);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("TechLib: could not read save file, starting fresh. " + e.Message);
                data = new SaveData();
            }
            if (data.learnedIds == null) data.learnedIds = new List<string>();
            if (data.ownedUpgrades == null) data.ownedUpgrades = new List<string>();
            if (data.unlockedBadges == null) data.unlockedBadges = new List<string>();
            if (data.summaryLines == null) data.summaryLines = new List<string>();
            if (data.activeTheme == null) data.activeTheme = "";
            if (data.pixelSize < 1 || data.pixelSize > 3) data.pixelSize = 1;
            if (data.settingsVersion < SettingsVersion)
            {
                // one time for each save: the new default settings
                if (data.settingsVersion < 1)
                {
                    data.fullscreen = true;
                    data.pixelSize = 1;
                    data.sensitivity = DefaultSensitivity;
                }
                if (data.settingsVersion < 2)
                {
                    // version 2: master, music and sound effects start at 100 %
                    data.volume = 1f;
                    data.musicVolume = 1f;
                    data.sfxVolume = 1f;
                }
                data.settingsVersion = SettingsVersion;
                Save();
            }
            data.sensitivity = Mathf.Clamp(data.sensitivity, MinSensitivity, MaxSensitivity);
        }

        static bool dirty;

        /// <summary>
        /// Asks for a save. Many saves in the same frame become one write at the end of the frame (SaveFlusher),
        /// because a browser writes the whole save to its storage each time. The Admin Demo saves nothing.
        /// </summary>
        public static void Save()
        {
            if (IsDemo) return;
            if (!Application.isPlaying) { SaveNow(); return; }
            dirty = true;
            SaveFlusher.Ensure();
        }

        /// <summary>Writes a waiting save at once (before a scene change or when the app closes).</summary>
        public static void Flush()
        {
            if (dirty) SaveNow();
        }

        static void SaveNow()
        {
            dirty = false;
            if (IsDemo) return;
            try { WriteRaw(JsonUtility.ToJson(Data, true)); }
            catch (Exception e) { Debug.LogWarning("TechLib: could not write save file. " + e.Message); }
        }

        // ---------- Admin Demo ----------

        /// <summary>True while the Admin Demo runs: everything is maxed out and nothing is saved.</summary>
        public static bool IsDemo { get; private set; }

        /// <summary>
        /// Starts the Admin Demo with a maxed-out library in memory. The player's real save is not changed;
        /// ExitDemo brings it back. Only the settings are copied from the real save.
        /// </summary>
        public static void EnterDemo()
        {
            Flush();
            var real = Data;
            var d = new SaveData(real)   // the player's settings, nothing else
            {
                settingsVersion = SettingsVersion,
                hasProgress = true,
                tutorialDone = true,
                topicIndex = 0,
                phase = (int)Phase.Request,
                cycle = 2,                 // the later patrons, with the harder follow-up questions
                profileIndex = -1,         // the game picks the first patron
                totalScore = 20000,        // above the top rank (IT Sage)
                coins = 9999,
                streak = 25,
                bestStreak = 40,
                perfectCount = 100,
                patronsServed = 150,
                fastestServe = 12f,
                activeTheme = Upgrades.ThemeNavy,
            };
            foreach (var t in TopicDatabase.All) d.learnedIds.Add(t.Id);
            foreach (var u in Upgrades.All) d.ownedUpgrades.Add(u.Id);
            foreach (var a in Achievements.All) d.unlockedBadges.Add(a.Id);
            data = d;
            IsDemo = true;
            dirty = false;
        }

        /// <summary>Ends the Admin Demo and loads the player's real save again.</summary>
        public static void ExitDemo()
        {
            if (!IsDemo) return;
            IsDemo = false;
            dirty = false;
            Load();
        }

        /// <summary>Clears progress (topics, journal, tutorial) but keeps settings.</summary>
        public static void ResetProgress()
        {
            data = new SaveData(Data);   // keeps only the settings
            Save();
        }

        public static void MarkLearned(string id)
        {
            if (!Data.learnedIds.Contains(id)) Data.learnedIds.Add(id);
        }

        public static void ApplySettings()
        {
            AudioListener.volume = Data.volume;
            // Windows: sets the window mode. Web: the page enters fullscreen on the next tap or click (a browser rule).
            Browser.WantFullscreen(Data.fullscreen);
            if (SettingsChanged != null) SettingsChanged();
        }

        /// <summary>
        /// Goes back to fullscreen when the setting is On but the screen is not fullscreen
        /// (for example after the browser left fullscreen). Call it from a click or a key press:
        /// a browser allows fullscreen only then.
        /// </summary>
        public static void EnterFullscreenIfWanted()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (Data.fullscreen) Browser.WantFullscreen(true);
#endif
        }
    }

    /// <summary>Writes a waiting save at the end of the frame, and when the app pauses, loses focus or closes.</summary>
    public class SaveFlusher : MonoBehaviour
    {
        static SaveFlusher instance;

        public static void Ensure()
        {
            if (instance != null) return;
            var go = new GameObject("Save Flusher");
            go.hideFlags = HideFlags.HideInHierarchy;
            DontDestroyOnLoad(go);
            instance = go.AddComponent<SaveFlusher>();
        }

        void LateUpdate() { SaveSystem.Flush(); }
        void OnApplicationPause(bool paused) { if (paused) SaveSystem.Flush(); }
        void OnApplicationFocus(bool focused) { if (!focused) SaveSystem.Flush(); }
        void OnApplicationQuit() { SaveSystem.Flush(); }
    }
}

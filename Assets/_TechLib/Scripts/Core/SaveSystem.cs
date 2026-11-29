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
        public float volume = 0.8f;       // master
        public float musicVolume = 0.5f;
        public float sfxVolume = 0.8f;
        public float sensitivity = 0.15f;
        public bool fullscreen = true;
        public int pixelSize = 2;          // screen pixels per rendered pixel: 1 off, 2 soft, 3 retro
    }

    public static class SaveSystem
    {
        static SaveData data;
        static string FilePath { get { return Path.Combine(Application.persistentDataPath, "techlib_save.json"); } }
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
                    data = JsonUtility.FromJson<SaveData>(raw) ?? new SaveData();
                else if (Application.isMobilePlatform)
                    data.pixelSize = 3;   // first start on a phone or tablet: the Retro style is cheaper to render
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
            if (data.pixelSize < 1 || data.pixelSize > 3) data.pixelSize = 2;
        }

        public static void Save()
        {
            try { WriteRaw(JsonUtility.ToJson(Data, true)); }
            catch (Exception e) { Debug.LogWarning("TechLib: could not write save file. " + e.Message); }
        }

        /// <summary>Clears progress (topics, journal, tutorial) but keeps settings.</summary>
        public static void ResetProgress()
        {
            var old = Data;
            data = new SaveData
            {
                volume = old.volume,
                musicVolume = old.musicVolume,
                sfxVolume = old.sfxVolume,
                sensitivity = old.sensitivity,
                fullscreen = old.fullscreen,
                pixelSize = old.pixelSize
            };
            Save();
        }

        public static void MarkLearned(string id)
        {
            if (!Data.learnedIds.Contains(id)) Data.learnedIds.Add(id);
        }

        public static void ApplySettings()
        {
            AudioListener.volume = Data.volume;
#if !UNITY_WEBGL || UNITY_EDITOR
            // A browser allows fullscreen only after a click, so the web build changes it only from the Settings button.
            Screen.fullScreenMode = Data.fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
#endif
            if (SettingsChanged != null) SettingsChanged();
        }
    }
}

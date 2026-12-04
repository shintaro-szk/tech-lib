using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace TechLib
{
    public enum Phase
    {
        Request = 0,
        FollowUp = 1,
        Explanation = 2,
        Summary = 3
    }

    [Serializable]
    public class SaveData
    {
        public bool hasProgress;
        public int topicIndex;
        public int phase;
        public string heldBookId = "";
        public int cycle;
        public int followUpIndex;
        public int profileIndex = -1;
        public List<string> learnedIds = new List<string>();
        public bool tutorialDone;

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
        public int curWrongBooks;
        public int curWrongAnswers;
        public float curServeTime;
        public string summaryTitle = "";
        public List<string> summaryLines = new List<string>();

        public float volume = 1f;
        public float musicVolume = 1f;
        public float sfxVolume = 1f;
        public float sensitivity = SaveSystem.DefaultSensitivity;
        public bool fullscreen = true;
        public int pixelSize = 1;
        public int settingsVersion = SaveSystem.SettingsVersion;

        public SaveData() { }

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
        public const float MinSensitivity = 0.05f, MaxSensitivity = 0.4f;
        public const float DefaultSensitivity = MinSensitivity + 0.2f * (MaxSensitivity - MinSensitivity);
        public const int SettingsVersion = 2;

        static SaveData data;
        const string SaveFileName = "techlib_save.json";
        static string FilePath { get { return Path.Combine(Application.persistentDataPath, SaveFileName); } }
#if UNITY_WEBGL && !UNITY_EDITOR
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
                if (data.settingsVersion < 1)
                {
                    data.fullscreen = true;
                    data.pixelSize = 1;
                    data.sensitivity = DefaultSensitivity;
                }
                if (data.settingsVersion < 2)
                {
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

        public static void Save()
        {
            if (IsDemo) return;
            if (!Application.isPlaying) { SaveNow(); return; }
            dirty = true;
            SaveFlusher.Ensure();
        }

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

        public static bool IsDemo { get; private set; }

        public static void EnterDemo()
        {
            Flush();
            var real = Data;
            var d = new SaveData(real)
            {
                settingsVersion = SettingsVersion,
                hasProgress = true,
                tutorialDone = true,
                topicIndex = 0,
                phase = (int)Phase.Request,
                cycle = 2,
                profileIndex = -1,
                totalScore = 20000,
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

        public static void ExitDemo()
        {
            if (!IsDemo) return;
            IsDemo = false;
            dirty = false;
            Load();
        }

        public static void ResetProgress()
        {
            data = new SaveData(Data);
            Save();
        }

        public static void MarkLearned(string id)
        {
            if (!Data.learnedIds.Contains(id)) Data.learnedIds.Add(id);
        }

        public static void ApplySettings()
        {
            AudioListener.volume = Data.volume;
            Browser.WantFullscreen(Data.fullscreen);
            if (SettingsChanged != null) SettingsChanged();
        }

        public static void EnterFullscreenIfWanted()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (Data.fullscreen) Browser.WantFullscreen(true);
#endif
        }
    }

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

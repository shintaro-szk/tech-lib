using System.Collections.Generic;
using UnityEngine;

namespace TechLib
{
    public enum Sfx { Click, PageTurn, Pickup, Place, Chime, Footstep, Correct, Wrong, Coin, Fanfare }

    /// <summary>
    /// Plays music and sound effects. Every clip is synthesized in C# at startup, so the game has sound
    /// without imported audio files. To use real recordings, put AudioClips in Resources/Audio named after
    /// the Sfx value (e.g. "PageTurn") or "Music"; those override the synthesized ones.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        const int Rate = 44100;
        static AudioManager instance;

        AudioSource music;
        AudioSource sfx;
        readonly Dictionary<Sfx, AudioClip> clips = new Dictionary<Sfx, AudioClip>();

        public static AudioManager Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("AudioManager");
                    DontDestroyOnLoad(go);
                    instance = go.AddComponent<AudioManager>();
                    instance.Init();
                }
                return instance;
            }
        }

        public static void Play(Sfx s, float volume = 1f) { Instance.PlaySfx(s, volume); }

        void Init()
        {
            music = gameObject.AddComponent<AudioSource>();
            music.loop = true;
            music.playOnAwake = false;
            sfx = gameObject.AddComponent<AudioSource>();
            sfx.playOnAwake = false;

            clips[Sfx.Click] = Load("Click") ?? Tone("Click", new[] { 880f }, 0.05f, 0.25f, 0.002f, 40f);
            clips[Sfx.PageTurn] = Load("PageTurn") ?? Noise("PageTurn", 0.28f, 0.35f, 0.75f);
            clips[Sfx.Pickup] = Load("Pickup") ?? Thump("Pickup", 0.12f, 180f, 0.5f);
            clips[Sfx.Place] = Load("Place") ?? Thump("Place", 0.16f, 110f, 0.6f);
            clips[Sfx.Chime] = Load("Chime") ?? Chime("Chime");
            clips[Sfx.Footstep] = Load("Footstep") ?? Thump("Footstep", 0.09f, 70f, 0.35f);
            clips[Sfx.Correct] = Load("Correct") ?? Tone("Correct", new[] { 523.25f, 659.25f, 783.99f }, 0.45f, 0.25f, 0.01f, 5f);
            clips[Sfx.Wrong] = Load("Wrong") ?? Tone("Wrong", new[] { 220f, 207.65f }, 0.3f, 0.22f, 0.01f, 8f);
            clips[Sfx.Coin] = Load("Coin") ?? Tone("Coin", new[] { 987.77f, 1318.51f }, 0.22f, 0.22f, 0.003f, 12f);
            clips[Sfx.Fanfare] = Load("Fanfare") ?? Tone("Fanfare", new[] { 523.25f, 659.25f, 783.99f, 1046.5f, 1046.5f }, 1.0f, 0.25f, 0.01f, 3f);

            music.clip = Load("Music") ?? AmbientMusic();
            SaveSystem.SettingsChanged += ApplyVolumes;
            ApplyVolumes();
            music.Play();
        }

        void OnDestroy() { SaveSystem.SettingsChanged -= ApplyVolumes; }

        void ApplyVolumes()
        {
            var d = SaveSystem.Data;
            music.volume = d.musicVolume;
            sfx.volume = d.sfxVolume;
        }

        void PlaySfx(Sfx s, float volume)
        {
            AudioClip c;
            if (clips.TryGetValue(s, out c) && c != null)
            {
                sfx.pitch = s == Sfx.Footstep ? Random.Range(0.85f, 1.15f) : 1f;
                sfx.PlayOneShot(c, volume);
            }
        }

        static AudioClip Load(string name) { return Resources.Load<AudioClip>("Audio/" + name); }

        // ---------- synthesis ----------

        static AudioClip Make(string name, float[] samples)
        {
            var clip = AudioClip.Create(name, samples.Length, 1, Rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        static AudioClip Tone(string name, float[] freqs, float length, float amp, float attack, float decay)
        {
            int n = (int)(length * Rate);
            var s = new float[n];
            float seg = length / freqs.Length;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                int k = Mathf.Min(freqs.Length - 1, (int)(t / seg));
                float lt = t - k * seg;
                float env = Mathf.Min(1f, lt / attack) * Mathf.Exp(-lt * decay);
                s[i] = Mathf.Sin(2f * Mathf.PI * freqs[k] * t) * env * amp;
            }
            return Make(name, s);
        }

        static AudioClip Noise(string name, float length, float amp, float smoothing)
        {
            int n = (int)(length * Rate);
            var s = new float[n];
            var rng = new System.Random(7);
            float prev = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n;
                float env = Mathf.Sin(t * Mathf.PI) * (1f - t * 0.5f);
                float raw = (float)(rng.NextDouble() * 2 - 1);
                prev = Mathf.Lerp(raw, prev, smoothing);
                s[i] = prev * env * amp;
            }
            return Make(name, s);
        }

        static AudioClip Thump(string name, float length, float freq, float amp)
        {
            int n = (int)(length * Rate);
            var s = new float[n];
            var rng = new System.Random(3);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Exp(-t * 35f);
                float f = freq * (1f - t * 2f);
                float noise = (float)(rng.NextDouble() * 2 - 1) * 0.25f * Mathf.Exp(-t * 80f);
                s[i] = (Mathf.Sin(2f * Mathf.PI * f * t) + noise) * env * amp;
            }
            return Make(name, s);
        }

        static AudioClip Chime(string name)
        {
            int n = (int)(1.2f * Rate);
            var s = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float a = Mathf.Sin(2f * Mathf.PI * 1046.5f * t) * Mathf.Exp(-t * 4f);
                float t2 = Mathf.Max(0f, t - 0.18f);
                float b = t > 0.18f ? Mathf.Sin(2f * Mathf.PI * 784f * t2) * Mathf.Exp(-t2 * 3.5f) : 0f;
                s[i] = (a * 0.6f + b * 0.6f) * 0.3f;
            }
            return Make(name, s);
        }

        /// <summary>A soft, slow chord progression (Cmaj7 - Am7 - Fmaj7 - G6) as a seamless loop.</summary>
        static AudioClip AmbientMusic()
        {
            float[][] chords =
            {
                new[] { 130.81f, 164.81f, 196.00f, 246.94f },
                new[] { 110.00f, 130.81f, 164.81f, 196.00f },
                new[] { 87.31f, 130.81f, 174.61f, 220.00f },
                new[] { 98.00f, 146.83f, 196.00f, 246.94f },
            };
            float chordLen = 4f;
            int per = (int)(chordLen * Rate);
            var s = new float[per * chords.Length];
            float[] melody = { 523.25f, 587.33f, 659.25f, 783.99f, 659.25f, 587.33f, 523.25f, 440f };
            for (int c = 0; c < chords.Length; c++)
            {
                for (int i = 0; i < per; i++)
                {
                    float t = i / (float)Rate;
                    float env = Mathf.Clamp01(t / 0.8f) * Mathf.Clamp01((chordLen - t) / 0.8f);
                    float v = 0f;
                    foreach (var f in chords[c])
                        v += Mathf.Sin(2f * Mathf.PI * f * t) * 0.6f + Mathf.Sin(2f * Mathf.PI * f * 2f * t) * 0.12f;
                    v *= 0.045f * env;

                    // gentle plucked melody, two notes per chord
                    float noteLen = chordLen / 2f;
                    int ni = (c * 2 + (int)(t / noteLen)) % melody.Length;
                    float nt = t % noteLen;
                    v += Mathf.Sin(2f * Mathf.PI * melody[ni] * nt) * Mathf.Exp(-nt * 2.2f) * 0.05f;

                    s[c * per + i] = v;
                }
            }
            return Make("AmbientMusic", s);
        }
    }
}

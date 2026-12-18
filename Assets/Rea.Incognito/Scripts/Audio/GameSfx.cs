using System;
using Incognito.Eye;
using Incognito.Hacking;
using Incognito.World;
using Unity.Shared.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Incognito.Audio
{
    /// <summary>
    /// The sounds the original never had, synthesised at start-up (no sample files): a bullet
    /// shoving an NPC, a conversation starting, the console view switching on and off, a hack
    /// opening on its target, a reboot and an overwrite landing, the eye cursor changing mode, the
    /// title starting the game and the player walking off a room's edge. The original's own clips
    /// (footsteps, weapon, door, flick, typing) stay where they are. Quiet next to those, and
    /// silent when the player's profile mutes sound effects.
    /// </summary>
    public sealed class GameSfx : MonoBehaviour
    {
        private const int Rate = 44100;
        private const float BaseVolume = 0.45f;

        private static GameSfx instance;

        private AudioSource source;
        private AudioClip shove, talk, consoleOn, consoleOff, hackOpen, reboot, overwrite, cursorTick, start, edge;
        private GameSession session;
        private HackingOverlay overlay;
        private EyeCursor cursor;
        private bool lastInverted;
        private bool lastHacking;
        private EyeCursorMode lastMode;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install()
        {
            var host = new GameObject("GameSfx");
            DontDestroyOnLoad(host);
            instance = host.AddComponent<GameSfx>();
        }

        /// <summary>The title's start_game(): a low chime as the street fades in.</summary>
        public static void PlayStart() => instance?.Play(instance.start, 0.8f);

        private void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;

            shove = Make("sfx_gen_shove", 0.22f, t => Noise() * Env(t, 0.002f, 0.2f) * 0.5f + Sine(90f - 40f * t, t) * Env(t, 0.004f, 0.22f));
            talk = Make("sfx_gen_talk", 0.28f, t => Sine(t < 0.12f ? 660f : 880f, t) * Env(t % 0.14f, 0.005f, 0.13f) * 0.5f);
            consoleOn = Make("sfx_gen_console_on", 0.35f, t => (Square(200f + 900f * t / 0.35f, t) * 0.25f + Sine(400f + 1800f * t / 0.35f, t) * 0.4f) * Env(t, 0.01f, 0.35f));
            consoleOff = Make("sfx_gen_console_off", 0.3f, t => (Square(1100f - 900f * t / 0.3f, t) * 0.25f + Sine(2200f - 1800f * t / 0.3f, t) * 0.4f) * Env(t, 0.01f, 0.3f));
            hackOpen = Make("sfx_gen_hack_open", 0.3f, t => Square(t < 0.1f ? 1046f : t < 0.2f ? 1318f : 1568f, t) * Env(t % 0.1f, 0.003f, 0.09f) * 0.3f);
            reboot = Make("sfx_gen_reboot", 0.7f, t => (Sine(t < 0.35f ? 900f - 1400f * t : 400f + 1600f * (t - 0.35f), t) * 0.5f + Square(60f, t) * 0.08f) * Env(t, 0.01f, 0.7f));
            overwrite = Make("sfx_gen_overwrite", 0.6f, t => (Square(Mathf.Floor(t * 40f) % 3f * 300f + 200f, t) * 0.3f + Noise() * 0.25f) * Env(t, 0.005f, 0.6f));
            cursorTick = Make("sfx_gen_cursor", 0.06f, t => Sine(2400f, t) * Env(t, 0.001f, 0.06f) * 0.35f);
            start = Make("sfx_gen_start", 1.4f, t => (Sine(110f, t) * 0.5f + Sine(164.8f, t) * 0.3f + Sine(220f * (1f + 0.002f * Mathf.Sin(t * 30f)), t) * 0.25f) * Env(t, 0.05f, 1.4f));
            edge = Make("sfx_gen_edge", 0.8f, t => Noise() * Mathf.Sin(Mathf.PI * t / 0.8f) * 0.25f * (0.5f + 0.5f * Mathf.Sin(t * 9f)));

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            if (session != null) session.Played -= OnPlayed;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (session != null) session.Played -= OnPlayed;
            session = FindAnyObjectByType<GameSession>();
            if (session != null) session.Played += OnPlayed;
            overlay = FindAnyObjectByType<HackingOverlay>();
            cursor = FindAnyObjectByType<EyeCursor>();
            lastInverted = false;
            lastHacking = false;
            lastMode = cursor != null ? cursor.Mode : default;
        }

        private void OnPlayed(GameEvent e)
        {
            switch (e)
            {
                case NpcShoved _: Play(shove, 0.9f); break;
                case ConversationStarted _: Play(talk, 0.7f); break;
                case ConsoleObjectRebooted _: Play(reboot, 0.7f); break;
                case ConsoleObjectOverwritten _: Play(overwrite, 0.6f); break;
                case SideExitReached _: Play(edge, 0.6f); break;
            }
        }

        private void Update()
        {
            if (overlay != null)
            {
                bool inverted = overlay.Session.Inverted;
                if (inverted != lastInverted) Play(inverted ? consoleOn : consoleOff, 0.6f);
                lastInverted = inverted;

                bool hacking = overlay.Session.Target != null;
                if (hacking && !lastHacking) Play(hackOpen, 0.6f);
                lastHacking = hacking;
            }
            if (cursor != null)
            {
                EyeCursorMode mode = cursor.Mode;
                if (mode != lastMode && !lastInverted) Play(cursorTick, 0.6f);
                lastMode = mode;
            }
        }

        private void Play(AudioClip clip, float volume)
        {
            if (clip == null || source == null) return;
            float sfx = SfxVolume();
            if (sfx <= 0f) return;
            source.PlayOneShot(clip, BaseVolume * volume * sfx);
        }

        private static float SfxVolume()
        {
            if (!Profiles.IsConfigured) return 1f;
            try
            {
                var common = Profiles.Current.Settings.Common;
                return common.MuteSfx ? 0f : Mathf.Clamp01(common.SfxVolume);
            }
            catch (Exception)
            {
                return 1f;
            }
        }

        // ---------------------------------------------------------------- synthesis

        private static readonly System.Random Rng = new System.Random(7);

        private static AudioClip Make(string name, float seconds, Func<float, float> wave)
        {
            int n = Mathf.CeilToInt(seconds * Rate);
            var data = new float[n];
            for (int i = 0; i < n; i++) data[i] = Mathf.Clamp(wave(i / (float)Rate), -1f, 1f);
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static float Sine(float hz, float t) => Mathf.Sin(2f * Mathf.PI * hz * t);

        private static float Square(float hz, float t) => Mathf.Repeat(hz * t, 1f) < 0.5f ? 1f : -1f;

        private static float Noise() => (float)(Rng.NextDouble() * 2.0 - 1.0);

        private static float Env(float t, float attack, float length)
        {
            if (t < 0f || t > length) return 0f;
            if (t < attack) return t / attack;
            float k = 1f - (t - attack) / Mathf.Max(0.0001f, length - attack);
            return k * k;
        }
    }
}

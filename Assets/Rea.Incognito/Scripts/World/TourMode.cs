using System;
using System.Collections;
using Incognito.Controls;
using Incognito.Hacking;
using Incognito.Npc;
using Incognito.Settings;
using Incognito.Terminal;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Incognito.World
{
    /// <summary>
    /// The self-playing showcase, started with <c>--tour</c> (run.ps1's Tour): a pilot that feeds
    /// <see cref="GameInput.Current"/> the snapshot a player's keyboard and mouse would, so every
    /// script plays it through its usual input path. It starts the game from the title, reads the
    /// poem, clicks a lamppost, looks at and talks to the NPC, draws, aims and fires the gun, opens
    /// the console on the NPC and types into it, takes the door into the shop, walks back out and
    /// off onto 2nd Avenue, then returns to the title and plays again. A real Escape or click quits.
    /// The game keeps no saves or scores, so nothing the tour does is kept.
    /// </summary>
    public sealed class TourMode : MonoBehaviour
    {
        public const string Flag = "--tour";

        private const float StepTimeout = 25f;
        private const float RealInputGrace = 2f;

        public static bool Active { get; private set; }

        private static TourMode instance;

        private bool left, right, shift;
        private bool draw, aimPress, aimRelease, click, fireRelease, consoleToggle, door, escape, anyKey;
        private Vector2 pointer;
        private Vector2 pointerGoal;
        private float startedAt;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), Flag) < 0) return;
            Active = true;
            var host = new GameObject("TourMode");
            DontDestroyOnLoad(host);
            instance = host.AddComponent<TourMode>();
            Debug.Log("Incognito: tour started (" + Flag + "); Escape or a click quits.");
        }

        /// <summary>
        /// This frame's input while the tour plays (<see cref="GameInput"/> calls it in place of the
        /// devices). <paramref name="real"/> is what the devices read: Escape or a click there ends the tour.
        /// </summary>
        public static InputSnapshot Next(InputSnapshot real)
        {
            if (instance == null) return real;
            bool ended = real.EscapePressed || real.LeftClickPressed || real.AimPressed;
            if (ended && Application.isFocused && Time.realtimeSinceStartup - instance.startedAt > RealInputGrace)
            {
                Debug.Log("Incognito: the tour ended on a real " + (real.EscapePressed ? "Escape" : "click") + ".");
                Application.Quit();
                return default;
            }
            return instance.Take();
        }

        private void Start()
        {
            startedAt = Time.realtimeSinceStartup;
            pointer = pointerGoal = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            StartCoroutine(Loop());
        }

        private void Update()
        {
            pointer = Vector2.Lerp(pointer, pointerGoal, 1f - Mathf.Exp(-6f * Time.unscaledDeltaTime));
        }

        private InputSnapshot Take()
        {
            var s = new InputSnapshot
            {
                MoveLeftHeld = left,
                MoveRightHeld = right,
                ShiftHeld = shift,
                DrawPressed = draw,
                AimPressed = aimPress,
                AimReleased = aimRelease,
                LeftClickPressed = click,
                LeftClickHeld = click,
                FireReleased = fireRelease,
                ConsoleTogglePressed = consoleToggle,
                DoorUsePressed = door,
                EscapePressed = escape,
                AnyKeyDown = anyKey || click,
                PointerScreenPosition = new Vec2(pointer.x, pointer.y),
            };
            draw = aimPress = aimRelease = click = fireRelease = consoleToggle = door = escape = anyKey = false;
            return s;
        }

        private IEnumerator Loop()
        {
            while (true)
            {
                yield return Title();
                yield return Street();
                yield return Shop();
                yield return SecondAvenue();
                SceneManager.LoadScene("Titlescreen");
                yield return null;
            }
        }

        private IEnumerator Title()
        {
            yield return Until(() => FindAnyObjectByType<TitleScreen>() != null);
            yield return Wait(3f);
            anyKey = true;
            yield return UntilRoom("Street00");
        }

        private IEnumerator Street()
        {
            yield return Wait(6f);
            Room room = FindAnyObjectByType<Room>();
            if (room == null || room.Player == null) yield break;

            // A lamppost on the way: walk up to it and click it.
            yield return WalkTo(room, 9100f, false);
            PropDescription prop = Nearest<PropDescription>(room);
            if (prop != null)
            {
                yield return PointAt(prop.transform.position);
                yield return Click();
                yield return Wait(3.5f);
            }

            // The NPC: look at her, call her over to talk.
            var npc = FindAnyObjectByType<NpcController>();
            if (npc != null && npc.Patrol != null)
            {
                yield return WalkTo(room, () => npc.Patrol.PositionX + 650f, true);
                yield return PointAt(npc.transform.position);
                yield return Click();
                yield return Wait(3.5f);
                yield return Tap(() => aimPress = true);
                yield return Tap(() => aimRelease = true);
                yield return PointAt(npc.transform.position);
                yield return Click();
                yield return Wait(4f);
                yield return Tap(() => aimPress = true);
                yield return Tap(() => aimRelease = true);
            }

            // The gun: draw, aim, fire a few shots, holster.
            yield return Tap(() => draw = true);
            yield return Wait(1.2f);
            yield return Tap(() => aimPress = true);
            for (int i = 0; i < 3; i++)
            {
                Vector3 target = npc != null ? npc.transform.position : room.Player.transform.position + Vector3.left * 4f;
                yield return PointAt(target + Vector3.up * (0.6f - 0.6f * i));
                yield return Tap(() => click = true);
                yield return Tap(() => fireRelease = true);
                yield return Wait(0.9f);
            }
            yield return Tap(() => aimRelease = true);
            yield return Wait(0.8f);
            yield return Tap(() => draw = true);
            yield return Wait(1.5f);

            // The console: Q, a click on the NPC, a few typed commands, Escape, Q.
            var overlay = FindAnyObjectByType<HackingOverlay>();
            if (npc != null && overlay != null && overlay.Prompt != null)
            {
                yield return WalkTo(room, () => npc.Patrol.PositionX + 600f, false);
                yield return Tap(() => consoleToggle = true);
                yield return Wait(2f);
                yield return PointAt(npc.transform.position);
                yield return Click();
                yield return Until(() => overlay.Prompt.IsShowing && overlay.Prompt.Slide.Current == CommandPromptSlide.Mode.Idle, 5f);
                string sheep = GameSettings.Content.Npcs.Length > 0 ? GameSettings.Content.Npcs[0].SheepId : "0097";
                foreach (string command in new[] { "help", "list sheep", "reboot " + sheep })
                {
                    yield return Wait(1.5f);
                    if (overlay.Prompt.IsShowing) overlay.Prompt.Submit(command);
                    yield return Wait(2.5f);
                }
                if (CommandPrompt.CapturesKeyboard) yield return Tap(() => escape = true);
                yield return Until(() => !CommandPrompt.CapturesKeyboard, 5f);
                yield return Wait(0.5f);
                yield return Tap(() => consoleToggle = true);
                yield return Wait(1.5f);
            }

            // The pawn shop's door.
            var street = Array.Find(GameSettings.Content.Rooms, r => r.Id == SceneManager.GetActiveScene().name);
            if (street != null && street.Doors.Length > 0)
            {
                yield return WalkTo(room, street.Doors[0].X, true);
                yield return Wait(0.6f);
                yield return Tap(() => door = true);
                yield return UntilRoom("Shop");
            }
        }

        private IEnumerator Shop()
        {
            if (SceneManager.GetActiveScene().name != "Shop") yield break;
            yield return Wait(2.5f);
            Room room = FindAnyObjectByType<Room>();
            if (room == null || room.Player == null) yield break;
            yield return Hold(true, false, 4f);
            yield return Wait(2f);
            yield return WalkTo(room, room.RoomWidth + 200f, true);
            yield return UntilRoom("Street00");
            yield return Wait(1.5f);
            room = FindAnyObjectByType<Room>();
            if (room != null && room.Player != null) yield return WalkTo(room, room.RoomWidth + 200f, true);
            yield return UntilRoom("Street01");
        }

        private IEnumerator SecondAvenue()
        {
            if (SceneManager.GetActiveScene().name != "Street01") yield break;
            yield return Wait(1.5f);
            yield return Hold(false, true, 7f, sprint: true);
            yield return Wait(1.5f);
        }

        // ---------------------------------------------------------------- steps

        private IEnumerator WalkTo(Room room, float x, bool sprint) => WalkTo(room, () => x, sprint);

        private IEnumerator WalkTo(Room room, Func<float> x, bool sprint)
        {
            float until = Time.time + StepTimeout;
            while (Time.time < until && room != null && room.Player != null && room.Player.State != null)
            {
                float dx = x() - room.Player.State.PositionX;
                if (Mathf.Abs(dx) < 60f) break;
                left = dx < 0f;
                right = dx > 0f;
                shift = sprint && Mathf.Abs(dx) > 900f;
                pointerGoal = new Vector2(Screen.width * (dx < 0f ? 0.3f : 0.7f), Screen.height * 0.55f);
                yield return null;
            }
            left = right = shift = false;
            yield return Wait(0.4f);
        }

        private IEnumerator Hold(bool goLeft, bool goRight, float seconds, bool sprint = false)
        {
            left = goLeft;
            right = goRight;
            shift = sprint;
            yield return Wait(seconds);
            left = right = shift = false;
        }

        private IEnumerator PointAt(Vector3 world)
        {
            var cam = Camera.main;
            if (cam == null) yield break;
            Vector3 p = cam.WorldToScreenPoint(world);
            pointerGoal = new Vector2(p.x, p.y);
            yield return Wait(0.9f);
            pointer = pointerGoal;
        }

        private IEnumerator Click()
        {
            yield return Tap(() => click = true);
        }

        private static IEnumerator Tap(Action press)
        {
            press();
            yield return null;
            yield return null;
        }

        private static IEnumerator Wait(float seconds)
        {
            yield return new WaitForSeconds(seconds);
        }

        private static IEnumerator Until(Func<bool> done, float timeout = StepTimeout)
        {
            float until = Time.time + timeout;
            while (!done() && Time.time < until) yield return null;
        }

        private static IEnumerator UntilRoom(string scene) =>
            Until(() => SceneManager.GetActiveScene().name == scene && FindAnyObjectByType<Room>() is Room r && r.Player != null && r.Player.State != null);

        private static T Nearest<T>(Room room) where T : Component
        {
            T best = null;
            float bestDx = float.MaxValue;
            foreach (T c in FindObjectsByType<T>(FindObjectsSortMode.None))
            {
                float dx = Mathf.Abs(c.transform.position.x - room.Player.transform.position.x);
                if (dx < bestDx) { bestDx = dx; best = c; }
            }
            return best;
        }
    }
}

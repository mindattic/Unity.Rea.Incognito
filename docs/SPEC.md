---
layer: spec
status: living
---
# Unity.Rea.Incognito — Product specification

> The complete product, written down before it is built (owner, 2026-11-30, MAT-T360). Every epic, feature and
> story the finished product will have is listed here, built or not. The ticket tree mirrors this file one to one:
> every ID below is a ticket. Nothing gets built unless it is here, and anything taken out of here is closed wont-do
> in the tree. `docs/RELEASE.md` says which part of this the current milestone delivers.

## 1. Product definition
A **product** in `docs/ECOSYSTEM.md` (Games): a Unity.Rea faithful port; owner rule: fix bugs only, never change the gameplay.
A Unity 6 rebuild of the owner's GameMaker 8 *Incognito* (2013): a 2D side-on point-and-click stealth adventure with a close camera, an eyeball cursor, NPC suspicion, a hacking console and a pistol.

The finished product is the original game, faithfully reproduced (fix bugs only, never change the gameplay), shipped as Installed Windows players, with its online-ready mode proven between two machines.

## 2. Scope boundary
### 2.1 In the product
- Player movement, the close camera and the eyeball cursor
- NPC patrols and the suspicion meter
- The hacking overlay and the typed command console
- The pistol: equip, aim, fire
- The original rooms with their art, audio and fonts
- Online play on the shared Unity.Multiplayer kit beside local play
- Installed Windows players, headless launch for tooling

### 2.2 Never in the product
A request that lands here is closed wont-do, not filed as proposed.
- Any change to gameplay, controls feel or content (owner rule).
- Original content verified dead (RECONSTRUCTION section 10, BIBLE): it stays unported.
- New rooms, story or stealth systems beyond the original.
- Mobile, console or store builds.

## 3. Users and roles
- **The owner**: plays it, signs off each milestone.
- **Players**: one player locally, or players online through the kit.
- **Agents and tooling**: headless launch and the parity tour harness.

## 4. Requirements
Status is **built** (closed ticket, with evidence) or the milestone that delivers it: **MS-86** (active, `docs/RELEASE.md`) or **MS-141** (planned, the finished product). Every unbuilt item is approved and prioritised in build order; the planner splits a story into tasks when the queue reaches it.

### E1. Player, camera and cursor — U.INC-T74 — built
How the player moves, sees and points, as the 2013 original

#### F1.1 Movement and camera — U.INC-T75 — built
Walk bob, sprint, facing, close camera and screen ratio

- **S1.1.1 Player locomotion** — U.INC-T3 — built
  Port player locomotion: triangle-wave walk bob, sprint acceleration/friction, and facing flip
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T3 closed.
- **S1.1.2 Close-framing camera** — U.INC-T4 — built
  Port the close-framing camera: edge-pinned horizontal lock by facing with mouse-driven vertical pan
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T4 closed.
- **S1.1.3 Screen ratio and letterbox** — U.INC-T32 — built
  Build order 14 of 17: port obj_startup's screen-ratio setup and display handling (1920x1080 reference, letterbox on other aspects, start fullscreen from the title, window and fullscreen toggle parity with obj_game and obj_debug), with a test of the scaling maths in Core
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T32 closed.

#### F1.2 Cursor and interaction — U.INC-T76 — built
Eyeball cursor, look and talk modes, HUD clicks

- **S1.2.1 Eyeball cursor** — U.INC-T5 — built
  Port the eyeball cursor: pupil parallax tracking, randomized blink, and mode-based cursor sprite swap
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T5 closed.
- **S1.2.2 Look and talk cursor modes** — U.INC-T6 — built
  Port cursor mode cycling: mouse-wheel toggle between look (hover description) and talk (walk-to NPC, start conversation)
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T6 closed.
- **S1.2.3 HUD pistol icon and GUI clicks** — U.INC-T30 — built
  Build order 12 of 17: port the HUD pistol icon and GUI-layer clicks (obj_icon_pistol rises to room_height - sprite_height at x = room_width - icon width - 40 while the gun is out, spr_icon_pistol_selected when drawn, obj_mouse_gui click toggles the gun via toggle_gun and plays sfx_flick on a program icon, selects a console on a click), so the HUD gun toggle works as in the original
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T30 closed.
- **S1.2.4 NPC brain-select art** — U.INC-T39 — built
  Draw the live original art the U.INC-T29 sweep imported but nothing wires yet: obj_npc's spr_brain_select over the NPC while the console is on (inverted, drawn after its inverted-blend self copy), obj_mouse_gui's spr_cursor_arrow in the GUI layer while over_gui and not aiming, and obj_gui_menu's spr_stealthwall dashboard backdrop that fades in (0.025/step) while the mouse is over the bottom sprite_get_height(spr_program) px with the gun off and the console off, and out otherwise, so the console view and HUD look as in the original
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T39 closed.

### E2. Stealth and hacking — U.INC-T77 — built
NPC suspicion, the hacking console and the pistol

#### F2.1 NPCs and suspicion — U.INC-T78 — built
Patrols and the suspicion meter

- **S2.1.1 NPC patrol and suspicion meter** — U.INC-T8 — built
  Port NPC patrol and the Shadowrun-style suspicion meter (proximity, mutual facing, player-looking-down)
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T8 closed.

#### F2.2 Hacking consoles — U.INC-T79 — built
The hacking overlay and the typed command console

- **S2.2.1 Hacking console overlay** — U.INC-T7 — built
  Port the hacking console overlay triggered by pointer-mode click on an NPC
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T7 closed.
- **S2.2.2 Typed command console** — U.INC-T10 — built
  Port the typed command console (help/list/reboot/overwrite/clear) for querying nearby objects
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T10 closed.

#### F2.3 Weapon — U.INC-T80 — built
Equip, aim and fire

- **S2.3.1 Weapon equip, aim and fire** — U.INC-T9 — built
  Port the weapon equip/aim/fire state machine with arm-pivot aiming and a traveling bullet
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T9 closed.
- **S2.3.2 Muzzle smoke** — U.INC-T41 — built
  Firing never puffs the muzzle smoke: shoot_bullet.gml calls effect_create_below(ef_smoke, originX, originY, 1, c_black) at the muzzle on every shot, but PlayerWeapon's muzzleEffect hook is never assigned by any builder, so no smoke shows; port GameMaker's small black ef_smoke puff (below the player, at the muzzle) as a code-built effect wired on every shot - found by U.INC-T34's BIBLE sync
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T41 closed.

### E3. Rooms and presentation — U.INC-T81 — built
The original rooms with their art, audio and fonts

#### F3.1 Rooms — U.INC-T82 — built
Title, streets and shop as in the original

- **S3.1.1 The original rooms** — U.INC-T11 — built
  Port street00/street01/shop/titlescreen rooms as Unity scenes with parallax props, SFX, and music
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T11 closed.
- **S3.1.2 Only the original rooms ship** — U.INC-T16 — built
  Ship only the original's rooms in the Windows build: drop the dev PlayerSandbox scene from EditorBuildSettings (RoomSceneBuilder) and set productName to Incognito so the window is not titled Unity.Incognito - found by U.INC-T13
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T16 closed.
- **S3.1.3 Dead content recorded, not ported** — U.INC-T33 — built
  Build order 15 of 17: record the original's dead and unused content as decided not ported in BIBLE.md (obj_jukebox with its spr_jukebox and spr_musicnote and no behaviour, obj_fade_stealth, obj_flash_text, obj_text/show_text, obj_ipaddressbox, obj_wall, object5/object8, obj_typewriter_characterselect, spr_arm_left_support, sprite_desaturate, the unused startup, gamescreen and room2 rooms, the *_new art and audio variants, the Android/iOS/WinPhone/html5 export configs), each with the reason, so parity is auditable
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T33 closed.

#### F3.2 Art, audio and fonts — U.INC-T83 — built
Every live sprite, sound and font of the original

- **S3.2.1 Original sprites** — U.INC-T14 — built
  Replace the flat-colour placeholder player, NPC, arm and bullet art in every room scene with the original 2013 sprites (spr_player, spr_npc_ia, spr_arm + aim/drawing/fire/support arms, spr_bullet) at their GM origins - found by the U.INC-T13 build play-through: the character art was never ported, only backgrounds, props, eyes and cursors
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T14 closed.
- **S3.2.2 Missing original audio** — U.INC-T28 — built
  Build order 10 of 17: add the original's missing audio (imports sfx_flick, which obj_mouse_gui and obj_command_prompt play on a click, and the whispers ambient the titlescreen room references unwired in a commented line), placed as data with the other sounds, with a test that every sound a live original object plays exists
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T28 closed.
- **S3.2.3 Asset parity sweep** — U.INC-T29 — built
  Build order 11 of 17: asset parity sweep, importing every sprite and background a live original object or room uses that the rebuild lacks (spr_icon_pistol and spr_icon_pistol_selected, spr_exit_side, spr_barrier, spr_command_prompt and its selected variant, spr_console, spr_linewall, plus any other the sweep finds) at their GM origins, and a test that diffs the original's live asset list against the rebuild's
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T29 closed.
- **S3.2.4 Original fonts and outlined text** — U.INC-T31 — built
  Build order 13 of 17: port the original fonts and outlined text (fnt_basic, fnt_large, fnt_system as Arial at the original sizes, draw_text_outline and its alpha and colour variants, the # newline and ## blank line conventions, show_float_text and obj_float_text floating text) as UI Toolkit text, replacing the IMGUI outlined text
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T31 closed.

#### F3.3 Window keys — U.INC-T84 — built
Escape and F1 in every room

- **S3.3.1 Escape quits, F1 toggles fullscreen** — U.INC-T15 — built
  Port obj_debug's in-game keys: Escape quits and F1 toggles fullscreen in every room (today only the title handles them, so the fullscreen build has no way out once in the streets; Escape still closes the console first), plus F12's debug readout (room, playerX, mouse/view) and the Down-arrow walk-bob tweak if wanted - found by U.INC-T13
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T15 closed.

### E4. Online and verification — U.INC-T85 — built
Online-ready play and the end-to-end checks

#### F4.1 Online-ready — U.INC-T86 — built
The shared Unity.Multiplayer kit beside local play

- **S4.1.1 Online-ready on Unity.Multiplayer** — U.INC-T43 — built
  Rebuild standard point 9 (online-ready) is unmet and missing from AGENTS.md: adopt the shared Unity.Multiplayer kit beside unchanged local play: each connection a NetEntity carrying its roster seat as its PlayerId, a client's GameSession forwards its Core commands to the one authority, the authority sends the world back as Core snapshots, an Online scene built in code with the kit's front end, and tests; add point 9 to AGENTS.md
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T43 closed.

#### F4.2 Verification — U.INC-T87 — built
Scripted end-to-end runs and headless launch

- **S4.2.1 End-to-end port verification** — U.INC-T13 — built
  End-to-end port verification: the Windows build launches, every room/mode of the original GameMaker game (R:\Projects\_PRE_2022\_PRE_2021\_PRE_2020\GameMaker) is reachable and playable start to finish, and mechanics match docs/RECONSTRUCTION.md; file a fix ticket for every gap found
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T13 closed.
- **S4.2.2 Final parity verification** — U.INC-T35 — built
  Build order 17 of 17: final parity verification: a scripted run (PlayMode plus MindAttic.Capture screenshots) plays title, Bleecher Street, 2nd Avenue and the shop and exercises every mechanic in RECONSTRUCTION.md against the built player, a parity checklist in docs/RECONSTRUCTION.md ticks every row, and the repo is then declared a complete proof of concept; closes stories US-A10 to US-A15
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T35 closed.
- **S4.2.3 Headless launch** — U.INC-T54 — built
  Adopt the shared off-by-default --headless launch mode (Unity.Shared)
  Acceptance: the behaviour matches the original as recorded in `docs/RECONSTRUCTION.md`. Evidence: U.INC-T54 closed.

### E5. Faithful port — U.INC-T63 — MS-86
Confirmed bugs fixed and a recorded Release play-through that matches the original

#### F5.1 Faithful play without bugs — U.INC-T64 — MS-86
Fix every confirmed bug without changing gameplay

- **S5.1.1 Exhaustive bughunt** — U.INC-T59 — MS-86 (task)
  Hunt Unity.Rea.Incognito for real bugs (rooms, input, saves, edge cases) against docs/RECONSTRUCTION.md and fix every confirmed one without changing gameplay (owner rule: fix bugs only); any fix too big for this session goes to its own fix task under Faithful play without bugs

#### F5.2 Release play-through — U.INC-T65 — MS-86
The deployed Release player played start to finish against RECONSTRUCTION

- **S5.2.1 Release play-through** — U.INC-T69 — MS-86 (task)
  Play the Release player from R:\MindAttic\Apps\Unity.Rea.Incognito\Release start to finish (title, every room, NPCs, doors and the console, to the last room) against docs/RECONSTRUCTION.md, record the run and its evidence in RECONSTRUCTION.md, and file a fix task under Faithful play without bugs for each gap

### E6. Windows release — U.INC-T66 — MS-86
Players deployed on R: and the owner sign-off

#### F6.1 Installed Windows players — U.INC-T67 — MS-86
Debug and Release players deploy to R:\MindAttic\Apps and launch

- **S6.1.1 Unity.Rea.Incognito on R:** — U.INC-T62 — MS-86 (task)
  Unity.Rea.Incognito: adopt (or confirm) the shared run menu over deploy-lib.ps1 Publish-Unity, run Redeploy, and confirm the Development (Debug) and Release Windows players land and start at R:\MindAttic\Apps\Unity.Rea.Incognito\Debug and \Release; repoint anything in the repo still naming an old build path. Outcome: both players exist under R: and launch

#### F6.2 Owner sign-off — U.INC-T68 — MS-86
The owner plays the Release player end to end

- **S6.2.1 Owner plays Release** — U.INC-T70 — MS-86 (task)
  OWNER ACTION, not for agents: play the Release player from R:\MindAttic\Apps\Unity.Rea.Incognito\Release end to end (title, every room, NPCs, doors and the console, to the last room) and sign off the faithful-port milestone, or file what is wrong

### E7. Online play verified — U.INC-T88 — MS-141
Online play, already built (the Online scene (-online / play.ps1 -Online) on the shared Unity.Multiplayer kit beside untouched local play), proven between two machines and released as 1.1

#### F7.1 Two-machine online session — U.INC-T89 — MS-141
A host and a joining player on two machines play a full session by the original's rules

- **S7.1.1 Host and join on two machines** — U.INC-T90 — MS-141
  As a player, I host the Release player on one PC and a friend joins from another, so we play Incognito together online. Acceptance: given two Windows Release players on different machines, when one hosts and the other joins, then both stay in the same game state through a full session; each gap found is filed as a fix task under this feature.
- **S7.1.2 Online keeps the original rules** — U.INC-T91 — MS-141 (after U.INC-T90)
  As the owner, an online session plays by exactly the rules of local play, so the port stays faithful online. Acceptance: given the same inputs, when played locally and online, then outcomes match docs/RECONSTRUCTION.md; any difference is a bug, recorded and filed as a fix task.

#### F7.2 Polish and release 1.1 — U.INC-T92 — MS-141
Fit and finish, docs current, players redeployed to R:, owner sign-off of the finished product

- **S7.2.1 Redeploy, docs current, sign-off** — U.INC-T93 — MS-141 (after U.INC-T91)
  As the owner, the 1.1 players are redeployed to R:\MindAttic\Apps\Unity.Rea.Incognito, docs/overview.md, BIBLE and RECONSTRUCTION describe the online mode as verified, and I sign off the finished product. Acceptance: given the redeployed Release player, when the owner plays local and online sessions, then the owner signs off or files what is wrong (owner action for the sign-off).

## 5. Non-functional requirements
Windows only. The original 1920 by 1080 reference frame, letterboxed on other ratios. No accounts, no secrets.

## 6. Interfaces and dependencies
- Platform repos used, by concern (`docs/ECOSYSTEM.md` §2.1): engine kits: Unity.Shared (profiles, settings, headless mode) and Unity.Multiplayer (online host and join); shipping: the shared run menu. Installed players require Unity.Shared's stable package (MAU-T25); online play requires Unity.Multiplayer release 3 (UM-T98).
Unity 6 with URP and the Input System; com.mindattic.unity.shared; Unity.Multiplayer and MindAttic Components (online); com.mindattic.media.capture (parity screenshots); the shared run menu to deploy to R:. Nothing consumes it.

## 7. Release sequence
1. **MS-86 — faithful playable port** (active, `docs/RELEASE.md`): U.INC-T63 Faithful port (900), U.INC-T66 Windows release (800). Bugs fixed, a recorded Release play-through, Installed Windows players, the owner's sign-off.
2. **MS-141 — Unity.Rea.Incognito 1.1: online play verified** (planned, the finished product): U.INC-T88 Online play verified (700), ending with polish and release (U.INC-T92, 780). When it is reached, the product is finished.

## 8. Change log
| Date | Change to scope | Ticket |
|---|---|---|
| 2026-11-30 | Specification written from the BIBLE, RECONSTRUCTION, charter, code and ticket history. Every built story is a closed ticket under a built epic. The one unbuilt capability the docs describe, the online mode (built, never proven between two machines), became planned milestone MS-141. For the owner: confirm that verifying online play is the right finish line. | MAT-T380 |
| 2026-11-30 | MAT-T462 single-source pass: 2 renamed (renamed to capabilities (features named for an install path or an activity), summaries stripped of paths, scripts and class names), 0 buckets dissolved, 7 requires added (2 cross-repo to the Unity platform kits), 0 platform re-points (the game already uses the owner kits; links make the order explicit) | MAT-T473 |

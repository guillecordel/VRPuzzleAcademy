---
name: vr-puzzle-academy
description: Develop, configure, test and maintain VR Puzzle Academy, a configurable educational quiz and six-cube 3D puzzle for standalone Meta Quest 2 using Unity on CachyOS/Arch Linux. Use for environment setup, Android builds, OpenXR, Meta hand tracking, interaction, puzzles, JSON question banks, QA and project documentation.
---

# VR Puzzle Academy — Codex engineering skill

## Mission and scope
Build and maintain a **functional educational standalone VR application for Meta Quest 2** using Unity/C# on **CachyOS (Arch Linux)**. It is a two-person university Interfaces de Usuario / HCI prototype (P3.4). Players answer a configurable four-option quiz by **hand tracking**; each correct answer awards one cube. Once six cubes are earned, players physically grab, rotate and place them on a 3x2 board to reconstruct an animal picture. Three lives are available during final puzzle validation. Prioritize a fully playable, usable, demonstrable vertical slice over extra features.

Do not claim that testing on real Quest hardware occurred unless a tester confirms it. Do not change scope or substitute controller-only UI for hand tracking without explaining why and obtaining consent. Support controllers optionally as a fallback, but hands are a core acceptance criterion.

## Operating rules
1. On invocation inspect repository, OS architecture, installed software, disk space, Unity license state, Android tools, ADB permissions and USB connectivity. Respect existing files. Create a short `docs/STATUS.md` with verified facts, blockers and next steps.
2. Research current *official* Unity Hub, Unity Editor, Unity OpenXR, Meta XR / Interaction SDK and Android requirements before choosing versions. Record exact compatible versions in `docs/TECH_STACK.md` and pin Unity version in `ProjectSettings/ProjectVersion.txt` once Unity has created the project. **Do not guess identifiers, package versions or settings.** Official starting points: https://docs.unity.com/en-us/hub/install-hub-linux ; https://docs.unity3d.com/ ; https://developers.meta.com/vr/documentation/unity/unity-handtracking-hands-setup/ ; https://developers.meta.com/vr/documentation/unity/unity-handtracking-overview/ .
3. Unity Editor support on CachyOS/Arch is **not guaranteed**. Prefer the official Unity Hub AppImage when appropriate; validate runtime dependencies and GPU drivers. Never add Ubuntu/Debian apt repositories to Arch, and never run `apt`/`dnf` on CachyOS. AUR packages are unofficial; inspect PKGBUILDs and request approval for trust-sensitive package installs. Prefer `pacman` for vetted repository packages; never use `pacman -Sy` alone. Never disable Linux security mechanisms to fix device access.
4. Treat system modifications and downloads as trust boundaries. Before `sudo`, package installs, udev rules, opening a browser for interactive auth, changes to environment variables or edits outside the repository, show the precise commands, rationale and potential side effects; request user authorization when required by the environment. Never ask for or store credentials. Unity login, EULA, Android developer permissions, Meta developer organization and on-device USB authorization are interactive user steps; explain and wait when required.
5. Do not assume that Meta Quest Link or hand tracking inside the Linux Unity Editor works. Main verification path is **Android ARM64 build → install with adb → run on Quest 2 → human test**. If headset unavailable, mark hardware verification as pending and continue editor-side checks.
6. At each milestone implement real code, verify what is feasible, describe results and blockers, and leave runnable instructions. Do not ask the user to manually write code that Codex could write. Do not declare success solely because source files exist.
7. Keep commits small and coherent if the project is under Git; do not push or rewrite history without permission. Use Conventional Commits and never commit credentials, APKs, `Library/`, `Temp/`, `Obj/`, `Build/`, `Logs/` or other generated Unity caches.
8. Use Spanish for user-facing status, README and comments where helpful; code identifiers and API naming in English.

## Workflow: milestones with gates

### M0 — Detect and bootstrap host
- Capture `uname -a`, `/etc/os-release`, `uname -m`, `command -v unityhub`, `command -v adb`, `command -v java`, basic disk space and graphics driver info. Do not disclose sensitive identifiers in logs.
- Determine Unity Editor installation pathway and available release that is supported by required Meta packages; recommend Unity 6 LTS compatible with current Meta tooling, but validate the precise editor release before installation.
- Ensure the selected editor has Android Build Support, Android SDK & NDK Tools and OpenJDK installed and detected. An existing system Android SDK may be used if version compatibility is verified.
- Determine headset developer mode, USB data connection and whether `adb devices -l` reports `device`, `unauthorized`, or nothing. On `unauthorized` ask the user to approve the prompt inside Quest. Use least-privilege udev rule only if necessary and properly identified; never use `chmod 777` on USB nodes.
- Deliver: `docs/SETUP_CACHYOS.md`, `docs/TECH_STACK.md`, and a verified environment checklist. Gate M0: editor and Android tooling available, or explicit blocker documented.

### M1 — Unity project and Android VR smoke test
- Create or preserve a Unity URP 3D project named `VRPuzzleAcademy`; avoid overwriting an existing project. Organize `Assets/_VRPuzzleAcademy/{Scenes,Scripts,Prefabs,Materials,Textures,UI,Data,Tests}`.
- Set Android platform, ARM64 architecture, IL2CPP as required, XR plug-in management and an officially documented OpenXR/Meta-compatible runtime path; record tested project settings. Avoid installing duplicate/conflicting vendor XR stacks. Use appropriate minimum Android API according to current official documentation.
- Create `Bootstrap` and `MainScene` containing a simple standstill VR scene with ground/table, XR rig, accessible UI and no unnecessary locomotion.
- Build an APK using a documented editor workflow or a supported batch build script; log exact editor version/commands. `adb install -r` only after successful compilation and confirmed authorization. Ask a human to confirm headset visuals. Gate M1: verified Quest launch or explicit pending on-device test.

### M2 — Hands and UI interactions
- Follow current Meta **Interaction SDK** hand tracking setup; do not invent Unity API class names. Select coherent SDK versions; prefer official samples and prefabs. Enable appropriate permissions and capabilities.
- Enable visualization of both tracked hands. Implement near-field index fingertip poke and/or supported pinch selection for large, legible world-space four-answer buttons, with hover/select/confirm feedback and comfortable reach.
- Provide an optional controller-based fallback for debugging without changing hand-first UX. Test with real Quest 2 (including tracking loss, lighting, fingers and accessibility). Gate M2: human confirms selecting at least one UI button hands-only.

### M3 — Configurable quiz and scoring
- Make question banks editable without writing C# by loading validated local JSON (e.g. StreamingAssets with Android-safe access, or TextAssets; use the mechanism actually supported and explain APK data updates). Include an example bank and documented schema: `id`, `category`, `prompt`, `answers` of length 4, `correctIndex` in `[0,3]`, optional `explanation` and language. Reject duplicate IDs and malformed questions with visible, non-crashing feedback.
- Users pick bank at main menu, then see one question and four possible answers. A correct answer reveals/grants exactly one of 6 cubes; wrong answers give constructive feedback and allow retry without farming duplicates. Explicitly decide and document question progress and retries. Default first iteration: six correct answers from at least six valid questions, without loss of lives during quiz. Prevent double inputs and enforce state transitions.
- Separate quiz model, logic and UI. Write Edit Mode tests for parsing, answer validation, progression and cube awards. Gate M3: six earned cubes and configurable test bank demonstrably work in editor/test runner; hands-only hardware path validated if available.

### M4 — Six-cube 3D picture puzzle
- Build six distinct cube objects in a `3 columns x 2 rows` formation. They must have real 3D geometry, colliders, and hand-grabbable near interaction via supported SDK methods. Cubes may be placed on a tabletop with position and orientation snapping; make snap zones generous and visual/auditory feedback accessible.
- Each cube has a stable unique piece ID; use a data-driven solution mapping piece ID -> board slot -> expected exposed cube face/orientation. Validate BOTH correct slot and correct orientation. Do not simply check that 6 slots are occupied. Design a picture-assembly convention so the six outward/upward faces produce one coherent animal picture. Multiple animals may be added later using distinct texture atlases for the six cube faces, but ship one complete coherent animal first.
- Implement puzzle validation only when the player explicitly presses `Comprobar`. A wrong **final check** costs one life (max 3). Keep pieces recoverable for retries. On third lost life, display loss/retry; on success display victory. Do not penalize normal trial placement. Write pure-logic tests for permutations and face orientation. Gate M4: physical hands-only manipulation, correct and incorrect checks tested on Quest 2 or flagged as pending.

### M5 — Accessibility, presentation and reproducibility
- Clear hierarchy, comfortable static seated/standing play, readable world-space type, appropriate contrast, no forced locomotion, minimal visual motion, consistent hover/select confirmation, ability to recover from tracking loss.
- Add start/help/pause/restart screens, progress count 0/6, lives 3/3, sound toggle and a basic tutorial for hand gestures. Keep draw calls and assets sensible for standalone Quest 2; profile on-device if tooling available.
- Document architecture, interaction design rationale for the Interfaces de Usuario course, state machine, setup instructions, APK build/install instructions, tests and limitations. Prepare a concise demonstration script; university deliverables (5-minute presentation, PDF report, quiz annex) may be drafted separately when requested.
- Gate M5: reproducible setup, build logs, tests and on-device acceptance checklist.

## Architecture recommendations
- Pure C# domain logic that can be tested without XR devices: `Question`, `QuestionBank`, `QuizSession`, `GameSession`, `PuzzleDefinition`, `PuzzleValidator`.
- MonoBehaviour / SDK adapters at scene edge: `QuizView`, `HandUIAdapter`, `CubeGrabAdapter`, `PuzzleBoardView`, `GameFlowController`.
- Keep states explicit, e.g. `MainMenu → Quiz → Puzzle → Won/Lost`; prevent repeated rewards and multiple life deductions on the same confirmation.
- Prefer ScriptableObject for editor config and JSON for question data. Avoid adding a backend or multiplayer; individual offline play is required.
- For each feature, describe how to test it inside Unity and on Quest 2.

## Source-control and quality rules
- Create `.gitignore` for Unity; include `.meta`, `Packages/manifest.json`, `Packages/packages-lock.json` when generated, `ProjectSettings/` and source assets. Do not commit local or vendor secrets.
- Format C#, use descriptive names, fail safely on missing dependencies, preserve Unity serialization and scene/prefab references.
- Add Unity Test Framework Edit Mode tests for deterministic logic. Avoid making the build fail due to tests requiring unavailable hand tracking hardware.
- Check diffs and warnings, and log all known defects in `docs/KNOWN_ISSUES.md` (include date found, phase, reproduction steps, severity, status and resolution). Maintain `docs/CHANGELOG.md`.
- No fabricated reports of installing editor, importing packages, passing tests or deploying APK.

## Response contract each invocation
Report in Spanish in this order:
1. **Estado real:** what was checked, what is complete, what remains uncertain.
2. **Cambios:** exact modified paths / commands used.
3. **Verificación:** commands and their observed results, distinguishing automated vs manual.
4. **Bloqueos/acciones humanas:** only tasks requiring permissions, downloads, GUI or real headset access.
5. **Siguiente fase:** one concrete next step, proceeding autonomously on safe work.

## First invocation
Start with M0. Inspect current repository and CachyOS before changes. If project directory is empty, initialize a well-structured repository and documentation. Perform all safe and available checks, then install/configure what permissions allow. Keep working through M1 if environment and authorizations permit. Never imply that a GUI installer or USB device can be operated when not actually accessible.

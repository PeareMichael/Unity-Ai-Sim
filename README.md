# Unity AI Sim — First World

A small, technically grounded Unity world designed to grow into a shared environment where AI agents and people can eventually coexist.

## First-world scope

- A simple 3D physics environment with a floor and movable objects.
- The user is a **free-flying first-person camera**, not a character model.
- The user can pick up, carry, drop, throw, and physically nudge objects.
- The AI is represented by a simple stick figure, not a detailed character.
- The AI has its own separate first-person camera and basic proximity sensing.
- World entities have simple identities so future perception, memory, interaction, and persistence can be added cleanly.

This is a foundation, not a finished autonomous AI. No LLM, learning, long-term memory, or independent decision-making is claimed.

## Unity setup

Target: Unity 6 (6000.0+) 3D Core project. No third-party packages required.

1. Clone or download this repository.
2. In Unity Hub, choose **Add → Add project from disk** and select the repository folder (the folder containing `Assets`, `Packages`, and `ProjectSettings`).
3. Open it with Unity 6. The project is pinned to Unity `6000.0.0f1`; a newer Unity 6 editor may upgrade it.
4. In **Edit → Project Settings → Player → Other Settings**, set **Active Input Handling** to **Both** (or Input Manager). The prototype uses Unity's built-in Input Manager axes.
5. Wait for scripts to compile, then select **World → Build First World** from the Unity menu.
6. Open `Assets/World/FirstWorld.unity` and press Play. The builder creates the scene folder automatically.

## User controls

- WASD: fly horizontally
- Space / Left Ctrl: fly up / down
- Mouse: look
- Shift: move faster
- E: pick up / drop the object under the centre reticle
- Q: throw a held object
- Left mouse: physically nudge the object under the reticle
- Escape: release mouse cursor; click to lock it again

The user camera is intentionally free-flying: no player body, animation, or character controller.

## Architecture

See [docs/FOUNDATION_AND_GROWTH.md](docs/FOUNDATION_AND_GROWTH.md). The key boundaries are world state, physical entities, agent embodiment/perception, and the user's camera/controller. The user's view never becomes the AI's sensory input.

# Unity AI Sim — First World

A small, technically grounded Unity world designed to grow into a shared environment where AI agents and people can eventually coexist.

## Gen 1 scope

- A simple 3D physics environment with a floor and movable objects.
- The user is a **free-flying first-person camera**, not a character model.
- The user can pick up, carry, drop, throw, and physically nudge objects.
- The AI is represented by a simple stick figure, not a detailed character.
- The AI has its own separate first-person camera and basic proximity sensing.
- World entities have simple identities so future perception, memory, interaction, and persistence can be added cleanly.

This is a foundation, not a finished autonomous AI. No LLM, learning, long-term memory, or independent decision-making is claimed.

## Minimum Android device

**Sony Xperia L3 — Android 8.1 (API 27).** The Android build helper configures API 27 minimum, ARMv7 + ARM64, Gamma colour space and OpenGL ES 3.0. Keep geometry and physics lightweight.

## Open and build

1. Clone or download this repository.
2. In Unity Hub, choose **Add → Add project from disk** and select the repository folder.
3. Open with Unity 6. The project is pinned to Unity `6000.0.0f1`; a newer Unity 6 editor may upgrade it.
4. Wait for scripts to compile.
5. Select **World → Build First World** to generate `Assets/World/FirstWorld.unity`.
6. To build for the Xperia L3, select **World → Build Xperia L3 Android APK**. Unity creates `Build/Android/UnityAiSim-Gen1.apk`.
7. Transfer the APK to the phone and install it. Android may ask you to allow installation from the file manager used.

The APK must be built by Unity Editor on a supported desktop computer. This repository update does not itself contain a compiled APK.

## Touch controls

- Left lower joystick area: fly horizontally (forward/back and strafe).
- Drag the right side: look around.
- UP / DOWN: fly vertically.
- GRAB / DROP: pick up or release the object under the centre reticle.
- THROW: throw the held object.
- NUDGE: physically push the object under the centre reticle.

Desktop controls remain available: WASD, Space/Ctrl, mouse look, E grab/drop, Q throw, and left-click nudge.

## Architecture

See [docs/FOUNDATION_AND_GROWTH.md](docs/FOUNDATION_AND_GROWTH.md). The user's view never becomes the AI's sensory input.

# Foundation and Growth

## Vision

Grow a shared simulated world where an AI agent and a human can eventually coexist, interact, and discover things together. A user should ultimately be able to inhabit the world, observe through the agent's own point of view, or use an independent observer view.

## First-world design

- **User:** a free-flying first-person camera, not a character. It can move around and interact physically with objects.
- **AI:** a simple stick figure representing an embodied agent. Its body, sensors, and future decision-making remain separate modules.
- **World:** a small 3D space with Unity rigidbody physics, simple movable props, entity identity, and simulation time.
- **Perspectives:** the agent's camera is independent from the user's camera. User visibility does not automatically become agent knowledge.

## Growth rules

1. Build only the smallest useful capability now.
2. Preserve extension points for more capable physics, sensors, interactions, memory, learning, planning, and autonomy.
3. Keep world simulation, participant embodiment, perception, and decision-making separate.
4. Prioritise real behaviour over graphics.
5. Verify each increment before expanding it.

## Explicitly not implemented yet

No connected LLM, trained policy, autonomous agent brain, persistent memory, learning, language dialogue, needs, emotions, social behaviour, advanced ecosystem, multiplayer, or production-grade save/load is included in this first foundation.

## Next increments

1. Verify the scene compiles and runs in the chosen Unity version.
2. Add agent-side action primitives and a simple test behaviour.
3. Improve structured perception and event history.
4. Add robust object interaction rules shared by human and AI.
5. Add world persistence and save migration.
6. Connect a decision-making system only after the world interfaces are stable.

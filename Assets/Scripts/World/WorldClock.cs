using UnityEngine;

namespace UnityAiSim.World
{
    /// <summary>Simulation time, independently scalable for future pause/slow/fast simulation.</summary>
    public sealed class WorldClock : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float timeScale = 1f;
        public float ElapsedSeconds { get; private set; }
        public float TimeScale { get => timeScale; set => timeScale = Mathf.Max(0f, value); }
        private void Update() { ElapsedSeconds += Time.deltaTime * timeScale; }
    }
}

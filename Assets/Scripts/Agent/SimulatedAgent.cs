using UnityEngine;

namespace UnityAiSim.Agent
{
    /// <summary>Minimal agent body anchor. Future decision-making plugs in separately from embodiment.</summary>
    [RequireComponent(typeof(AgentPerception))]
    public sealed class SimulatedAgent : MonoBehaviour
    {
        [SerializeField] private Camera pointOfView;
        public Camera PointOfView => pointOfView;
        public void SetPointOfView(Camera camera) { pointOfView = camera; }
    }
}

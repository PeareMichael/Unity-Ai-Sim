using System.Collections.Generic;
using UnityEngine;
using UnityAiSim.World;

namespace UnityAiSim.Agent
{
    /// <summary>Simple nearby-entity sensor. Deliberately separate from the user's camera.</summary>
    public sealed class AgentPerception : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float radius = 8f;
        [SerializeField, Min(0.05f)] private float scanInterval = 0.5f;
        private float nextScan;
        public IReadOnlyList<WorldEntity> LatestObservation => latest;
        private readonly List<WorldEntity> latest = new List<WorldEntity>();

        private void Update()
        {
            if (Time.time < nextScan) return;
            nextScan = Time.time + scanInterval;
            latest.Clear();
            foreach (Collider item in Physics.OverlapSphere(transform.position, radius))
            {
                WorldEntity entity = item.GetComponentInParent<WorldEntity>();
                if (entity != null && !latest.Contains(entity)) latest.Add(entity);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}

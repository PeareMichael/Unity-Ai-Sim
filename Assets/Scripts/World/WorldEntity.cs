using UnityEngine;

namespace UnityAiSim.World
{
    [DisallowMultipleComponent]
    public sealed class WorldEntity : MonoBehaviour
    {
        [SerializeField] private string entityId;
        [SerializeField] private string displayName = "Entity";
        [SerializeField] private string entityKind = "object";
        public string EntityId => string.IsNullOrEmpty(entityId) ? GetInstanceID().ToString() : entityId;
        public string DisplayName => displayName;
        public string EntityKind => entityKind;
        public void Configure(string id, string label, string kind) { entityId = id; displayName = label; entityKind = kind; }
    }
}

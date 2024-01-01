using UnityEngine;

namespace Assets.Scripts.Settings
{
    [CreateAssetMenu(menuName = "Settings/RaycastSettings")]
    public class CombatRaycastSettings : ScriptableObject
    {
        [field: SerializeField] public float Distance { get; private set; } = 1000;
        [field: SerializeField] public LayerMask LayerMask { get; private set; }
        [field: SerializeField] public QueryTriggerInteraction TriggerInteraction { get; private set; }

        [field: Space(25)]
        [field: SerializeField] public LayerMask SceneLayer { get; private set; }
    }
}
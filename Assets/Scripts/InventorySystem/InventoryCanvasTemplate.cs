using UnityEngine;

namespace Assets.Scripts.InventorySystem
{
    public class InventoryCanvasTemplate : MonoBehaviour
    {
        [field: SerializeField] public Transform Container { get; private set; }
        [field: SerializeField] public Transform DraggingParent { get; private set; }
    }
}
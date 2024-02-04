using System;
using UnityEngine;

namespace Assets.Scripts.InventorySystem
{
    [Serializable]
    public struct InventoryRenderSettings
    {
        public Transform Container;
        public Transform DraggingParent;
    }
}
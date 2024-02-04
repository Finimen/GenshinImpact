using System;

namespace Assets.Scripts.InventorySystem
{
    internal interface IInventoryEvents
    {
        public event Action<ItemData> OnItemAdded;
        public event Action<ItemData> OnItemRemoved;
    }
}
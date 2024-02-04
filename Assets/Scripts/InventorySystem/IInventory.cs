using UnityEngine;
using static Assets.Scripts.InventorySystem.Inventory;

namespace Assets.Scripts.InventorySystem
{
    public interface IInventory
    {
        public Transform DraggingParent { get; }
        public StoreType Type { get; }

        public void MoveToPosition(InventoryCell cell);
        public void RemoveData(ItemData itemData);
        public void AddData(ItemData itemData);
        public void AddDataAndCreateCell(ItemData itemData);
        public void UpdateRender();
    }
}
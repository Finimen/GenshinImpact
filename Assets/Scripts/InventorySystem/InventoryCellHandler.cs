using UnityEngine;

namespace Assets.Scripts.InventorySystem
{
    public class InventoryCellHandler : MonoBehaviour, IInventoryCellHandler
    {
        [field: SerializeField] public InventoryCell Current { get; private set; }

        [SerializeField] private bool _specificType;

        [SerializeField] private AssetItem[] _suitableItems;

        private IInventory _inventory;

        public IInventory Inventory
        {
            get
            {
                return _inventory;
            }
        }

        public void Initialize(IInventory inventory, bool specificType, AssetItem[] suitableItems)
        {
            _inventory = inventory;
            _specificType = specificType;
            _suitableItems = suitableItems;
        }

        public void UpdateCell(InventoryCell cell)
        {
            if(cell == null)
            {
                return;
            }

            if (_specificType && !IsSuitable(cell.Data.Item) && cell.CurrentHandler != null)
            {
                cell.CurrentHandler.UpdateCell(cell);
                return;
            }

            if (Current != null)
            {
                cell.CurrentHandler.Reset();
                cell.CurrentHandler.UpdateCell(Current);
            }
            else
            {
                if (cell.CurrentHandler != null)
                {
                    cell.CurrentHandler.Reset();
                }
            }

            if (cell.CurrentHandler != null && cell.CurrentHandler.Inventory != Inventory)
            {
                cell.CurrentHandler.Inventory.RemoveData(cell.Data);
                cell.Initialize(_inventory);
                
                Inventory?.AddData(cell.Data);
            }

            Current = cell;

            cell.CurrentHandler = this;
            cell.transform.parent = transform;
            cell.transform.localPosition= Vector3.zero;
        }

        private bool IsSuitable(AssetItem item)
        {
            foreach(var suitableItem in _suitableItems)
            {
                if(suitableItem.Name == item.Name)
                {
                    return true;
                }
            }

            return false;
        }

        public void Reset()
        {
            Current = null;
        }
    }
}
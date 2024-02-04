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

            Current = Instantiate(Current, transform.position, Quaternion.identity, transform);
            Current.CurrentHandler = this;

            Current.Initialize(_inventory);

            Current.gameObject.SetActive(false);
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
                cell.CurrentHandler.ResetCell();
                cell.CurrentHandler.UpdateCell(Current);
            }
            else
            {
                if (cell.CurrentHandler != null)
                {
                    cell.CurrentHandler.ResetCell();
                }
            }

            if (cell.CurrentHandler != null && cell.Data != null && cell.CurrentHandler.Inventory != Inventory)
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

        public void Render(ItemData data)
        {
            if (data == null)
            {
                Current.gameObject.SetActive(false);
            }
            else
            {
                Current.gameObject.SetActive(true);

                Current.Render(data);
            }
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

        public void ResetCell()
        {
            Current = null;
        }
    }
}
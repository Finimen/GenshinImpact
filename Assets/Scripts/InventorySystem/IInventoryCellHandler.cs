namespace Assets.Scripts.InventorySystem
{
    public interface IInventoryCellHandler
    {
        public void UpdateCell(InventoryCell cell);
        public void Reset();
        public IInventory Inventory { get; }
    }
}
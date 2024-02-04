namespace Assets.Scripts.InventorySystem
{
    public interface IInventoryCellHandler
    {
        public void UpdateCell(InventoryCell cell);
        public void ResetCell();
        public IInventory Inventory { get; }
    }
}
using System.Collections.Generic;

namespace Assets.Scripts.InventorySystem
{
    public interface IInventoryData
    {
        public List<ItemData> GetItems { get; }
        public InventoryCanvasTemplate Canvas { get; }
    }
}
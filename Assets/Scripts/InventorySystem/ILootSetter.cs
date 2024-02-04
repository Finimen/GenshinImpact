using System.Collections.Generic;

namespace Assets.Scripts.InventorySystem
{
    internal interface ILootSetter
    {
        public void SetLoot(List<ItemData> items);
    }
}
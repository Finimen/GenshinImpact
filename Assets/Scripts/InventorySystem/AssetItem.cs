using UnityEngine;

namespace Assets.Scripts.InventorySystem
{
    [CreateAssetMenu(menuName = "Item")]
    public class AssetItem : ScriptableObject
    {
        [field: SerializeField, Space(25)] public string Name { get; private set; } = "ItemName";

        [field: SerializeField, Space(25)] public Sprite Icon { get; private set; }
        [field: SerializeField] public GameObject Model { get; private set; }

        [field: SerializeField, Space(25)] public ItemRarity Rarity { get; private set; } = ItemRarity.None;

        [field: SerializeField, Space(25)] public bool Stackable { get; private set; }
        [field: SerializeField] public bool Qualityable { get; private set; }

        [field: SerializeField, Space(25)] public int SellPrice { get; private set; } = 50;
        [field: SerializeField] public int BuyPrice { get; private set; } = 100;

        [field: SerializeField] public ItemType Type { get; private set; } = ItemType.None;
    }
}
using UnityEngine;

namespace Assets.Scripts.InventorySystem
{
    [CreateAssetMenu(menuName = "Inventory/CellSettings")]
    public class InventoryCellSettings : ScriptableObject
    {
        [SerializeField] private Color _maxQuality = Color.green;
        [SerializeField] private Color _minQuality = Color.red;

        [Space(25)]
        [SerializeField] private Color _noneRarity;
        [SerializeField] private Color _commonRarity;
        [SerializeField] private Color _rareRarity;
        [SerializeField] private Color _epicRarity;
        [SerializeField] private Color _legendaryRarity;

        public Color MaxQuality { get => _maxQuality; set => _maxQuality = value; }
        public Color MinQuality { get => _minQuality; set => _minQuality = value; }
        public Color NoneRarity { get => _noneRarity; set => _noneRarity = value; }
        public Color CommonRarity { get => _commonRarity; set => _commonRarity = value; }
        public Color RareRarity { get => _rareRarity; set => _rareRarity = value; }
        public Color EpicRarity { get => _epicRarity; set => _epicRarity = value; }
        public Color LegendaryRarity { get => _legendaryRarity; set => _legendaryRarity = value; }
    }
}
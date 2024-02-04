using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.InventorySystem
{
    [RequireComponent(typeof(ILootSetter))]
    public class InventoryLootRandomizer : MonoBehaviour
    {
        [SerializeField] private Loot[] _loot;

        private void Awake()
        {
            var items = new List<ItemData>();

            foreach (var loot in _loot)
            {
                if(loot.Chance > Random.Range(0f, 1f))
                {
                    items.Add(new ItemData(loot.Item, 
                        loot.Item.Stackable? Random.Range(loot.MinCount, loot.MaxCount) : 1,
                        loot.Item.Qualityable? Random.Range(loot.MinQuality, loot.MaxQuality) : 1));
                }
            }

            GetComponent<ILootSetter>().SetLoot(items);
        }

        [System.Serializable]
        public struct Loot
        {
            [SerializeField] public AssetItem Item;

            [SerializeField, Range(0, 1)] public float Chance;

            [SerializeField, Range(1, 20)] public int MinCount;
            [SerializeField, Range(1, 20)] public int MaxCount;

            [SerializeField, Range(0, 1)] public float MinQuality;
            [SerializeField, Range(0, 1)] public float MaxQuality;
        }   
    }
}
using System;
using UnityEngine;

namespace Assets.Scripts.InventorySystem
{
    [Serializable]
    public class ItemData
    {
        [field: SerializeField] public AssetItem Item { get; private set; }
        [field: SerializeField, Range(0, 20)] public int Count { get; private set; } = 1;
        [field: SerializeField, Range(0f, 1f)] public float Quality { get; private set; } = 1;

        public event Action OnDataChanged;

        private const int _stackCount = 20;

        public ItemData(AssetItem item, int count, float quality)
        {
            Item = item;
            Count = count;
            Quality = quality;
        }

        public void IncreaseCount(ItemData otherData)
        {
            var difference = otherData.Count;

            if(Count + difference > _stackCount)
            {
                difference = _stackCount - Count;
            }

            Count += difference;
            otherData.Count -= difference;

            OnDataChanged?.Invoke();
        }

        public void IncreaseCount(int amount)
        {
            Count += amount;

            if(Count > _stackCount)
            {
                throw new Exception();
            }

            OnDataChanged?.Invoke();
        }

        public void DecreaseCount(int amount)
        {
            Count -= amount;

            if(Count < 0)
            {
                throw new Exception();
            }

            OnDataChanged?.Invoke();
        }

        public void DecreaseQuality(float amount)
        {
            Quality -= amount;

            if(Quality < 0)
            {
                throw new Exception();
            }

            OnDataChanged?.Invoke();
        }
    }
}
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.InventorySystem
{
    public class InventoriesList : MonoBehaviour
    {
        public static List<IDynamicRenderer> CurrentRenderers { get; private set; } = new List<IDynamicRenderer>();
        public static PlayerInventory PlayerInventory { get; set; }

        [SerializeField] private int Count;

        public static void Add(IDynamicRenderer renderer)
        {
            CurrentRenderers.Add(renderer);

            FindObjectOfType<PlayerInventory>().SetActive(true);
        }

        public static void Remove(IDynamicRenderer renderer)
        {
            CurrentRenderers.Remove(renderer);
        }

        private void OnDrawGizmosSelected()
        {
            Count = CurrentRenderers.Count;
        }
    }
}
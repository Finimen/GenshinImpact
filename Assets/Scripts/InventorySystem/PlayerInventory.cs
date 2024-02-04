using Assets.Scripts.UI;
using UnityEngine;

namespace Assets.Scripts.InventorySystem
{
    public class PlayerInventory : MonoBehaviour
    {
        [SerializeField] private UIAnimator _mainInventory;
        [SerializeField] private UIAnimator _partsMain;
        
        [Space(25)]
        [SerializeField] private Inventory[] _parts;

        [Space(25)]
        [SerializeField] private UIAnimator[] _others;
        
        [Space(25)]
        [SerializeField] private Inventory _main;

        [SerializeField] private int _count;

        public void SetActive(bool active)
        {
            foreach(var other in _others)
            {
                other.SetActive(!active);
            }

            _mainInventory.SetActive(active);

            if (!active && InventoriesList.CurrentRenderers.Count > 0)
            {
                InventoriesList.CurrentRenderers[0].StopRendering();
            }

            if (active)
            {
                foreach(var part in _parts)
                {
                    part.Render();
                }
            }

            _partsMain.SetActive(active? InventoriesList.CurrentRenderers.Count == 0 : false);

            InventoriesList.PlayerInventory = this;

            if (active)
            {
                _main.Render();
            }
        }

        private void OnDrawGizmosSelected()
        {
            _count = InventoriesList.CurrentRenderers.Count;
        }
    }
}
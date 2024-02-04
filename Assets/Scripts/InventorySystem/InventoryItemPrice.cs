using TMPro;
using UnityEngine;

namespace Assets.Scripts.InventorySystem
{
    [RequireComponent(typeof(TMP_Text))]
    public class InventoryItemPrice : MonoBehaviour
    {
        private TMP_Text _text;

        private void Start()
        {
            _text = GetComponent<TMP_Text>();

            var cell = GetComponentInParent<InventoryCell>();

            if (cell != null && cell.Data != null && cell.Data.Item != null)
            {
                _text.text = cell.Data.Item.BuyPrice.ToString();
            }
        }
    }
}
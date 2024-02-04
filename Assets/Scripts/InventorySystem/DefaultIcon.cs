using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.InventorySystem
{
    [RequireComponent(typeof(InventoryCellHandler))]
    public class DefaultIcon : MonoBehaviour
    {
        [SerializeField] private Image _icon;

        private InventoryCellHandler _cell;

        private void Start()
        {
            _cell = GetComponent<InventoryCellHandler>();
        }

        private void Update()
        {
            _icon.gameObject.SetActive(_cell.Current == null);
        }
    }
}
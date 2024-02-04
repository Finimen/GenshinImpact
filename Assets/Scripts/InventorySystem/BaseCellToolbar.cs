using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.InventorySystem
{
    public class BaseCellToolbar : MonoBehaviour
    {
        [SerializeField] private Button _useButton;
        [SerializeField] private TMPro.TMP_Text _name;

        [SerializeField] private Transform _content;

        protected InventoryCell _current;

        public Button UseButton
        {
            get
            {
                return _useButton;
            }
        }

        public TMPro.TMP_Text Name
        {
            get
            {
                return _name;
            }
        }

        public Transform Content
        {
            get
            {
                return _content;
            }
        }

        public void Initialize(InventoryCell cell)
        {
            _current = cell;

            InitializeInternal();
        }

        protected virtual void InitializeInternal()
        {

        }

        public void Destroy()
        {
            Destroy(gameObject, .01f);
        }
    }
}
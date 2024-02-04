using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Scripts.InventorySystem
{
    public class InventoryCell : MonoBehaviour, 
        IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        [SerializeField] private bool _canMove = true;
        [SerializeField] private bool _useToolbar = true;

        [Space(25)]
        [SerializeField] private Image _icon;

        [SerializeField] private Image _quality;
        [SerializeField] private Image _rarity;

        [Space(25)]
        [SerializeField] private TMPro.TMP_Text _count;

        [SerializeField] private Color _maxQuality = Color.green;
        [SerializeField] private Color _minQuality = Color.red;

        [Space(25)]
        [SerializeField] private Color _noneRarity;
        [SerializeField] private Color _commonRarity;
        [SerializeField] private Color _rareRarity;
        [SerializeField] private Color _epicRarity;
        [SerializeField] private Color _legendaryRarity;

        [SerializeField] private BaseCellToolbar _toolbarTemplate;

        private ItemData _currentData;

        private IInventory _currentInventory;
        private IInventoryCellHandler _currentHandler;

        private float _dragTime;

        public IInventoryCellHandler CurrentHandler
        {
            get
            {
                return _currentHandler;
            }
            set
            {
                _currentHandler = value;
            }
        }

        public ItemData Data
        {
            get
            {
                return _currentData;
            }
        }

        public Image Icon => _icon;

        public void Initialize(IInventory current)
        {
            _currentInventory = current;
        }

        #region RENDER
        public void Render(ItemData current)
        {
            _currentData = current;

            _icon.sprite = _currentData.Item.Icon;

            RenderRarity();
            RenderCount();
            RenderQuality();
        }

        private void RenderRarity()
        {
            switch(_currentData.Item.Rarity)
            {
                case ItemRarity.None:
                    _rarity.color = _noneRarity;
                    break;

                case ItemRarity.Common:
                    _rarity.color = _commonRarity;
                    break;

                case ItemRarity.Rare:
                    _rarity.color = _rareRarity;
                    break;

                case ItemRarity.Epic:
                    _rarity.color = _epicRarity;
                    break;

                case ItemRarity.Legendary:
                    _rarity.color = _legendaryRarity;
                    break;
            }
        }

        public void RenderCount()
        {
            if (_currentData.Item.Stackable)
            {
                _count.text = _currentData.Count.ToString();
            }
            else
            {
                _count?.gameObject.SetActive(false);
            }

            if(_currentData.Count == 0)
            {
                _currentHandler.Reset();
                Destroy(gameObject);
            }
        }

        public void RenderQuality()
        {
            if (_currentData.Item.Qualityable)
            {
                _quality.fillAmount = _currentData.Quality;
                _quality.color = Color.Lerp(_minQuality, _maxQuality, _currentData.Quality);
            }
            else
            {
                _quality?.gameObject.SetActive(false);
            }
        }
        #endregion

        #region MOVING
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_canMove)
            {
                transform.parent = _currentInventory.DraggingParent;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_canMove)
            {
                transform.position = Input.mousePosition;
            }

            _dragTime += Time.deltaTime;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_canMove)
            {
                _currentInventory.MoveToPosition(this);
            }
        }
        #endregion

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_dragTime < .025f && _useToolbar)
            {
                var toolbar = Instantiate(_toolbarTemplate);

                toolbar.Initialize(this);

                toolbar.Content.position = transform.position;

                toolbar.Name.text = _currentData.Item.Name;
            }

            _dragTime = 0;
        }

        private void FixedUpdate()
        {
            transform.localScale = Vector3.one;
        }
    }
}
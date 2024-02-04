using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.InventorySystem
{
    public class Inventory : MonoBehaviour, IInventory, IInventoryEvents, IRenderer, ILootSetter
    {
        public enum StoreType
        {
            None = 0,
            Store = 1,
            Player = 2,
        }

        public event Action<ItemData> OnItemAdded;
        public event Action<ItemData> OnItemRemoved;
        

        [SerializeField] private List<ItemData> _items;

        [Space(25)]
        [SerializeField] private bool _specificType;
        [SerializeField] AssetItem[] _suitableItems;
        [SerializeField] private StoreType _storeType;

        [Space(25)]
        [SerializeField] private Transform _container;
        [SerializeField] private Transform _draggingParent;

        [Space(25)]
        [SerializeField] private InventoryCellHandler[] _spawnedCellHandlers;

        public Transform DraggingParent
        {
            get
            {
                return _draggingParent;
            }
        }

        public List<ItemData> GetItems
        {
            get
            {
                return _items;
            }
        }

        public bool MaxItems => _items.Count >= _spawnedCellHandlers.Length;

        public StoreType Type => _storeType;

        public void RemoveData(ItemData item)
        {
            _items.Remove(item);
            OnItemRemoved?.Invoke(item);

            if(_spawnedCellHandlers == null)
            {
                return;
            }

            foreach(var itemHandler in _spawnedCellHandlers)
            {
                if(itemHandler.Current != null && itemHandler.Current.Data == item)
                {
                    Destroy(itemHandler.Current.gameObject);
                    itemHandler.ResetCell();
                }
            }
        }

        public void AddData(ItemData item)
        {
            if(item == null || item.Item == null)
            {
                throw new NullReferenceException();
            }

            _items.Add(item);
            OnItemAdded?.Invoke(item);
        }

        public void UpdateRender()
        {
            foreach (var handler in _spawnedCellHandlers)
            {
                handler.Current?.RenderCount();
                handler.Current?.RenderQuality();
            }
        }

        public void MoveToPosition(InventoryCell cell)
        {
            InventoryCellHandler closestCellHandler = null;

            foreach (var cellHandler in FindObjectsOfType<InventoryCellHandler>())
            {
                if (closestCellHandler == null)
                {
                    closestCellHandler = cellHandler;
                }
                else if(Vector3.Distance(cell.transform.position, cellHandler.transform.position)
                    < Vector3.Distance(cell.transform.position, closestCellHandler.transform.position))
                {
                    closestCellHandler = cellHandler;
                }
            }

            if(closestCellHandler.GetComponentInParent<TrashBin>() != null)
            {
                closestCellHandler.GetComponentInParent<TrashBin>().Animate();
                cell.CurrentHandler.Inventory.RemoveData(cell.Data);
                Destroy(cell.gameObject);
            }

            if(closestCellHandler.Inventory != (IInventory)this)
            {
                if(_storeType == StoreType.Store)
                {
                    Debug.Log("BuyLogic");
                }
                else if (closestCellHandler.Inventory.Type != StoreType.Player && _storeType == StoreType.Player)
                {
                    Debug.Log("Sell Logic");
                }
            }

            if(!TryUseStack(cell, closestCellHandler.Current))
            {
                closestCellHandler.UpdateCell(cell);
            }
        }

        public void Render()
        {
            for (int i = 0; i < _spawnedCellHandlers.Length; i++)
            {
                if (i < _items.Count)
                {
                    _spawnedCellHandlers[i].Render(_items[i]);
                }
                else
                {
                    _spawnedCellHandlers[i].Render(null);
                }
            }
        }

        private bool TryUseStack(InventoryCell movingCell, InventoryCell staticCell)
        {
            if (staticCell == null)
            {
                return false;
            }

            if (movingCell.Data.Item.Stackable && staticCell.Data.Item.Stackable
                && movingCell.Data.Item == staticCell.Data.Item)
            {
                staticCell.Data.IncreaseCount(movingCell.Data);

                if (movingCell.Data.Count == 0)
                {
                    movingCell.CurrentHandler.ResetCell();
                    _items.Remove(movingCell.Data);
                    Destroy(movingCell.gameObject);
                }
                else
                {
                    movingCell.CurrentHandler.UpdateCell(movingCell);
                    movingCell.RenderCount();
                }

                staticCell.RenderCount();

                return true;
            }

            return false;
        }

        public void SetLoot(List<ItemData> items)
        {
            _items = items;
        }

        private void Start()
        {
            for (int i = 0; i < _spawnedCellHandlers.Length; i++)
            {
                _spawnedCellHandlers[i].Initialize(this, _specificType, _suitableItems);
            }
        }
    }
}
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
        [SerializeField] private StoreType _storeType;
        [SerializeField] private SpecificCell[] _cells;

        [Space(25)]
        [SerializeField] private Transform _container;
        [SerializeField] private Transform _draggingParent;

        [Space(25)]
        [SerializeField] private InventoryCellHandler _cellHandlerTemplate;
        [SerializeField] private InventoryCell _cellTemplate;

        [Space(25)]
        [SerializeField] private bool _hideNullItems;

        private InventoryCellHandler[] _spawnedCellHandlers;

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
                if (_hideNullItems)
                {
                    var result = new List<ItemData>();

                    foreach( var item in _items)
                    {
                        if(item != null && item.Item != null)
                        {
                            result.Add(item);
                        }
                    }

                    return result;
                }

                return _items;
            }
        }

        public bool MaxItems => _items.Count >= _cells.Length;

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
                    itemHandler.Reset();
                }
            }
        }

        public void AddData(ItemData item)
        {
            _items.Add(item);
            OnItemAdded?.Invoke(item);
        }

        public void AddDataAndCreateCell(ItemData item)
        {
            throw new NotImplementedException();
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
            var cellHandlersSpawned = true;

            if (_spawnedCellHandlers == null)
            {
                _spawnedCellHandlers = new InventoryCellHandler[_cells.Length];

                cellHandlersSpawned = false;
            }

            if (cellHandlersSpawned)
            {
                return;
            }

            for (int i = 0; i < _cells.Length; i++)
            {
                var handler = Instantiate(_cellHandlerTemplate, _container);
                handler.Initialize(this, _specificType, _cells[i].SuitableItems);
                _spawnedCellHandlers[i] = handler;

                if (i < _items.Count && _items[i] != null)
                {
                    var cell = Instantiate(_cellTemplate, _container);

                    cell.Initialize(this);

                    try
                    {
                        cell.Render(_items[i]);
                    }
                    catch
                    {
                        Debug.Log(gameObject.name);

                        throw new Exception();
                    }

                    handler.UpdateCell(cell);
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
                    movingCell.CurrentHandler.Reset();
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
    }
}
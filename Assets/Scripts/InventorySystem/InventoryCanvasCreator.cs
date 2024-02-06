using System;
using System.Collections.Generic;
using UnityEngine;
using static Assets.Scripts.InventorySystem.Inventory;

namespace Assets.Scripts.InventorySystem
{
    public class InventoryCanvasCreator : MonoBehaviour, IInventory, IDynamicRenderer, ILootSetter
        , IInventoryEvents, IInventoryData
    {
        public event Action<ItemData> OnItemAdded;
        public event Action<ItemData> OnItemRemoved; 
        
        [SerializeField] private List<ItemData> _items;

        [Space(25)]
        [SerializeField] private bool _specificType;
        [SerializeField] private SpecificCell[] _cells;

        [Space(25)]
        [SerializeField] private InventoryCanvasTemplate _canvasTemplate;

        [Space(25)]
        [SerializeField] private InventoryCellHandler _cellHandlerTemplate;
        [SerializeField] private InventoryCell _cellTemplate;

        private InventoryCellHandler[] _spawnedCellHandlers;

        public Transform DraggingParent
        {
            get
            {
                return _canvasTemplate.DraggingParent;
            }
        }

        public List<ItemData> GetItems
        {
            get
            {
                return _items;
            }
        }

        public InventoryCanvasTemplate Canvas
        {
            get
            {
                return _canvasTemplate;
            }
        }

        public Inventory.StoreType Type => StoreType.None;

        public void AddData(ItemData item)
        {
            _items.Add(item);

            OnItemAdded?.Invoke(item);
        }

        public void AddDataAndCreateCell(ItemData item)
        {
            _items.Add(item);

            CheckItemView(item);
            OnItemAdded?.Invoke(item);
        }

        public void RemoveData(ItemData item)
        {
            if (!_items.Remove(item))
            {
                Debug.Log("FAILD");
            }

            OnItemRemoved?.Invoke(item);
        }

        public void UpdateRender()
        {
            for(int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Count == 0)
                {
                    RemoveData(_items[i]);
                }
            }

            foreach (var handler in _spawnedCellHandlers)
            {
                handler.Current?.RenderCount();
                handler.Current?.RenderQuality();
            }
        }

        public void SetLoot(List<ItemData> items)
        {
            _items = items;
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
                else if (Vector3.Distance(cell.transform.position, cellHandler.transform.position)
                    < Vector3.Distance(cell.transform.position, closestCellHandler.transform.position))
                {
                    closestCellHandler = cellHandler;
                }
            }

            if (!TryUseStack(cell, closestCellHandler.Current))
            {
                closestCellHandler.UpdateCell(cell);
            }
        }

        public void Render()
        {
            InventoriesList.Add(this);
            _canvasTemplate.gameObject.SetActive(true);

            var cellHandlersSpawned = true;

            if (_spawnedCellHandlers == null)
            {
                _spawnedCellHandlers = new InventoryCellHandler[_cells.Length];

                _canvasTemplate = Instantiate(_canvasTemplate);

                cellHandlersSpawned = false;
            }

            if (cellHandlersSpawned)
            {
                return;
            }

            for (int i = 0; i < _cells.Length; i++)
            {
                var handler = Instantiate(_cellHandlerTemplate, _canvasTemplate.Container);
                handler.Initialize(this, _specificType, _cells[i].SuitableItems);
                _spawnedCellHandlers[i] = handler;

                if (i < _items.Count)
                {
                    var cell = Instantiate(_cellTemplate, _canvasTemplate.Container);

                    cell.Initialize(this);
                    cell.Render(_items[i]);

                    handler.UpdateCell(cell);
                }
            }
        }

        public void StopRendering()
        {
            _canvasTemplate.gameObject.SetActive(false);

            InventoriesList.Remove(this);
        }

        private void CheckItemView(ItemData item)
        {
            var cellViewCreated = false;
            InventoryCellHandler handler = null;

            for (int i = 0; i < _spawnedCellHandlers.Length; i++)
            {
                handler = _spawnedCellHandlers[i];

                if (handler.Current != null && handler.Current.Data == item)
                {
                    cellViewCreated = true;
                }
            }

            if (!cellViewCreated)
            {
                var cell = Instantiate(_cellTemplate, _canvasTemplate.Container);

                cell.Initialize(this);
                cell.Render(item);
                handler.UpdateCell(cell);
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
    }
}
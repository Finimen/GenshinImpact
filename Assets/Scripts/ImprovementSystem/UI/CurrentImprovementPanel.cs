using Assets.Scripts.UI;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ImprovementSystem
{
    public class CurrentImprovementPanel : UIAnimator
    {
        [Space(25)]
        [SerializeField] private ImprovementCell _template;

        [SerializeField] private Transform _parent;

        [Inject] private PlayerImprovementChanger _improvementChanger;

        private List<ImprovementCell> _spawnedCells = new List<ImprovementCell>();

        public void RenderForReplace(ImprovementData newImprovement)
        {
            ClearLastCells();

            foreach (var current in _improvementChanger.GetCurrentImprovements())
            {
                var newCell = Instantiate(_template, _parent);

                _spawnedCells.Add(newCell);

                newCell.RenderForReplace(current, () =>
                {
                    if(current != null)
                    {
                        _improvementChanger.ChangeNewImprovement(current.ImprovementData, newImprovement);
                    }
                    else
                    {
                        _improvementChanger.AddNewImprovement(newImprovement);
                    }

                    SetActive(false);
                    
                    RenderCurrents();
                });
            }
        }

        public void RenderCurrents()
        {
            ClearLastCells();

            CreateNewCells();
        }

        private void ClearLastCells()
        {
            foreach (var cell in _spawnedCells)
            {
                Destroy(cell.gameObject);
            }

            _spawnedCells.Clear();
        }

        private void CreateNewCells()
        {
            foreach (var improvement in _improvementChanger.GetCurrentImprovements())
            {
                var newCell = Instantiate(_template, _parent);
                newCell.RenderInfo(improvement);

                _spawnedCells.Add(newCell);
            }
        }
    }
}
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ImprovementSystem
{
    public class CurrentImprovementPanel : MonoBehaviour
    {
        [SerializeField] private ImprovementCell _template;

        [Inject] private PlayerImprovementChanger _improvementChanger;

        private List<ImprovementCell> _spawnedCells = new List<ImprovementCell>();

        public void Render()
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
                var newCell = Instantiate(_template, transform);
                newCell.Render(improvement);
            }
        }
    }
}
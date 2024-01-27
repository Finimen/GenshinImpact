using Assets.Scripts.CombatSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.ImprovementSystem
{
    public class PlayerImprovementChanger : MonoBehaviour
    {
        [Serializable]
        public class Improvement
        {
            public BaseAttackController AttackController;
            public ImprovementData ImprovementData;

            public Improvement(BaseAttackController attackController, ImprovementData improvementData)
            {
                AttackController = attackController;
                ImprovementData = improvementData;
            }
        }

        [SerializeField] private List<Improvement> _improvements;

        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private Transform _attackParent;

        public List<Improvement> GetCurrentImprovements()
        {
            return _improvements;
        }

        public void ChangeNewImprovement(ImprovementData oldData, ImprovementData newData)
        {
            for (int i = 0; i < _improvements.Count; i++)
            {
                if (_improvements[i].ImprovementData == oldData)
                {
                    Destroy(_improvements[i].AttackController.gameObject);

                    var newAttack = Instantiate(newData.Template, _spawnPoint.position, _spawnPoint.rotation, _attackParent);
                    var newImprovement = new Improvement(newAttack, newData);
                    
                    _improvements[i] = newImprovement;
                }
            }
        }
    }
}
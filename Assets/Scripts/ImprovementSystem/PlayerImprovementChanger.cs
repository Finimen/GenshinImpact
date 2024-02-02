using Assets.Scripts.CombatSystem;
using Assets.Scripts.UnitSystem;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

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

        public event Action<Improvement> OnAttackAdded;
        public event Action<Improvement> OnAttackRemoved;

        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private Transform _attackParent;

        [Space(25)]
        [SerializeField] private List<Improvement> _improvements;
        
        [Space(25)]
        [SerializeField] private InputActionReference[] _useActions;

        [Inject] private PlayerUnit _player;
        [Inject] private DiContainer _diContainer;

        public List<Improvement> GetCurrentImprovements()
        {
            var result = new List<Improvement>();

            result.AddRange(_improvements);

            for (int i = 0; i < _useActions.Length - _improvements.Count; i++)
            {
                result.Add(null);
            }

            return result;
        }

        public void ChangeNewImprovement(ImprovementData oldData, ImprovementData newData)
        {
            for (int i = 0; i < _improvements.Count; i++)
            {
                if (_improvements[i].ImprovementData == oldData)
                {
                    OnAttackRemoved.Invoke(_improvements[i]);

                    Destroy(_improvements[i].AttackController.gameObject);

                    var newAttack = CreateAttack(newData.Template, i);

                    var newImprovement = new Improvement(newAttack, newData);
                    
                    _improvements[i] = newImprovement;

                    OnAttackAdded.Invoke(newImprovement);
                }
            }
        }

        public void AddNewImprovement(ImprovementData newData)
        {
            var newAttack = CreateAttack(newData.Template, _improvements.Count);

            var newImprovement = new Improvement(newAttack, newData);

            _improvements.Add(newImprovement);

            OnAttackAdded.Invoke(newImprovement);
        }

        public bool IsAlreadySelected(ImprovementData data)
        {
            foreach(var item in _improvements)
            {
                if(item.ImprovementData == data)
                {
                    return true;
                }
            }

            return false;
        }

        private BaseAttackController CreateAttack(BaseAttackController attack, int id)
        {
            var newAttack = _diContainer.InstantiatePrefab(attack, _spawnPoint.position, _spawnPoint.rotation, _attackParent)
                .GetComponent<BaseAttackController>();

            newAttack.Initialize(_player);

            if(newAttack.GetComponent<IUseActionInput>() != null)
            {
                newAttack.GetComponent<IUseActionInput>().SetAction(_useActions[id]);
            }

            return newAttack;
        }
    }
}
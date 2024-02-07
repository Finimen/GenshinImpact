using Assets.Scripts.CombatSystem;
using Assets.Scripts.UnitSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees.Tasks
{
    public class AttackWithBaseAttackControllerWithTarget : Node
    {
        private BaseAttackControllerWithTarget _attackController;

        private float _randomness;
        protected float _upOffset;

        public AttackWithBaseAttackControllerWithTarget(ref Dictionary<string, object> dataContext,
            BaseAttackControllerWithTarget attackController, float randomness = 1f, float upOffset = 1) : base(ref dataContext)
        {
            _attackController = attackController;

            _randomness = randomness;
            _upOffset = upOffset;
        }

        public override NodeState Evaluate()
        {
            var unit = (Unit)GetData("Unit");
            var transform = (Transform)GetData("Transform");

            var target = Level.FindNearestEnemy(unit.Team, transform.position).transform;

            if (_attackController.UseAvailable)
            {
                transform.LookAt(target.position);

                var targetPoint = target.position + Vector3.up * _upOffset + new Vector3(Random.Range(-_randomness, _randomness), 
                    Random.Range(-_randomness, _randomness) / 2, Random.Range(-_randomness, _randomness));

                _attackController.SetTargetPoint(targetPoint);
                _attackController.Attack();
            }

            return _state;
        }
    }
}
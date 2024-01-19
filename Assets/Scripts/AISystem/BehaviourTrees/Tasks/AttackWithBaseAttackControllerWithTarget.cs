using Assets.Scripts.CombatSystem;
using Assets.Scripts.DamageableSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees.Tasks
{
    public class AttackWithBaseAttackControllerWithTarget : Node
    {
        private BaseAttackControllerWithTarget _attackController;

        private float _randomness;

        public AttackWithBaseAttackControllerWithTarget(ref Dictionary<string, object> dataContext,
            BaseAttackControllerWithTarget attackController, float randomness = 1f) : base(ref dataContext)
        {
            _attackController = attackController;
            _randomness = randomness;
        }

        public override NodeState Evaluate()
        {
            var target = ((DamageableObject)GetData("Player")).transform;
            var transform = (Transform)GetData("Transform");

            if (_attackController.UseAvailable)
            {
                transform.LookAt(target.position);

                var targetPoint = target.position + new Vector3(Random.Range(-_randomness, _randomness), 
                    Random.Range(-_randomness, _randomness) / 2, Random.Range(-_randomness, _randomness));

                _attackController.SetTargetPoint(targetPoint);
                _attackController.Attack();
            }

            return _state;
        }
    }
}
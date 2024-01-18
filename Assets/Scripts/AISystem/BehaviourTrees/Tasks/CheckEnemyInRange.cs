using Assets.Scripts.DamageableSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class CheckEnemyInRange : Node
    {
        private float _attackRange = 10;

        public CheckEnemyInRange(ref Dictionary<string, object> dataContext,
            float attackRange) : base(ref dataContext)
        {
            _attackRange = attackRange;
        }

        public override NodeState Evaluate()
        {
            var target = ((DamageableObject)GetData("Player")).transform;
            var transform = (Transform)GetData("Transform");

            if (Vector3.Distance(transform.position, target.position) <= _attackRange)
            {
                _state = NodeState.Success;
                return _state;
            }

            _state = NodeState.Failure;
            return _state;
        }
    }
}
using Assets.Scripts.DamageableSystem;
using Assets.Scripts.UnitSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class CheckEnemyInRange : Node
    {
        private Transform _transform;

        private float _attackRange = 10;

        public CheckEnemyInRange(ref Dictionary<string, object> dataContext,
            Transform transform, float attackRange) : base(ref dataContext)
        {
            _transform = transform;
            _attackRange = attackRange;
        }

        public override NodeState Evaluate()
        {
            Debug.Log(nameof(CheckEnemyInRange));

            var target = ((DamageableObject)GetData("Player")).transform;

            if (Vector3.Distance(_transform.position, target.position) <= _attackRange)
            {
                _state = NodeState.Success;
                return _state;
            }

            _state = NodeState.Failure;
            return _state;
        }
    }
}
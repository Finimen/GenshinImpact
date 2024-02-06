using Assets.Scripts.DamageableSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees.Tasks
{
    public class CheckPlayerOutRange : Node
    {
        private float _range = 10;

        public CheckPlayerOutRange(ref Dictionary<string, object> dataContext,
            float range) : base(ref dataContext)
        {
            _range = range;
        }

        public override NodeState Evaluate()
        {
            var target = ((DamageableObject)GetData("Player")).transform;
            var transform = (Transform)GetData("Transform");

            if (Vector3.Distance(transform.position, target.position) >= _range)
            {
                _state = NodeState.Success;
                return _state;
            }

            _state = NodeState.Failure;
            return _state;
        }
    }
}
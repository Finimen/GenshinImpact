using Assets.Scripts.UnitSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees.Tasks
{
    public class CheckEnemyInRange : Node
    {
        private float _range = 10;

        public CheckEnemyInRange(ref Dictionary<string, object> dataContext,
            float range) : base(ref dataContext)
        {
            _range = range;
        }

        public override NodeState Evaluate()
        {
            var unit = (Unit)GetData("Unit");
            var transform = (Transform)GetData("Transform");

            if (Level.IsEnemyInRange(unit.Team, transform.position, _range))
            {
                _state = NodeState.Success;
                return _state;
            }

            _state = NodeState.Failure;
            return _state;
        }
    }
}
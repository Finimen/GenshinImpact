using Assets.Scripts.UnitSystem;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts.AISystem.BehaviourTrees.Tasks
{
    public class TaskGoToEnemy : Node
    {
        private float _minDistance = .1f;

        public TaskGoToEnemy(ref Dictionary<string, object> dataContext,
              float minDistance = .1f) : base(ref dataContext)
        {
            _minDistance = minDistance;
        }

        public override NodeState Evaluate()
        {
            var agent = (NavMeshAgent)GetData("NavMeshAgent");
            var transform = (Transform)GetData("Transform");
            var unit = (Unit)GetData("Unit");

            var target = Level.FindNearestEnemy(unit.Team, transform.position).transform;

            if (Vector3.Distance(transform.position, target.position) > _minDistance)
            {
                agent.SetDestination(target.position);
            }
            else
            {
                _state = NodeState.Success;
                return _state;
            }

            _state = NodeState.Running;
            return _state;
        }
    }
}
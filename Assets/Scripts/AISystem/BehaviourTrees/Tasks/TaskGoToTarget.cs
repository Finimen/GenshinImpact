using Assets.Scripts.DamageableSystem;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class TaskGoToTarget : Node
    {
        private float _minDistance = .1f;

        public TaskGoToTarget(ref Dictionary<string, object> dataContext,
              float minDistance = .1f) : base(ref dataContext)
        {
            _minDistance = minDistance;
        }

        public override NodeState Evaluate()
        {
            var target = ((DamageableObject)GetData("Player")).transform;
            
            var transform = (Transform)GetData("Transform");
            var agent = (NavMeshAgent)GetData("NavMeshAgent");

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
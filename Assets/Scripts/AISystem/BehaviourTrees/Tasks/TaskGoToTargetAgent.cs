using Assets.Scripts.DamageableSystem;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class TaskGoToTargetAgent : Node
    {
        private NavMeshAgent _agent;
        private Transform _transform;

        private float _minDistance = .1f;

        public TaskGoToTargetAgent(ref Dictionary<string, object> dataContext,
            Transform transform, NavMeshAgent agent, float minDistance = .1f) : base(ref dataContext)
        {
            _transform = transform;
            _agent = agent; 
            _minDistance = minDistance;
        }

        public override NodeState Evaluate()
        {
            var target = ((DamageableObject)GetData("Player")).transform;

            if (Vector3.Distance(_transform.position, target.position) > _minDistance)
            {
                _agent.SetDestination(target.position);
            }

            _state = NodeState.Running;
            return _state;
        }
    }
}
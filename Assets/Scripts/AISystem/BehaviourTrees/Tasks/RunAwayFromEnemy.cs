using System.Collections.Generic;
using UnityEngine.AI;
using UnityEngine;
using Assets.Scripts.UnitSystem;

namespace Assets.Scripts.AISystem.BehaviourTrees.Tasks
{
    public class RunAwayFromEnemy : Node
    {
        private float _runOffset = 1f;

        public RunAwayFromEnemy(ref Dictionary<string, object> dataContext) : base(ref dataContext)
        {
            
        }

        public override NodeState Evaluate()
        {
            var unit = (Unit)GetData("Unit");

            var transform = (Transform)GetData("Transform");
            var agent = (NavMeshAgent)GetData("NavMeshAgent");

            var enemy = Level.FindNearestEnemy(unit.Team, transform.position);

            var direction = (transform.position - enemy.transform.position).normalized;

            agent.SetDestination(transform.position + direction);

            _state = NodeState.Running;
            return _state;
        }
    }
}
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Assets.Scripts.AISystem.WaypointSystem;

namespace Assets.Scripts.AISystem.BehaviourTrees.Tasks
{
    public class TaskPatrol : Node
    {
        private Waypoint _current;

        private float _minDistance = 2.5f;

        private float _waitTime = 1;
        private float _waitCounter;

        private bool _waiting = false;

        public TaskPatrol(ref Dictionary<string, object> dataContext, Waypoint start) : base(ref dataContext)
        {
            _current = start;

            _waitTime = start.WaitTime;
        }

        public override NodeState Evaluate()
        {
            var agent = (NavMeshAgent)GetData("NavMeshAgent");
            var transform = (Transform)GetData("Transform");

            if (_waiting)
            {
                _waitCounter += Time.deltaTime;

                if (_waitCounter < _waitTime)
                {
                    return _state;
                }

                _waiting = false;
            }

            if (Vector3.Distance(transform.position, _current.transform.position) < _minDistance)
            {
                _waiting = true;

                _waitCounter = 0;

                if (_current.IsEnd)
                {
                    _state = NodeState.Success;
                    return _state;
                }
                else
                {
                    _current = _current.GetNextWaypoint();

                    _waitTime = _current.WaitTime;
                }
            }
            else
            {
                agent.SetDestination(_current.transform.position);
            }

            _state = NodeState.Running;
            return _state;
        }
    }
}
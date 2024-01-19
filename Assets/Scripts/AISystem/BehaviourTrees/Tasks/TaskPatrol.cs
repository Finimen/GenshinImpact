using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Assets.Scripts.AISystem.WaypointSystem;

namespace Assets.Scripts.AISystem.BehaviourTrees.Tasks
{
    public class TaskPatrol : Node
    {
        private Waypoint[] _waypoints;

        private int _currentWaypoint;

        private float _minDistance = 2.5f;

        private float _waitTime = 1;
        private float _waitCounter;

        private bool _waiting = false;

        public TaskPatrol(ref Dictionary<string, object> dataContext, Waypoint[] waypoints) : base(ref dataContext)
        {
            _waypoints = waypoints;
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

            var waypoint = _waypoints[_currentWaypoint];

            if (Vector3.Distance(transform.position, waypoint.transform.position) < _minDistance)
            {
                _waiting = true;

                _waitCounter = 0;

                _currentWaypoint = (_currentWaypoint + 1) % _waypoints.Length;
            }
            else
            {
                agent.SetDestination(waypoint.transform.position);
            }

            _state = NodeState.Running;
            return _state;
        }
    }
}
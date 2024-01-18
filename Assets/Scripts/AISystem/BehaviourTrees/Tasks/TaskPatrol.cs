using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class TaskPatrol : Node
    {
        private Transform _transform;
        private Transform[] _waypoints;

        private int _currentWaypoint;

        private float _minDistance = 1;

        private float _waitTime = 1;
        private float _waitCounter;

        private float _speed = .5f;

        private bool _waiting = false;

        public TaskPatrol(ref Dictionary<string, object> dataContext,
            Transform transform, Transform[] waypoints, float speed = .5f) : base(ref dataContext)
        {
            _transform = transform;
            _waypoints = waypoints;

            _speed = speed;
        }

        public override NodeState Evaluate()
        {
            Debug.Log(nameof(TaskPatrol));

            if (_waiting)
            {
                _waitCounter += Time.deltaTime;

                if(_waitCounter < _waitTime)
                {
                    return _state;
                }

                _waiting = false;
            }

            var waypoint = _waypoints[_currentWaypoint];

            if(Vector3.Distance(_transform.position, waypoint.position) < _minDistance)
            {
                _waiting = true;
                
                _waitCounter = 0;

                _currentWaypoint = (_currentWaypoint + 1) % _waypoints.Length;
            }
            else
            {
                _transform.position = Vector3.MoveTowards(_transform.position, waypoint.position, _speed * Time.deltaTime);
                _transform.LookAt(waypoint.position);
            }

            _state = NodeState.Running;
            return _state;
        }
    }
}
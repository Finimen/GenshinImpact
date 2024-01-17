using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class TaskGoToTarget : Node
    {
        private Transform _transform;

        private float _minDistance = .1f;
        private float _speed;

        public TaskGoToTarget(Transform transform, float speed = .5f)
        {
            _transform = transform;
            _speed = speed;
        }

        public override NodeState Evaluate()
        {
            Debug.Log(nameof(TaskGoToTarget));

            var target = (Transform)GetData("target");

            if(target == null)
            {
                Debug.Log("null");
                
                target = MonoBehaviour.FindObjectOfType<PlayerUnit>().transform;
            }

            if (Vector3.Distance(_transform.position, target.position) > _minDistance)
            {
                _transform.position = Vector3.MoveTowards(_transform.position, target.position + Vector3.up,
                    _speed * Time.deltaTime);
                _transform.LookAt(target.position);
            }

            _state = NodeState.Running;
            return _state;
        }
    }
}
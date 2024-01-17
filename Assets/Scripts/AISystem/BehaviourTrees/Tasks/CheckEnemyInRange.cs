using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class CheckEnemyInRange : Node
    {
        private Transform _transform;

        private float _attackRange = 10;

        public CheckEnemyInRange(Transform transform, float attackRange)
        {
            _transform = transform;
            _attackRange = attackRange;
        }

        public override NodeState Evaluate()
        {
            Debug.Log(nameof(CheckEnemyInRange));

            var target = (Transform)GetData("target");

            if(target == null)
            {
                target = MonoBehaviour.FindObjectOfType<PlayerUnit>().transform;
                Debug.Log("dataSetted");
                SetData("target", target);
            }

            if (Vector3.Distance(_transform.position, target.position) <= _attackRange)
            {
                _state = NodeState.Success;
                return _state;
            }

            _state = NodeState.Failure;
            return _state;
        }
    }
}
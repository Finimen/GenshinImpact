using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class CheckEnemyInRange : Node
    {
        private Transform _transform;

        public CheckEnemyInRange(Transform transform)
        {
            _transform = transform;
        }

        public override NodeState Evaluate()
        {
            return base.Evaluate();
        }
    }
}
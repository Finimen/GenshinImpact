using UnityEngine;
using System.Collections.Generic;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class GuardBehaviourTree : Tree
    {
        [SerializeField] private Transform[] _waypoints;

        [SerializeField] private float _speed = 2f;
        [SerializeField] private float _attackRange = 10f;

        [Space(25)]
        [SerializeField] private List<DebugNode> _debugNodes;

        protected override Node SetupTree()
        {
            var taskPatrol = new TaskPatrol(ref _dataContext, transform, _waypoints, _speed);

            var checkEnemyInRange = new CheckEnemyInRange(ref _dataContext, transform, _attackRange);
            var taskGoToTarget = new TaskGoToTarget(ref _dataContext, transform, _speed);

            var sequence = new Sequence(ref _dataContext, new List<Node>
                {
                    checkEnemyInRange,
                    taskGoToTarget,
                });

            var root = new Selector(ref _dataContext, new List<Node>
            {
                sequence,
                taskPatrol,
            });

            _debugNodes.Add(new DebugNode(root, "Selector"));
            _debugNodes.Add(new DebugNode(sequence, "Sequence"));

            _debugNodes.Add(new DebugNode(taskPatrol, "TaskPatrol"));
            _debugNodes.Add(new DebugNode(checkEnemyInRange, "CheckEnemyInRange"));
            _debugNodes.Add(new DebugNode(taskGoToTarget, "TaskGoToTarget"));

            return root;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _attackRange);

            foreach (var node in _debugNodes)
            {
                node.Update();
            }
        }
    }
}
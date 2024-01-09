using UnityEngine;
using System.Collections.Generic;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class GuardBehaviourTree : Tree
    {
        [SerializeField] private Transform[] _waypoints;

        [SerializeField] private float _speed = 2f;
        [SerializeField] private float _attackRange = 10f;

        protected override Node SetupTree()
        {
            var root = new Selector(new List<Node>
            {
                new Sequence(new List<Node>
                {
                    new CheckEnemyInRange(transform, _attackRange),
                    new TaskGoToTarget(transform, _speed),
                }),
                new TaskPatrol(transform, _waypoints, _speed)
            });

            return root;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _attackRange);
        }
    }
}
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class GolemBehaviourTree : Tree
    {
        [SerializeField] private float _speed = 2f;
        [SerializeField] private float _attackRange = 10f;

        protected override Node SetupTree()
        {
            var distanceMoreSelector = new Selector(new List<Node>()
            {
                new TaskGoToTarget(transform, _speed),
            });

            var distanceRangeAttackSelector = new Selector(new List<Node>()
            {

            });

            var distanceForwardAttackSelector = new Selector(new List<Node>()
            {

            });

            var distanceMeleeAttackSelector = new Selector(new List<Node>()
            {

            });

            var root = new Selector(new List<Node>
            {
                distanceMoreSelector,
                distanceRangeAttackSelector, 
                distanceForwardAttackSelector, 
                distanceMeleeAttackSelector,
            });

            return root;
        }
    }
}
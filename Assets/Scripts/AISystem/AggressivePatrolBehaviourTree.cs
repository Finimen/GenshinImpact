using Assets.Scripts.AISystem.BehaviourTrees.Tasks;
using Assets.Scripts.AISystem.WaypointSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class AggressivePatrolBehaviourTree : AggressiveBehaviourTree, IWaypointsHandler
    {
        [Space(25)]
        [SerializeField] private Waypoint _waypoint;

        void IWaypointsHandler.SetCurrentWaypoint(Waypoint waypoint)
        {
            _waypoint = waypoint;
        }

        protected override Node SetupTree()
        {
            var attackNodes = new List<Node>();

            foreach (var attack in _attacks)
            {
                attackNodes.Add(SetupAttack(attack.AttackController, attack.AttackDistance));
            }

            foreach (var attack in _attacksWithTarget)
            {
                attackNodes.Add(SetupAttackWithTargets(attack.AttackController, attack.AttackDistance, attack.UpOffset));
            }

            var attackSelector = new Selector(ref _dataContext, attackNodes);

            var attackSequence = new Sequence(ref _dataContext, new List<Node>()
            {
                new CheckPlayerInRange(ref _dataContext, _detectDistance),
                attackSelector
            });

            var root = new Selector(ref _dataContext, new List<Node>()
            {
                attackSequence,
                new TaskPatrol(ref _dataContext, _waypoint),
            });

            return root;
        }
    }
}
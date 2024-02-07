using Assets.Scripts.AISystem.BehaviourTrees.Tasks;
using Assets.Scripts.AISystem.WaypointSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class PacificPatrolBehaviourTree : PacificBehaviourTree, IWaypointsHandler
    {
        [Space(25)]
        [SerializeField] private Waypoint _waypoint;

        void IWaypointsHandler.SetCurrentWaypoint(Waypoint waypoint)
        {
            _waypoint = waypoint;
        }

        protected override Node SetupTree()
        {
            var runSequence = new Sequence(ref _dataContext, new List<Node>()
            {
                new CheckEnemyInRange(ref _dataContext, _detectDistance),
                new RunAwayFromEnemy(ref _dataContext)
            });

            var root = new Selector(ref _dataContext, new List<Node>()
            {
                runSequence,
                new TaskPatrol(ref _dataContext, _waypoint),
            });

            return root;
        }
    }
}
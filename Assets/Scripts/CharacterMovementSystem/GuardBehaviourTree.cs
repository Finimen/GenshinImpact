using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class GuardBehaviourTree : Tree
    {
        [SerializeField] private Transform[] _waypoints;

        [SerializeField] private float _speed = 2f;

        protected override Node SetupTree()
        {
            var root = new TaskPatrol(transform, _waypoints, _speed);

            return root;
        }
    }
}
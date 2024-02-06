using Assets.Scripts.AISystem.BehaviourTrees;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts.AISystem
{
    public class PacificBehaviourTree : BaseTree
    {
        [SerializeField] protected float _detectDistance = 25;

        protected NavMeshAgent _agent;

        protected virtual void SetupContext()
        {
            SetData("Transform", transform);
            SetData("NavMeshAgent", _agent);
        }

        protected override Node SetupTree()
        {
            var attackNodes = new List<Node>();

            var attackSelector = new Selector(ref _dataContext, attackNodes);

            var root = new Sequence(ref _dataContext, new List<Node>()
            {
                new CheckPlayerInRange(ref _dataContext, _detectDistance),
                attackSelector
            });

            return root;
        }

        protected override void Start()
        {
            _agent = GetComponent<NavMeshAgent>();

            SetupContext();

            _root = SetupTree();
        }
    }
}
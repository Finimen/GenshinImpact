using Assets.Scripts.AISystem.BehaviourTrees;
using Assets.Scripts.AISystem.BehaviourTrees.Tasks;
using Assets.Scripts.UnitSystem;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts.AISystem
{
    public class PacificBehaviourTree : BaseTree
    {
        [SerializeField] protected float _detectDistance = 25;

        protected NavMeshAgent _agent;
        protected Unit _unit;

        protected virtual void SetupContext()
        {
            SetData("Transform", transform);
            SetData("NavMeshAgent", _agent);
            SetData("Unit", _unit);
        }

        protected override Node SetupTree()
        {
            var root = new Sequence(ref _dataContext, new List<Node>()
            {
                new CheckEnemyInRange(ref _dataContext, _detectDistance),
                new RunAwayFromEnemy(ref _dataContext)
            });

            return root;
        }

        protected override void Start()
        {
            _agent = GetComponent<NavMeshAgent>();

            _unit = GetComponent<Unit>();

            SetupContext();

            _root = SetupTree();
        }
    }
}
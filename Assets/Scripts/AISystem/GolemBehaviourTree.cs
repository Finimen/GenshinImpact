using Assets.Scripts.AISystem.BehaviourTrees.Tasks;
using Assets.Scripts.UnitSystem;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Zenject;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class GolemBehaviourTree : Tree
    {
        [SerializeField] private float _speed = 2f;
        [SerializeField] private float _attackRange = 10f;

        [Space(25)]
        [SerializeField] private List<DebugNode> _debugNodes;

        [Inject] private PlayerUnit _player;

        private NavMeshAgent _agent;

        protected override void Start()
        {
            _agent = GetComponent<NavMeshAgent>();

            SetupContext();

            _root = SetupTree();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(transform.position, _attackRange);
        }

        private void SetupContext()
        {
            SetData("Player", _player);
            SetData("Transform", transform);
        }

        protected override Node SetupTree()
        {
            var goToTarget = new TaskGoToTargetAgent(ref _dataContext, _agent);
            var checkEnemyInRange = new CheckEnemyInRange(ref _dataContext, _attackRange);
            var meleeAttack = new MeleeAttack(ref _dataContext);

            var sequence = new Sequence(ref _dataContext, new List<Node>()
            {
                goToTarget,
                checkEnemyInRange,
                meleeAttack,
            });

            var distanceMoreSelector = new Selector(ref _dataContext, new List<Node>()
            {
                sequence,
            });

            var distanceRangeAttackSelector = new Selector(ref _dataContext, new List<Node>()
            {

            });

            var distanceForwardAttackSelector = new Selector(ref _dataContext, new List<Node>()
            {

            });

            var distanceMeleeAttackSelector = new Selector(ref _dataContext, new List<Node>()
            {

            });

            var root = new Selector(ref _dataContext, new List<Node>
            {
                distanceMoreSelector,
                distanceRangeAttackSelector, 
                distanceForwardAttackSelector, 
                distanceMeleeAttackSelector,
            });

            _debugNodes.Add(new DebugNode(root, nameof(root)));

            _debugNodes.Add(new DebugNode(distanceMoreSelector, nameof(distanceMoreSelector)));
            _debugNodes.Add(new DebugNode(goToTarget, nameof(goToTarget)));

            _debugNodes.Add(new DebugNode(distanceRangeAttackSelector, nameof(distanceRangeAttackSelector)));
            
            _debugNodes.Add(new DebugNode(distanceForwardAttackSelector, nameof(distanceForwardAttackSelector)));
            
            _debugNodes.Add(new DebugNode(distanceMeleeAttackSelector, nameof(distanceMeleeAttackSelector)));

            return root;
        }
    }
}
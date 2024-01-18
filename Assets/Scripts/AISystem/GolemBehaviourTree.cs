using Assets.Scripts.AISystem.BehaviourTrees.Tasks;
using Assets.Scripts.CombatSystem;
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

        [Space(25)]
        [SerializeField] private BaseAttackController _forwardAttack;
        [SerializeField] private BaseAttackController _rangeAttack;

        [Space(25)]
        [SerializeField] private float _forwardAttackDistance = 5;
        [SerializeField] private float _rangeAttackDistance = 15;
        [SerializeField] private float _meleeAttack = 15;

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
            Gizmos.DrawWireSphere(transform.position, _meleeAttack);

            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, _rangeAttackDistance);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _forwardAttackDistance);
        }

        private void SetupContext()
        {
            SetData("Player", _player);
            SetData("Transform", transform);
        }

        protected override Node SetupTree()
        {
            var playerChasing = SetupPlayerChasing();
            
            var meleeAttack = SetupMeleeAttack();
            var rangeAttack = SetupRangeAttack();
            
            var forwardAttack = SetupForwardAttack();

            var root = new Selector(ref _dataContext, new List<Node>
            {
                meleeAttack,
                forwardAttack,
                rangeAttack,
            });
            return root;
        }

        private Node SetupPlayerChasing()
        {
            var checkEnemyOutRange = new CheckEnemyOutRange(ref _dataContext, _rangeAttackDistance);
            var goToTarget = new TaskGoToTargetAgent(ref _dataContext, _agent);

            var movementSequence = new Sequence(ref _dataContext, new List<Node>()
            {
                checkEnemyOutRange,
                goToTarget,
            });

            return movementSequence;
        }

        private Node SetupMeleeAttack()
        {
            var goToTarget = new TaskGoToTargetAgent(ref _dataContext, _agent);
            var checkEnemyInRange = new CheckEnemyInRange(ref _dataContext, _meleeAttack);
            var meleeAttack = new MeleeAttack(ref _dataContext);

            var meleeAttackSequence = new Sequence(ref _dataContext, new List<Node>()
            {
                goToTarget,
                checkEnemyInRange,
                meleeAttack,
            });

            return meleeAttackSequence;
        }

        private Node SetupRangeAttack()
        {
            var goToTarget = new TaskGoToTargetAgent(ref _dataContext, _agent);
            var checkEnemyInRange = new CheckEnemyInRange(ref _dataContext, _rangeAttackDistance);
            var rangeAttack = new AttackWhithBaseAttackController(ref _dataContext, _rangeAttack);

            var rangeAttackSequence = new Sequence(ref _dataContext, new List<Node>()
            {
                goToTarget,
                checkEnemyInRange,
                rangeAttack,
            });

            return rangeAttackSequence;
        }

        private Node SetupForwardAttack()
        {
            var goToTarget = new TaskGoToTargetAgent(ref _dataContext, _agent);
            var checkEnemyInRange = new CheckEnemyInRange(ref _dataContext, _forwardAttackDistance);
            var forwardAttack = new AttackWhithBaseAttackController(ref _dataContext, _forwardAttack);

            var rangeAttackSequence = new Sequence(ref _dataContext, new List<Node>()
            {
                goToTarget,
                checkEnemyInRange,
                forwardAttack,
            });

            return rangeAttackSequence;
        }
    }
}
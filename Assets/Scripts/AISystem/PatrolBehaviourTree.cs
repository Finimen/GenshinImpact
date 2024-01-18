using Assets.Scripts.AISystem.BehaviourTrees.Tasks;
using Assets.Scripts.AISystem.WaypointSystem;
using Assets.Scripts.CombatSystem;
using Assets.Scripts.UnitSystem;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Zenject;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class PatrolBehaviourTree : Tree
    {
        [SerializeField] private float _detectDistance = 25;

        [SerializeField] private Waypoint[] _waypoints;

        [Space(25)]
        [SerializeField] private AttackSettings[] _attacks = new AttackSettings[0];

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

            foreach (var attack in _attacks)
            {
                Gizmos.DrawWireSphere(transform.position, attack.AttackDistance);
            }

            Gizmos.color = Color.blue;

            Gizmos.DrawWireSphere(transform.position, _detectDistance);
        }

        private void SetupContext()
        {
            SetData("Player", _player);
            SetData("Transform", transform);
            SetData("NavMeshAgent", _agent);
        }

        protected override Node SetupTree()
        {
            var attackNodes = new List<Node>();

            foreach (var attack in _attacks)
            {
                attackNodes.Add(SetupAttack(attack.AttackController, attack.AttackDistance));
            }

            var attackSelector = new Selector(ref _dataContext, attackNodes);

            var attackSequence = new Sequence(ref _dataContext, new List<Node>()
            {
                new CheckEnemyInRange(ref _dataContext, _detectDistance),
                attackSelector
            });

            var root = new Selector(ref _dataContext, new List<Node>()
            {
                attackSequence,
                new TaskPatrol(ref _dataContext, _waypoints),
            });

            return root;
        }

        private Node SetupAttack(BaseAttackController attackController, float attackDistance)
        {
            var goToTarget = new TaskGoToTarget(ref _dataContext);
            var checkEnemyInRange = new CheckEnemyInRange(ref _dataContext, attackDistance);
            var attack = new AttackWithBaseAttackController(ref _dataContext, attackController);

            var attackSequence = new Sequence(ref _dataContext, new List<Node>()
            {
                goToTarget,
                checkEnemyInRange,
                attack,
            });

            return attackSequence;
        }
    }
}
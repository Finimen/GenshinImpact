using Assets.Scripts.AISystem.BehaviourTrees.Tasks;
using Assets.Scripts.CombatSystem;
using Assets.Scripts.UnitSystem;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Zenject;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class AggressiveBehaviourTree : BaseTree
    {
        [SerializeField] protected float _detectDistance = 25;
        [SerializeField] protected float _randomness = 1;

        [Space(25)]
        [SerializeField] protected AttackSettings[] _attacks = new AttackSettings[0];
        [SerializeField] protected AttackWithTargetSettings[] _attacksWithTarget = new AttackWithTargetSettings[0];

        [Inject] protected PlayerUnit _player;

        protected NavMeshAgent _agent;
        protected Unit _unit;

        protected virtual void SetupContext()
        {
            SetData("Unit", _unit);
            SetData("Player", _player);
            SetData("Transform", transform);
            SetData("NavMeshAgent", _agent);
        }

        protected override Node SetupTree()
        {
            var attackNodes = new List<Node>();

            foreach (var attack in _attacksWithTarget)
            {
                attackNodes.Add(SetupAttackWithTargets(attack.AttackController, attack.AttackDistance, attack.UpOffset));
            }

            foreach (var attack in _attacks)
            {
                attackNodes.Add(SetupAttack(attack.AttackController, attack.AttackDistance));
            }

            var attackSelector = new Selector(ref _dataContext, attackNodes);

            var root = new Sequence(ref _dataContext, new List<Node>()
            {
                new CheckPlayerInRange(ref _dataContext, _detectDistance),
                attackSelector
            });

            return root;
        }

        protected Node SetupAttack(BaseAttackController attackController, float attackDistance)
        {
            var goToTarget = new TaskGoToTarget(ref _dataContext);
            var checkEnemyInRange = new CheckPlayerInRange(ref _dataContext, attackDistance);
            var attack = new AttackWithBaseAttackController(ref _dataContext, attackController);

            var attackSequence = new Sequence(ref _dataContext, new List<Node>()
            {
                goToTarget,
                checkEnemyInRange,
                attack,
            });

            return attackSequence;
        }

        protected Node SetupAttackWithTargets(BaseAttackControllerWithTarget attackController, float attackDistance, float upOffset)
        {
            var goToTarget = new TaskGoToTarget(ref _dataContext);
            var checkEnemyInRange = new CheckPlayerInRange(ref _dataContext, attackDistance);
            var attack = new AttackWithBaseAttackControllerWithTarget(ref _dataContext, attackController, _randomness, upOffset);

            var attackSequence = new Sequence(ref _dataContext, new List<Node>()
            {
                goToTarget,
                checkEnemyInRange,
                attack,
            });

            return attackSequence;
        }

        protected override void Start()
        {
            _agent = GetComponent<NavMeshAgent>();

            _unit = GetComponent<Unit>();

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

            Gizmos.color = Color.yellow;

            foreach (var attack in _attacksWithTarget)
            {
                Gizmos.DrawWireSphere(transform.position, attack.AttackDistance);
            }

            Gizmos.color = Color.blue;

            Gizmos.DrawWireSphere(transform.position, _detectDistance);
        }
    }
}
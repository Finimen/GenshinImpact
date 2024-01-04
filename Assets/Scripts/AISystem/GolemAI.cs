using Assets.Scripts.CombatSystem;
using Assets.Scripts.UnitSystem;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts.AISystem
{
    [DisallowMultipleComponent]
    public class GolemAI : MonoBehaviour
    {
        [SerializeField] private BaseAttackController _forwardAttack;
        [SerializeField] private BaseAttackController _rangeAttack;

        [Space(25)]
        [SerializeField] private float _detectRadius = 25f;

        [SerializeField] private float _forwardAttackDistance = 5;
        [SerializeField] private float _rangeAttackDistance = 15;

        [Space(25)]
        [SerializeField] private Unit _target;

        private NavMeshAgent _agent;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();  
        } 

        private void Update()
        {
            var distance = Vector3.Distance(transform.position, _target.transform.position);

            if (distance <= _detectRadius)
            {
                if (distance <= _rangeAttackDistance && _rangeAttack.UseAvailable)
                {
                    _agent.isStopped = true;

                    transform.LookAt(_target.transform.position);

                    _rangeAttack.Attack();

                    Debug.Log("1");
                }
                else if (distance <= _forwardAttackDistance && _forwardAttack.UseAvailable)
                {
                    _agent.isStopped = true;

                    transform.LookAt(_target.transform.position);

                    _forwardAttack.Attack();

                    Debug.Log("2");
                }
                else
                {
                    _agent.isStopped = false;

                    _agent.SetDestination(_target.transform.position);

                    Debug.Log("3");
                }
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(transform.position, _detectRadius);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _rangeAttackDistance);
            Gizmos.DrawWireSphere(transform.position, _forwardAttackDistance);
        }
    }
}
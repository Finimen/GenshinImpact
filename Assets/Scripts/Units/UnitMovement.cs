using Assets.Scripts.CharacterMovementSystem;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Scripts.UnitSystem
{
    [RequireComponent(typeof(Unit))]
    [DisallowMultipleComponent]
    public class UnitMovement : MonoBehaviour
    {
        [SerializeField] private CharacterMover _mover;
        [SerializeField] private NavMeshAgent _agent;

        private Unit _unit;

        private void Enable()
        {
            if (_mover != null)
            {
                _mover.enabled = true;
            }

            if (_agent != null)
            {
                _agent.isStopped = false;
            }
        }

        private void Disable()
        {
            if (_mover != null)
            {
                _mover.enabled = false;
            }

            if (_agent != null)
            {
                _agent.isStopped = true;
            }
        }

        private void OnEnable()
        {
            _unit = GetComponent<Unit>();

            _unit.OnAttackStarted += Disable;
            _unit.OnAttackCompleted += Enable;
        }

        private void OnDisable()
        {
            _unit.OnAttackStarted -= Disable;
            _unit.OnAttackCompleted -= Enable;
        }
    }
}
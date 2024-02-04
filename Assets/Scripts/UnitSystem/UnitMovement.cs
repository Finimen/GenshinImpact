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
        private float _defaultAgentSpeed;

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

            if(_agent != null)
            {
                _defaultAgentSpeed = _agent.speed;
            }
        }

        private void OnDisable()
        {
            _unit.OnAttackStarted -= Disable;
            _unit.OnAttackCompleted -= Enable;
        }

        private void Update()
        {
            if(_mover != null)
            {
                _mover.SetMultiplierSpeed(_unit.SpeedFactor);
            }
            
            if( _agent != null)
            {
                _agent.speed = _defaultAgentSpeed * _unit.SpeedFactor;
            }
        }
    }
}
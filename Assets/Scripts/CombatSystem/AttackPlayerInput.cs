using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.CombatSystem
{
    public class AttackPlayerInput : BaseAttackPlayerInput
    {
        [SerializeField] private BaseAttackController _attackController;

        [SerializeField] private InputActionReference _useAction;

        private void Attack(InputAction.CallbackContext context)
        {
            if (_attackController.UseAvailable)
            {
                _attackController.Attack();
            }
        }

        private void OnEnable()
        {
            _useAction.action.Enable();

            _useAction.action.started += Attack;
        }

        private void OnDisable()
        {
            _useAction.action.Disable();

            _useAction.action.started -= Attack;
        }
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.CombatSystem
{
    public class AttackPlayerInput : BaseAttackPlayerInput, IUseActionInput
    {
        [SerializeField] private BaseAttackController _attackController;

        [SerializeField] private InputActionReference _useAction;

        void IUseActionInput.SetAction(InputActionReference useAction)
        {
            _useAction = useAction;
        }

        private void Attack(InputAction.CallbackContext context)
        {
            if (_attackController.UseAvailable)
            {
                _attackController.Attack();
            }
        }

        private IEnumerator EnableWithDelay()
        {
            yield return new WaitForSeconds(.1f);

            _useAction.action.Enable();

            _useAction.action.started += Attack;
        }

        private void OnEnable()
        {
            StartCoroutine(EnableWithDelay());
        }

        private void OnDisable()
        {
            _useAction.action.Disable();

            _useAction.action.started -= Attack;
        }
    }
}
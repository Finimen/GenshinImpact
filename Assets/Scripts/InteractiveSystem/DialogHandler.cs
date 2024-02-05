using Assets.Scripts.DialogSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Assets.Scripts.InteractiveSystem
{
    public class DialogHandler : InteractiveObject
    {
        [SerializeField] private DialogNode _corner;

        [SerializeField] private InputActionReference _action;

        [SerializeField] private UnityEvent _onUsed;

        public void EnableInput()
        {
            _action.action.Enable();
            _action.action.performed += Use;
        }

        public void DisableInput()
        {
            _action.action.Disable();
            _action.action.performed -= Use;
        }

        private void Use(InputAction.CallbackContext context)
        {
            _onUsed?.Invoke();

            Instantiate(_corner).Select();
        }
    }
}
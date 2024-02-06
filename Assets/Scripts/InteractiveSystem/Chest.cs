using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Assets.Scripts.InteractiveSystem
{
    public class Chest : InteractiveObject
    {
        public event Action OnOpened;

        [SerializeField] private InputActionReference _action;

        [SerializeField] private UnityEvent _onOpened;

        public void EnableInput()
        {
            _action.action.Enable();
            _action.action.performed += Open;
        }

        public void DisableInput()
        {
            _action.action.Disable();
            _action.action.performed -= Open;
        }

        private void Open(InputAction.CallbackContext context)
        {
            OnOpened?.Invoke();

            _onOpened?.Invoke();
        }
    }
}
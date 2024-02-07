using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Assets.Scripts.InteractiveSystem
{
    public class ScriptedItem : InteractiveObject
    {
        public event Action OnCollected;

        [SerializeField] private InputActionReference _action;

        [SerializeField] private UnityEvent _onCollected;

        public void EnableInput()
        {
            _action.action.Enable();
            _action.action.performed += Collect;
        }

        public void DisableInput()
        {
            _action.action.Disable();
            _action.action.performed -= Collect;
        }

        private void Collect(InputAction.CallbackContext context)
        {
            OnCollected?.Invoke();

            _onCollected?.Invoke();
        }
    }
}
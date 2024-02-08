using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine;
using System;
using Assets.Scripts.UI;

namespace Assets.Scripts.InteractiveSystem
{
    public class TaskBoard : InteractiveObject
    {
        public event Action OnOpened;

        [SerializeField] private InputActionReference _action;

        [SerializeField] private UnityEvent _onOpened;

        [SerializeField] private TaskSelectCanvas _canvas;

        private bool _isOpened;

        public void EnableInput()
        {
            _action.action.Enable();
            _action.action.performed += UpdateState;
        }

        public void DisableInput()
        {
            _action.action.Disable();
            _action.action.performed -= UpdateState;
        }

        private void UpdateState(InputAction.CallbackContext context)
        {
            _isOpened = !_isOpened;

            if (_isOpened)
            {
                OnOpened?.Invoke();

                _onOpened?.Invoke();

                _canvas.Render();
            }
            else
            {
                _canvas.Hide();
            }
        }
    }
}
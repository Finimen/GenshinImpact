using Assets.Scripts.DialogSystem;
using Assets.Scripts.Environment;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Zenject;

namespace Assets.Scripts.InteractiveSystem
{
    public class DialogHandler : InteractiveObject
    {
        [SerializeField] private DialogNode _corner;

        [SerializeField] private InputActionReference _action;

        [SerializeField] private UnityEvent _onUsed;

        [Inject] private DialogCanvas _canvas;
        [Inject] private CursorController _changer;

        public void EnableInput()
        {
            _action.action.Enable();
            _action.action.performed += Use;
        }

        public void DisableInput()
        {
            _action.action.Disable();
            _action.action.performed -= Use;

            _canvas.CloseIfMyDialog(this);

            _changer.Disable();
        }

        private void Use(InputAction.CallbackContext context)
        {
            _onUsed?.Invoke();

            _canvas.SetCurrent(this);
            _corner.Select();

            _changer.Enable();
        }
    }
}
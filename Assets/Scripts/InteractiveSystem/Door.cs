using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Assets.Scripts.InteractiveSystem
{
    public class Door : InteractiveObject
    {
        [SerializeField] private InputActionReference _action;

        [SerializeField] private string _openAnimation = "Open";
        [SerializeField] private string _closeAnimation = "Close";

        [Space(25)]
        [SerializeField] private UnityEvent _onOpened;

        private Animator _animator;

        private bool _isOpened;

        public void EnableInput()
        {
            _action.action.Enable();
            _action.action.performed += PlayAnimation;
        }

        public void DisableInput()
        {
            _action.action.Disable();
            _action.action.performed -= PlayAnimation;
        }

        public void PlayAnimation(InputAction.CallbackContext context)
        {
            _isOpened = !_isOpened;

            _animator.SetBool(_openAnimation, _isOpened);
            _animator.SetBool(_closeAnimation, !_isOpened);

            if (_isOpened)
            {
                _onOpened?.Invoke();
            }
        }

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }
    }
}
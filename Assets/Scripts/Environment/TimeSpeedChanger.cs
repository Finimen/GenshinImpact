using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Environment
{
    public class TimeSpeedChanger : MonoBehaviour
    {
        [SerializeField] private float _slowedSpeed;

        [SerializeField] private InputActionReference _timeAction;

        private bool _isSlowed;

        private void OnEnable()
        {
            _timeAction.action.Enable();
            _timeAction.action.performed += ChangeTime;
        }

        private void OnDisable()
        {
            _timeAction.action.Disable();
            _timeAction.action.performed -= ChangeTime;
        }

        private void ChangeTime(InputAction.CallbackContext context)
        {
            _isSlowed = !_isSlowed;

            Time.timeScale = _isSlowed? _slowedSpeed : 1;
        }
    }
}
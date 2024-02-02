using Assets.Scripts.CameraSystem;
using Assets.Scripts.Environment;
using Assets.Scripts.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Assets.Scripts.ImprovementSystem
{
    public class ImprovementController : MonoBehaviour
    {
        [SerializeField] private InputActionReference _improvementAction;

        [SerializeField] private ImprovementPlayerCamera _improvementCamera;
        [SerializeField] private UIAnimator _canvas;

        [SerializeField] private Transform _attackParent;

        [Inject] private CursorController _cursorController;

        private void OnEnable()
        {
            _improvementAction.action.Enable();
            _improvementAction.action.performed += ChangeActive;
        }

        private void OnDisable()
        {
            _improvementAction.action.Disable();
            _improvementAction.action.performed += ChangeActive;
        }

        private void ChangeActive(InputAction.CallbackContext context)
        {
            if(_canvas.transform.localScale == Vector3.zero)
            {
                _canvas.SetActive(true);
                _cursorController.Enable();

                _improvementCamera.enabled = true;
                _attackParent.gameObject.SetActive(false);
            }
            else
            {
                _canvas.SetActive(false);
                _cursorController.Disable();

                _improvementCamera.enabled = false;
                _attackParent.gameObject.SetActive(true);
            }
        }
    }
}
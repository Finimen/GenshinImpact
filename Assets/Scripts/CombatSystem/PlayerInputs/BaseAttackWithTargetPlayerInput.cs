using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.CombatSystem
{
    public class BaseAttackWithTargetPlayerInput : BaseAttackPlayerInput, IUseActionInput
    {
        [SerializeField] private BaseAttackControllerWithTarget _attackController;

        [SerializeField] private InputActionReference _useAction;
        [SerializeField] private InputActionReference _cancelAction;

        [SerializeField] private bool _onlySceneLayer;

        private bool _canceled;

        public bool IsAiming { get; private set; }

        void IUseActionInput.SetAction(InputActionReference useAction)
        {
            _useAction = useAction;
        }

        private void OnStarted(InputAction.CallbackContext context)
        {
            StartAiming();
        }

        private void OnCanceled(InputAction.CallbackContext context)
        {
            StopAiming();

            _attackController.SetTargetPoint(_targetPoint);

            if (_attackController.UseAvailable && !_canceled)
            {
                _attackController.Attack();
            }

            _canceled = false;
        }

        protected override void StartAiming()
        {
            base.StartAiming();

            IsAiming = true;
        }

        protected override void StopAiming()
        {
            IsAiming = false;

            var ray = Camera.main.ScreenPointToRay(_cursorController.Position);

            if (_onlySceneLayer)
            {
                RayToScene(ray);
            }
            else
            {
                RayToObjects(ray);
            }

            _cursorController.Disable();
        }

        private void Cancel()
        {
            _canceled = true;

            StopAiming();
        }

        private void RayToObjects(Ray ray)
        {
            if (Physics.Raycast(ray, out var hit, _raycastSettings.Distance, _raycastSettings.LayerMask, _raycastSettings.TriggerInteraction))
            {
                _targetPoint = hit.point;
            }
        }

        private void RayToScene(Ray ray)
        {
            if (Physics.Raycast(ray, out var hit, _raycastSettings.Distance, _raycastSettings.LayerMask, _raycastSettings.TriggerInteraction))
            {
                if (Physics.Raycast(hit.point + Vector3.up, -Vector3.up, out var groundHit, _raycastSettings.Distance, _raycastSettings.SceneLayer, _raycastSettings.TriggerInteraction))
                {
                    _targetPoint = groundHit.point;
                }
                else
                {
                    _targetPoint = hit.point;
                }
            }
        }

        private IEnumerator EnableWithDelay()
        {
            yield return new WaitForSeconds(.1f);

            _useAction.action.Enable();
            _cancelAction.action.Enable();

            _useAction.action.started += OnStarted;
            _useAction.action.canceled += OnCanceled;

            _cancelAction.action.performed += (context) => Cancel();
        }

        private void OnEnable()
        {
            StartCoroutine(EnableWithDelay());
        }

        private void OnDisable()
        {
            _useAction.action.Disable();
            _cancelAction.action.Disable();

            _useAction.action.started -= OnStarted;
            _useAction.action.canceled -= OnCanceled;

            _cancelAction.action.performed -= (context) => Cancel();
        }
    }
}
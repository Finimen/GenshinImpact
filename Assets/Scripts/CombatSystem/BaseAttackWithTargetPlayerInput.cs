using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class BaseAttackWithTargetPlayerInput : BaseAttackPlayerInput
    {
        [SerializeField] private BaseAttackControllerWithTarget _attackController;

        [SerializeField] private KeyCode _useKey = KeyCode.Mouse0;

        [SerializeField] private bool _onlySceneLayer;

        public bool IsAiming { get; private set; }

        private void Update()
        {
            if (!_attackController.UseAvailable)
            {
                return;
            }

            if (Input.GetKeyDown(_useKey))
            {
                StartAiming();

                IsAiming = true;
            }

            if (Input.GetKeyUp(_useKey))
            {
                StopAiming();

                IsAiming = false;

                _attackController.SetTargetPoint(_targetPoint);

                _attackController.Attack();
            }
        }

        protected override void StopAiming()
        {
            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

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
    }
}
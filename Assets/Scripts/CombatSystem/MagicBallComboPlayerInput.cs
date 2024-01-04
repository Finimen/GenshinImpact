using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBallComboPlayerInput : BaseAttackPlayerInput
    {
        [SerializeField] private KeyCode _useKey = KeyCode.Mouse0;

        [SerializeField] private MagicBallComboController _attackController;

        private void Update()
        {
            if (!_attackController.UseAvailable)
            {
                return;
            }

            if (Input.GetKeyDown(_useKey))
            {
                StartAiming();
            }

            if (Input.GetKeyUp(_useKey))
            {
                StopAiming();

                _attackController.SetTargetPoint(_targetPoint);

                _attackController.Attack();
            }
        }

        protected override void StopAiming()
        {
            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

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

            _cursorController.Disable();
        }
    }
}
using Assets.Scripts.Environment;
using Assets.Scripts.Settings;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.CombatSystem
{
    public abstract class BaseAttackPlayerInput : MonoBehaviour
    {
        [Inject] protected CombatRaycastSettings _raycastSettings;

        [Inject] protected Camera _camera;
        [Inject] protected VirtualCursorController _cursorController;

        protected Vector3 _targetPoint;

        protected virtual void StartAiming()
        {
            _cursorController.Enable();
        }

        protected virtual void StopAiming()
        {
            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out var hit, _raycastSettings.Distance, _raycastSettings.LayerMask, _raycastSettings.TriggerInteraction))
            {
                _targetPoint = hit.point;
            }

            _cursorController.Disable();
        }
    }
}
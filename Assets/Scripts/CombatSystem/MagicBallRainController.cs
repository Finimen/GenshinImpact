using Assets.Scripts.Environment;
using Assets.Scripts.Settings;
using Assets.Scripts.UnitSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBallRainController : BaseAttackController
    {
        [Space(25)]
        [SerializeField] private MagicBallRain _template;

        [Space(25)]
        [SerializeField] private Unit _handler;

        [Space(25)]
        [SerializeField] private float _attackTime = 1.5f;

        [Inject] private CombatRaycastSettings _raycastSettings;

        [Inject] private Camera _camera;
        [Inject] private CursorController _cursorController;

        private Vector3 _targetPoint;

        private void Update()
        {
            if (_handler.Stamina < _template.StaminaPrice || _reloadCoroutine != null)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Mouse1))
            {
                StartAiming();
            }

            if (Input.GetKeyUp(KeyCode.Mouse1))
            {
                StopAiming();

                SpawnRain();
            }
        }

        private void StartAiming()
        {
            _cursorController.Enable();
        }

        private void StopAiming()
        {
            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out var hit, _raycastSettings.Distance, _raycastSettings.LayerMask, _raycastSettings.TriggerInteraction))
            {
                if(Physics.Raycast(hit.point + Vector3.up, -Vector3.up, out var groundHit, _raycastSettings.Distance, _raycastSettings.SceneLayer, _raycastSettings.TriggerInteraction))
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

        private void SpawnRain()
        {
            var newRain = _container.InstantiatePrefab(_template, _targetPoint, Quaternion.identity, null)
                .GetComponent<MagicBallRain>();

            _handler.DecreaseStamina(_template.StaminaPrice);

            _handler.StartAttack(_attackTime);

            StartCoroutine(Reload());
        }
    }
}
using Assets.Scripts.Environment;
using Assets.Scripts.Settings;
using Assets.Scripts.UnitSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.CombatSystem
{
    public class MagicComboController : BaseAttackController
    {
        [Space(25)]
        [SerializeField] private MagicBallCombo _template;
        [SerializeField] private Transform _spawnPoint;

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

            if (Input.GetKeyDown(KeyCode.Space))
            {
                StartAiming();
            }

            if (Input.GetKeyUp(KeyCode.Space))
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

        private void SpawnRain()
        {
            var newCombo = _container.InstantiatePrefab(_template, _spawnPoint.position, _spawnPoint.rotation, null)
                .GetComponent<MagicBallCombo>();

            newCombo.TargetPoint = _targetPoint;

            _handler.DecreaseStamina(_template.StaminaPrice);

            _handler.StartAttack(_attackTime);

            StartCoroutine(Reload());
        }
    }
}
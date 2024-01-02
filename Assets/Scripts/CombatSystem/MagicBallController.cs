using Assets.Scripts.Environment;
using Assets.Scripts.Settings;
using Assets.Scripts.UnitSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBallController : BaseAttackController
    {
        [SerializeField] private MagicBall _template;

        [SerializeField] private Transform _spawnPoint;

        [Space(25)]
        [SerializeField] private Unit _handler;

        [Space(25)]
        [SerializeField] private float _attackTime = .5f;

        [Inject] private CombatRaycastSettings _raycastSettings;

        [Inject] private Camera _camera;
        [Inject] private CursorController _cursorController;

        private Vector3 _targetPoint;

        private void Update()
        {
            if(_handler.Stamina < _template.StaminaPrice || _reloadCoroutine != null)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                StartAiming();
            }

            if (Input.GetKeyUp(KeyCode.Mouse0))
            {
                StopAiming();

                SpawnBall();
            }
        }

        private void StartAiming()
        {
            _cursorController.Enable();
        }

        private void StopAiming()
        {
            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if(Physics.Raycast(ray, out var hit, _raycastSettings.Distance, _raycastSettings.LayerMask, _raycastSettings.TriggerInteraction))
            {
                _targetPoint = hit.point;
            }

            _cursorController.Disable();
        }

        private void SpawnBall()
        {
            var newBall = _container.InstantiatePrefab(_template, _spawnPoint.position, _spawnPoint.rotation, null)
                .GetComponent<MagicBall>();

            newBall.TargetPoint = _targetPoint;

            _handler.DecreaseStamina(_template.StaminaPrice);

            _handler.StartAttack(_attackTime);

            StartCoroutine(Reload());
        }
    }
}
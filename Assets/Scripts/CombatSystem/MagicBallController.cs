using Assets.Scripts.Environment;
using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBallController : MonoBehaviour
    {
        [SerializeField] private MagicBall _template;

        [SerializeField] private Transform _spawnPoint;

        [Space(25)]
        [SerializeField] private Unit _handler;

        [Space(25)]
        [SerializeField] private float _distance = 1000;
        [SerializeField] private LayerMask _layerMask;
        [SerializeField] private QueryTriggerInteraction _triggerInteraction;

        private Camera _camera;
        private CursorController _cursorController;

        private Vector3 _targetPoint;

        private void Start()
        {
            _camera = FindObjectOfType<Camera>();
            _cursorController = FindObjectOfType<CursorController>();
        }

        private void Update()
        {
            if(_handler.Stamina < _template.StaminaPrice)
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

            if(Physics.Raycast(ray, out var hit, _distance, _layerMask, _triggerInteraction))
            {
                _targetPoint = hit.point;
            }

            _cursorController.Disable();
        }

        private void SpawnBall()
        {
            var newBall = Instantiate(_template, _spawnPoint.position, _spawnPoint.rotation);

            newBall.TargetPoint = _targetPoint;

            _handler.DecreaseStamina(_template.StaminaPrice);
        }
    }
}
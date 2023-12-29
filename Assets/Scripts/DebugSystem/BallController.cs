using Assets.Scripts.Environment;
using UnityEngine;

namespace Assets.Scripts.DebugSystem
{
    public class BallController : MonoBehaviour
    {
        [SerializeField] private Ball _template;

        [SerializeField] private Transform _spawnPoint;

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
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                StartAiming();
            }

            if(Input.GetKeyUp(KeyCode.Mouse0))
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

            if(Physics.Raycast(ray, out var hit))
            {
                _targetPoint = hit.point;
            }

            _cursorController.Disable();
        }

        private void SpawnBall()
        {
            var newBall = Instantiate(_template, _spawnPoint.position, _spawnPoint.rotation);

            newBall.TargetPoint = _targetPoint;
        }
    }
}
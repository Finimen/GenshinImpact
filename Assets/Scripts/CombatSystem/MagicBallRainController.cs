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

        public void SetTargetPoint(Vector3 targetPoint)
        {
            _targetPoint = targetPoint;
        }

        protected override void CreateAttack()
        {
            var newRain = _container.InstantiatePrefab(_template, _targetPoint, Quaternion.identity, null)
                .GetComponent<MagicBallRain>();

            _handler.DecreaseStamina(_template.StaminaPrice);

            _handler.StartAttack(_attackTime);

            StartCoroutine(Reload());
        }
    }
}
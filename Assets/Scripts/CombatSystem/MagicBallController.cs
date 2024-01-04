using Assets.Scripts.UnitSystem;
using UnityEngine;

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

        private Vector3 _targetPoint;

        public void SetTargetPoint(Vector3 targetPoint)
        {
            _targetPoint = targetPoint;
        }

        protected override void CreateAttack()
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
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBallController : BaseAttackControllerWithTarget
    {
        [Space(25)]
        [SerializeField] private MagicBall _template;

        [SerializeField] private Transform _spawnPoint;

        public override bool UseAvailable => _reloadCoroutine == null && _handler.Stamina >= _template.StaminaPrice;

        protected override void CreateAttack()
        {
            var newBall = _container.InstantiatePrefab(_template, _spawnPoint.position, _spawnPoint.rotation, _parentsSettings.AttacksParent)
                .GetComponent<MagicBall>();

            newBall.TargetPoint = _targetPoint;

            _handler.DecreaseStamina(_template.StaminaPrice);

            _handler.StartAttack(_attackTime);

            StartCoroutine(Reload());
        }
    }
}
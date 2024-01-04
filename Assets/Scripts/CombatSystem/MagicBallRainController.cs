using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBallRainController : BaseAttackControllerWithTarget
    {
        [Space(25)]
        [SerializeField] private MagicBallRain _template;

        [Space(25)]
        [SerializeField] private Unit _handler;

        [Space(25)]
        [SerializeField] private float _attackTime = 1.5f;

        public override bool UseAvailable => base.UseAvailable && _handler.Stamina >= _template.StaminaPrice;

        protected override void CreateAttack()
        {
            var newRain = _container.InstantiatePrefab(_template, _targetPoint, Quaternion.identity, _parentsSettings.AttacksParent)
                .GetComponent<MagicBallRain>();

            _handler.DecreaseStamina(_template.StaminaPrice);

            _handler.StartAttack(_attackTime);

            StartCoroutine(Reload());
        }
    }
}
using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBallComboController : BaseAttackControllerWithTarget
    {
        [Space(25)]
        [SerializeField] private MagicBallCombo _template;
        [SerializeField] private Transform _spawnPoint;

        public override bool UseAvailable => base.UseAvailable && _handler.Stamina >= _template.StaminaPrice;

        protected override void CreateAttack()
        {
            var newCombo = _container.InstantiatePrefab(_template, _spawnPoint.position, _spawnPoint.rotation, _parentsSettings.AttacksParent)
                .GetComponent<MagicBallCombo>();

            newCombo.TargetPoint = _targetPoint;

            _handler.DecreaseStamina(_template.StaminaPrice);

            _handler.StartAttack(_attackTime);

            StartCoroutine(Reload());
        }
    }
}
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class AttackInRayCastPointController : BaseAttackControllerWithTarget
    {
        [Space(25)]
        [SerializeField] private BaseAttackPart _template;

        public override bool UseAvailable => base.UseAvailable && _handler.Stamina >= _template.StaminaPrice;

        protected override void CreateAttack()
        {
            var attack = _container.InstantiatePrefab(_template, _targetPoint, Quaternion.identity, _parentsSettings.AttacksParent)
                .GetComponent<BaseAttackPart>();

            _handler.DecreaseStamina(_template.StaminaPrice);

            _reloadCoroutine = StartCoroutine(Reload(_template.ReloadTime));
        }
    }
}
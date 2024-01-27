using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBallComboController : BaseAttackControllerWithTarget
    {
        [Space(25)]
        [SerializeField] private MagicBallCombo _template;
        [SerializeField] private AttackSpawnType _spawnType;

        public override bool UseAvailable => base.UseAvailable && _handler.Stamina >= _template.StaminaPrice;

        protected override void CreateAttack()
        {
            var spawnPoint = _handler.GetSpawnPoint(_spawnType);

            var newCombo = _container.InstantiatePrefab(_template, spawnPoint.position, spawnPoint.rotation, _parentsSettings.AttacksParent)
                .GetComponent<MagicBallCombo>();

            newCombo.TargetPoint = _targetPoint;

            _handler.DecreaseStamina(_template.StaminaPrice);

            _reloadCoroutine = StartCoroutine(Reload());
        }
    }
}
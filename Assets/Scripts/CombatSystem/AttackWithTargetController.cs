using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class AttackWithTargetController : BaseAttackControllerWithTarget
    {
        [Space(25)]
        [SerializeField] private AttackWithTarget _template;
        [SerializeField] private AttackSpawnType _spawnType;

        public override bool UseAvailable => _reloadCoroutine == null && _handler.Stamina >= _template.StaminaPrice;

        protected override void CreateAttack()
        {
            var spawnPoint = _handler.GetSpawnPoint(_spawnType);

            var newBall = _container.InstantiatePrefab(_template, spawnPoint.position, spawnPoint.rotation, _parentsSettings.AttacksParent)
                .GetComponent<AttackWithTarget>();

            newBall.TargetPoint = _targetPoint;

            _handler.DecreaseStamina(_template.StaminaPrice);

            _reloadCoroutine = StartCoroutine(Reload(_template.ReloadTime));
        }
    }
}
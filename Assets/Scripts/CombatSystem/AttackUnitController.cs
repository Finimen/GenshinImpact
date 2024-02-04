using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class AttackUnitController : BaseAttackController
    {
        [SerializeField] private BaseAttackUnit _template;

        public override bool UseAvailable => base.UseAvailable && _handler.Stamina >= _template.StaminaPrice;

        protected override void CreateAttack()
        {
            var spawnPoint = _handler.GetSpawnPoint(_template.SpawnType);

            var attack = _container.InstantiatePrefab(_template, spawnPoint.position, spawnPoint.rotation, null);

            _handler.DecreaseStamina(_template.StaminaPrice);

            StartCoroutine(Reload(_template.ReloadTime));
        }
    }
}
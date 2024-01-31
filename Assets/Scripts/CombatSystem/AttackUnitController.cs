using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class AttackUnitController : BaseAttackController
    {
        [SerializeField] private BaseAttackUnit _template;

        protected override void CreateAttack()
        {
            var spawnPoint = _handler.GetSpawnPoint(_template.SpawnType);

            var attack = _container.InstantiatePrefab(_template, spawnPoint.position, spawnPoint.rotation, null);
        }
    }
}
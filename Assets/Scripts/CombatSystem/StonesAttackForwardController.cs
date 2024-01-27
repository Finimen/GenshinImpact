using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class StonesAttackForwardController : BaseAttackController
    {
        [Space(25)]
        [SerializeField] private GameObject _template;
        [SerializeField] private AttackSpawnType _attackSpawnType;

        protected override void CreateAttack()
        {
            var spawnPoint = _handler.GetSpawnPoint(_attackSpawnType);

            _container.InstantiatePrefab(_template, spawnPoint.position, spawnPoint.rotation, _parentsSettings.AttacksParent);

            _reloadCoroutine = StartCoroutine(Reload());
        }
    }
}
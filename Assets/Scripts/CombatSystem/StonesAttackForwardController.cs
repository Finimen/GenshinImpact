using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class StonesAttackForwardController : BaseAttackController
    {
        [SerializeField] private Transform _spawnPoint;

        [SerializeField] private GameObject _template;

        protected override void CreateAttack()
        {
            _container.InstantiatePrefab(_template, _spawnPoint.position, _spawnPoint.rotation, _parentsSettings.AttacksParent);

            _reloadCoroutine = StartCoroutine(Reload());

            _handler.StartAttack(_attackTime);
        }
    }
}
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class StonesAttackAroundController : BaseAttackController
    {
        [SerializeField] private Transform _spawnPoint;

        [SerializeField] private GameObject _template;

        protected override void CreateAttack()
        {
            Instantiate(_template, _spawnPoint.position, _spawnPoint.rotation);

            _reloadCoroutine = StartCoroutine(Reload());
        }
    }
}
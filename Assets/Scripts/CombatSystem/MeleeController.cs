using System.Collections;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MeleeController : BaseAttackController
    {
        [SerializeField] private DamageZone _damageZone;

        protected override void CreateAttack()
        {
            _damageZone.DamageEnabled = true;

            StartCoroutine(DisableZone());
        }

        private IEnumerator DisableZone()
        {
            yield return new WaitForSeconds(_reloadTime);

            _damageZone.DamageEnabled = false;
        }
    }
}
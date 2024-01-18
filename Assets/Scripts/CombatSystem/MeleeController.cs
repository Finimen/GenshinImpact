using System.Collections;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MeleeController : BaseAttackController
    {
        [SerializeField] private DamageZone _damageZone;

        private Coroutine _coroutine;

        protected override void CreateAttack()
        {
            if(_coroutine != null)
            {
                StopCoroutine(_coroutine);
            }

            _coroutine = StartCoroutine(DisableZone());
        }

        private IEnumerator DisableZone()
        {
            _damageZone.DamageEnabled = true;

            yield return new WaitForSeconds(_reloadTime);

            _damageZone.DamageEnabled = false;
        }
    }
}
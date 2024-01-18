using System.Collections;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MeleeController : BaseAttackController
    {
        [Space(25)]
        [SerializeField] private DamageZone[] _damageZones = new DamageZone[0];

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
            foreach(var zone in _damageZones)
            {
                zone.DamageEnabled = true;
            }

            yield return new WaitForSeconds(_reloadTime);

            foreach (var zone in _damageZones)
            {
                zone.DamageEnabled = false;
            }
        }
    }
}
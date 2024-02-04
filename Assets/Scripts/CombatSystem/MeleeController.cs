using System.Collections;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MeleeController : BaseAttackController
    {
        [Space(25)]
        [SerializeField] private DamageZone[] _damageZones = new DamageZone[0];
        
        [SerializeField] private float _reloadTime = 3;
        [SerializeField] private int _staminaPrice = 5;

        private Coroutine _coroutine;

        public override bool UseAvailable => _reloadCoroutine == null && _handler.Stamina >= _staminaPrice;

        protected override void CreateAttack()
        {
            _handler.DecreaseStamina(_staminaPrice);

            if (_coroutine != null)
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
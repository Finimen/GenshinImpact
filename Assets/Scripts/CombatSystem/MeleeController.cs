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

        private Coroutine _zoneCoroutine;

        public override bool UseAvailable => _reloadCoroutine == null && _handler.Stamina >= _staminaPrice;

        public void SetDamageZones(DamageZone[] damageZones)
        {
            _damageZones = damageZones;
        }

        protected override void CreateAttack()
        {
            _handler.DecreaseStamina(_staminaPrice);

            if (_zoneCoroutine != null)
            {
                StopCoroutine(_zoneCoroutine);
            }

            _reloadCoroutine = StartCoroutine(Reload(_reloadTime));

            _zoneCoroutine = StartCoroutine(DisableZone());
        }

        private IEnumerator DisableZone()
        {
            foreach (var zone in _damageZones)
            {
                zone.DamageEnabled = true;
            }

            yield return new WaitForSeconds(_reloadTime * .95f);

            foreach (var zone in _damageZones)
            {
                zone.DamageEnabled = false;
            }
        }
    }
}
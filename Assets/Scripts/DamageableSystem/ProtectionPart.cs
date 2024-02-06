using UnityEngine;

namespace Assets.Scripts.DamageableSystem
{
    public class ProtectionPart : DamageableObject
    {
        [SerializeField] private DamageableObject _handler;

        [SerializeField, Range(0, 1)] private float _protection = .5f;

        [Space(25)]
        [SerializeField] private bool _autoGetParent;

        public override float GetDamage(float amount, DamageType damageType)
        {
            amount = amount * (1 - _protection);
            return _handler.GetDamage(amount, damageType);
        }

        private void OnEnable()
        {
            if (_autoGetParent)
            {
                _handler = GetComponentInParent<DamageableObject>();
            }
        }
    }
}
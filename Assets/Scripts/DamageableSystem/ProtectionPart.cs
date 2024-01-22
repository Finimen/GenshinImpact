using UnityEngine;

namespace Assets.Scripts.DamageableSystem
{
    public class ProtectionPart : DamageableObject
    {
        [SerializeField] private DamageableObject _handler;

        [SerializeField, Range(0, 1)] private float _protection = .5f;

        public override void GetDamage(float amount, bool heavyDamage = false)
        {
            _handler.GetDamage(amount * (1 - _protection), heavyDamage);
        }
    }
}
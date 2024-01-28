using Assets.Scripts.DamageableSystem;
using UnityEngine;

namespace Assets.Scripts.ImmunitySystem
{
    [CreateAssetMenu(menuName = "Combat/Immunity/DamageImmunity")]
    public class DamageImmunity : ScriptableObject
    {
        [SerializeField] private DamageType _damageType;

        [SerializeField] private float _multiplier = 1;
        [SerializeField] private float _offset;

        public DamageType DamageType => _damageType;

        public float Use(float amount)
        {
            return Mathf.Clamp((amount + _offset) * _multiplier, 0, float.MaxValue);
        }
    }
}
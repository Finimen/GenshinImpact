using Assets.Scripts.BuffSystem;
using Assets.Scripts.DamageableSystem;
using UnityEngine;

namespace Assets.Scripts.ImmunitySystem
{
    public abstract class BaseImmunity : ScriptableObject
    {
        [field: SerializeField] public DamageType DamageType { get; private set; }

        public abstract void Use(BaseBuff buff);
    }
}
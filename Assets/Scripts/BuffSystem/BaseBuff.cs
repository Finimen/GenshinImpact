using Assets.Scripts.DamageableSystem;
using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.BuffSystem
{
    public abstract class BaseBuff : ScriptableObject
    {
        protected Unit _handler;

        protected float _efficiency = 1;
        protected float _threshold = 0;

        [field: SerializeField] public DamageType DamageType { get; private set; }
        [field: SerializeField] public BaseBuff OnlyOneBuff { get; private set; }

        public virtual bool IsCompleted { get; protected set; }

        public abstract void Tick(float deltaTime);

        public virtual BaseBuff Initialize(Unit handler)
        {
            _handler = handler;
            
            _efficiency = 1;

            return this;
        }

        public virtual void ChangeEfficiency(float amount)
        {
            _efficiency += amount;

            if (_efficiency <= 0)
            {
                IsCompleted = true;
            }
        }

        public virtual void ChangeThreshold(float amount)
        {
            _threshold += amount;
        }

        public virtual void RemoveBuffEffect()
        {

        }

        protected BaseBuff(Unit handler)
        {
            _handler = handler;
        }
    }
}
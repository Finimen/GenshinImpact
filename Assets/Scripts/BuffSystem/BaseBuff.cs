using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.BuffSystem
{
    public abstract class BaseBuff : ScriptableObject
    {
        protected Unit _handler;

        public virtual bool IsCompleted { get; protected set; }
        
        public abstract void Tick(float deltaTime);

        public virtual BaseBuff Initialize(Unit handler)
        {
            _handler = handler;

            return this;
        }

        protected BaseBuff(Unit handler)
        {
            _handler = handler;
        }
    }
}
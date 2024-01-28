using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.BuffSystem
{
    [CreateAssetMenu(menuName = "Combat/Buffs/DamageDebuff")]
    public class DamageDebuff : BaseBuff
    {
        [SerializeField] private float _damagePerTick = 5;
        [SerializeField] private float _tickTime = 1;
        [SerializeField] private float _ticks = 10;

        private float _tickCounter;
        private float _currentTick;

        public DamageDebuff(Unit handler) : base(handler)
        {

        }

        public override void ChangeThreshold(float amount)
        {
            base.ChangeThreshold(amount);

            if(_damagePerTick <= _threshold)
            {
                IsCompleted = true;
            }
        }

        public override void Tick(float deltaTime)
        {
            _tickCounter += deltaTime;

            if (_tickCounter > _tickTime)
            {
                _handler.GetDamage((_damagePerTick - _threshold)* _efficiency, null);

                _tickCounter = 0;
                _currentTick++;
            }

            if(_currentTick > _ticks)
            {
                IsCompleted = true;
            }
        }
    }
}
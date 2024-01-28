using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.BuffSystem
{
    [CreateAssetMenu(menuName = "Combat/Buffs/RegenerateBuff")]
    public class RegenerateBuff : BaseBuff
    {
        [SerializeField] private float _healPerTick = 5;
        [SerializeField] private float _tickTime = 1;
        [SerializeField] private float _ticks = 10;

        private float _tickCounter;
        private float _currentTick;

        public RegenerateBuff(Unit handler) : base(handler)
        {

        }

        public override void ChangeThreshold(float amount)
        {
            base.ChangeThreshold(amount);

            if (_healPerTick <= _threshold)
            {
                IsCompleted = true;
            }
        }

        public override void Tick(float deltaTime)
        {
            _tickCounter += deltaTime;

            if (_tickCounter > _tickTime)
            {
                _handler.Regenerate(_healPerTick);

                _tickCounter = 0;
                _currentTick++;
            }

            if (_currentTick > _ticks)
            {
                IsCompleted = true;
            }
        }
    }
}
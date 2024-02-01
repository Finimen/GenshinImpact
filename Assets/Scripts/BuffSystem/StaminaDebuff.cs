using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.BuffSystem
{
    [CreateAssetMenu(menuName = "Combat/Buffs/StaminaDebuff")]
    public class StaminaDebuff : BaseBuff
    {
        [SerializeField] private float _staminaPerTick = 5f;
        [SerializeField] private float _tickTime = 1f;
        [SerializeField] private float _ticks = 10;

        private float _tickCounter;
        private float _currentTick;

        public StaminaDebuff(Unit handler) : base(handler)
        {

        }

        public override void Tick(float deltaTime)
        {
            _tickCounter += deltaTime;

            if (_tickCounter > _tickTime)
            {
                var value = _staminaPerTick * _handler.StaminaFactor;

                if (value > 0)
                {
                    _handler.IncreaseStamina(value);
                }
                else if (_handler.Stamina + value > 0)
                {
                    _handler.DecreaseStamina(-value);
                }
            }

            if (_currentTick > _ticks)
            {
                IsCompleted = true;
            }
        }
    }
}
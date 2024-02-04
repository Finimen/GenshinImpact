using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.BuffSystem
{
    [CreateAssetMenu(menuName = "Combat/Buffs/SpeedDebuff")]
    public class SpeedDebuff : BaseBuff
    {
        [SerializeField] private float _speedFactor = .25f;
        [SerializeField] private float _activeTime = 10;

        private float _tickCounter;
        private bool _isSlowed;

        private bool _effectRemoved;

        public SpeedDebuff(Unit handler) : base(handler)
        {

        }

        public override void Tick(float deltaTime)
        {
            if(!_isSlowed)
            {
                _handler.ChangeSpeedFactor(_speedFactor * _efficiency);

                _isSlowed = true;
            }

            _tickCounter += deltaTime;

            if(_tickCounter > _activeTime)
            {
                RemoveBuffEffect();

                IsCompleted = true;
            }
        }

        public override void RemoveBuffEffect()
        {
            if (!_effectRemoved)
            {
                _handler.ChangeSpeedFactor(-_speedFactor * _efficiency);

                _effectRemoved = true;
            }
        }
    }
}
using System;

namespace Assets.Scripts.UnitSystem
{
    public interface IStaminaHandler
    {
        public float Stamina { get; }

        public void DecreaseStamina(float amount);
        public void IncreaseStamina(float amount);
    }
}
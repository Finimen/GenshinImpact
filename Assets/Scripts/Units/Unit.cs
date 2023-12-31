using Assets.Scripts.DamageableSystem;
using System;
using System.Data;
using UnityEngine;

namespace Assets.Scripts.UnitSystem
{
    public class Unit : DamageableObject
    {
        public event Action<float> OnStaminaDecreased;
        public event Action<float> OnStaminaIncreased;
        public event Action<float> OnStaminaChanged;

        [Space(25)]
        [SerializeField] private float _stamina = 100;

        private float _movingSpeed;

        public float MaxStamina { get; private set; }
        public float MovingSpeed { get; private set; }

        public float Stamina => _stamina;

        public bool IsGetting { get; protected set; }
        public bool IsShooting { get; private set; }

        protected override void Awake()
        {
            base.Awake();

            MaxStamina = Stamina;
        }

        public void DecreaseStamina(float amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException(amount.ToString());
            }

            _stamina -= amount;

            OnStaminaDecreased?.Invoke(_stamina);
            OnStaminaChanged?.Invoke(_stamina);
        }

        public void IncreaseStamina(float amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException(amount.ToString());
            }

            _stamina += amount;

            OnStaminaIncreased?.Invoke(_stamina);
            OnStaminaChanged?.Invoke(_stamina);
        }
    }
}
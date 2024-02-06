using System;
using UnityEngine;

namespace Assets.Scripts.DamageableSystem
{
    public class DamageableObject : MonoBehaviour
    {
        public virtual event Action<float> OnHealthChanged;
        public virtual event Action<float> OnDamaged;

        public virtual event Action OnDestroyed;

        [SerializeField] private bool _invulnerability;

        [Space(25)]
        [SerializeField] private float _health = 100;
        [SerializeField] private Team _team;

        private float _maxHealth;

        public Team Team => _team;

        public float Health => _health;

        public float MaxHealth => _maxHealth == 0? _health : _maxHealth;

        public virtual float GetDamage(float amount, DamageType damageType)
        {
            if (_invulnerability)
            {
                return 0;
            }

            _health -= amount;

            OnHealthChanged?.Invoke(amount);
            OnDamaged?.Invoke(amount);

            if (_health <= 0)
            {
                OnDestroyed?.Invoke();

                DestroyObject();
            }

            return amount;
        }

        public virtual void Regenerate(float amount)
        {
            _health += amount;

            OnHealthChanged?.Invoke(_health);
        }

        protected virtual void DestroyObject()
        {
            Destroy(gameObject);
        }

        public void SetInvulnerability(bool value)
        {
            _invulnerability = value;
        }

        public void IncreaseMaxHealth(float amount)
        {
            _maxHealth += amount;

            Regenerate(amount);
        }

        protected virtual void Awake()
        {
            _maxHealth = _health;
        }
    }
}
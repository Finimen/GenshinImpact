using System;
using UnityEngine;

namespace Assets.Scripts.DamageableSystem
{
    [DisallowMultipleComponent]
    public class DamageableObject : MonoBehaviour
    {
        public virtual event Action<float> OnHealthChanged;
        public virtual event Action<float> OnDamaged;

        public virtual event Action OnDestroyed;

        public event Action OnMedicBagUsed;

        [SerializeField] private bool _invulnerability;
        [SerializeField] private bool _onlyHeavyDamage;

        [Space(25)]
        [SerializeField] private float _health = 100;

        private float _maxHealth;

        public float Health => _health;

        public float MaxHealth => _maxHealth == 0? _health : _maxHealth;

        public virtual void GetDamage(float amount, bool heavyDamage = false)
        {
            if (_invulnerability)
            {
                return;
            }

            if (_onlyHeavyDamage && !heavyDamage)
            {
                return;
            }

            _health -= amount;

            OnHealthChanged?.Invoke(_health);
            OnDamaged?.Invoke(_health);

            if (_health <= 0)
            {
                OnDestroyed?.Invoke();

                DestroyObject();
            }
        }

        public virtual void Regenerate(float amount)
        {
            _health += amount;

            OnHealthChanged?.Invoke(_health);

            if(amount > 25)
            {
                OnMedicBagUsed?.Invoke();
            }
        }

        protected virtual void DestroyObject()
        {
            Destroy(gameObject);
        }

        public void SetInvulnerability(bool value)
        {
            _invulnerability = value;
        }

        protected virtual void Awake()
        {
            _maxHealth = _health;
        }
    }
}
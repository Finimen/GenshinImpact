using Assets.Scripts.DamageableSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.CombatSystem
{
    public class BaseAttackPart : MonoBehaviour
    {
        [SerializeField] protected DamageType _damageType;

        [SerializeField] protected int _staminaPrice = 100;

        [SerializeField] protected float _reloadTime = 3;   
        [SerializeField] protected float _lifeTime = 10;

        [Space(25)]
        [SerializeField] private float _minDamageMultiplier = .75f;
        [SerializeField] private float _maxDamageMultiplier = 1.25f;

        [Inject] protected DiContainer _container;

        public float StaminaPrice => _staminaPrice;
        public float ReloadTime => _reloadTime;

        protected float _getDamageMultiplier => Random.Range(_minDamageMultiplier, _maxDamageMultiplier);

        protected virtual void Awake()
        {
            Destroy(gameObject, _lifeTime);
        }
    }
}
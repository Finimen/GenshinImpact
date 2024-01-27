using Assets.Scripts.CombatSystem;
using Assets.Scripts.DamageableSystem;
using Assets.Scripts.Units;
using System;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.UnitSystem
{
    public class Unit : DamageableObject, IStaminaHandler
    {
        [Serializable]
        private struct AttackSpawnPoint
        {
            public AttackSpawnType Type;
            public Transform Point;
        }

        public event Action OnAttackStarted;
        public event Action OnAttackCompleted;

        public event Action<float> OnStaminaDecreased;
        public event Action<float> OnStaminaIncreased;
        public event Action<float> OnStaminaChanged;

        [Space(25)]
        [SerializeField] private float _stamina = 100;
        [SerializeField] private bool _infinityStamina;

        [Space(25)]
        [SerializeField] private AttackSpawnPoint[] _spawnPoints;

        private Coroutine _attackCoroutine;

        private Vector3 _lastPosition;

        public float MaxStamina { get; private set; }
        public float MovingSpeed { get; private set; }

        public float Stamina => _stamina;

        public bool IsGetting { get; protected set; }
        public AttackState AttackingState { get; private set; }

        public void DecreaseStamina(float amount)
        {
            if (amount < 0 || _stamina - amount < 0)
            {
                throw new ArgumentException(amount.ToString());
            }

            if (_infinityStamina)
            {
                return;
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

        public void StartAttack(float time, AttackState state = AttackState.Default)
        {
            AttackingState = state;

            if (_attackCoroutine != null)
            {
                StopCoroutine(_attackCoroutine);
            }

            _attackCoroutine = StartCoroutine(StopAttack(time));
        }

        public void IncreaseMaxStamina(float amount)
        {
            MaxStamina += amount;

            IncreaseStamina(amount);
        }

        public Transform GetSpawnPoint(AttackSpawnType type)
        {
            foreach (var spawnPoint in _spawnPoints)
            {
                if (spawnPoint.Type == type)
                {
                    return spawnPoint.Point;
                }
            }

            throw new NullReferenceException(type.ToString());
        }

        private IEnumerator StopAttack(float delay)
        {
            OnAttackStarted?.Invoke();

            yield return new WaitForSeconds(delay);

            AttackingState = AttackState.None;

            OnAttackCompleted?.Invoke();
        }

        protected override void Awake()
        {
            base.Awake();

            MaxStamina = Stamina;
        }

        private void FixedUpdate()
        {
            MovingSpeed = (transform.position - _lastPosition).magnitude;

            _lastPosition = transform.position;
        }
    }
}
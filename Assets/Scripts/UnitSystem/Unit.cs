using Assets.Scripts.BuffSystem;
using Assets.Scripts.CombatSystem;
using Assets.Scripts.DamageableSystem;
using Assets.Scripts.ImmunitySystem;
using Assets.Scripts.UnitSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UnitSystem
{
    public class Unit : DamageableObject, IStaminaHandler, IBuffable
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

        [SerializeField] private Team _team;

        [Space(25)]
        [SerializeField] private float _stamina = 100;
        [SerializeField] private bool _infinityStamina;

        [Space(25)]
        [SerializeField] private AttackSpawnPoint[] _spawnPoints;

        [Space(25)]
        [SerializeField] private List<BaseBuff> _buffs = new List<BaseBuff>();
        [SerializeField] private List<BaseBuffImmunity> _immunities = new List<BaseBuffImmunity>();
        [SerializeField] private List<DamageImmunity> _damageImmunities = new List<DamageImmunity>();

        private Coroutine _attackCoroutine;

        private Vector3 _lastPosition;

        public float SpeedFactor { get; private set; } = 1;
        public float StaminaFactor { get; private set; } = 1;

        public float MaxStamina { get; private set; }
        public float MovingSpeed { get; private set; }

        public float Stamina => _stamina;
        public bool IsGetting { get; protected set; }

        public Team Team => _team;

        public AttackState AttackingState { get; private set; }

        public void ChangeSpeedFactor(float amount)
        {
            SpeedFactor = Math.Clamp(SpeedFactor + amount, 0, float.MaxValue);
        }

        public void ChangeStaminaFactor(float amount)
        {
            StaminaFactor = Math.Clamp(SpeedFactor + amount, 0, float.MaxValue);
        }

        public void SetInfinityStamina(bool isInfinity)
        {
            _infinityStamina = isInfinity;
        }

        public void AddBuff(BaseBuff buff)
        {
            if(buff.OnlyOneBuff != null && _buffs.Contains(buff.OnlyOneBuff))
            {
                return;
            }

            foreach(var immunity in _immunities)
            {
                if(immunity.DamageType == buff.DamageType)
                {
                    immunity.Use(buff);
                }
            }

            if (!buff.IsCompleted)
            {
                _buffs.Add(buff);
            }
        }

        public void RemoveBuff(BaseBuff buff)
        {
            buff.RemoveBuffEffect();

            _buffs.Remove(buff);
        }

        public void DecreaseStamina(float amount)
        {
            if (_infinityStamina)
            {
                return;
            }

            if (amount < 0 || _stamina - amount < 0)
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

            _stamina = Mathf.Clamp(_stamina + amount, 0, MaxStamina);

            OnStaminaIncreased?.Invoke(_stamina);
            OnStaminaChanged?.Invoke(_stamina);
        }

        public override float GetDamage(float amount, DamageType damageType)
        {
            if (damageType != null)
            {
                foreach (var immunity in _damageImmunities)
                {
                    if (damageType == immunity.DamageType)
                    {
                        amount = immunity.Use(amount);
                    }
                }
            }

            if (amount > 0)
            {
                base.GetDamage(amount, damageType);
            }

            return amount;
        }

        public void StartAttack(float time, AttackState state = AttackState.Attack1)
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

        private void UpdateBuffs(float deltaTime)
        {
            for(int i = 0; i < _buffs.Count; i++)
            {
                if (_buffs[i].IsCompleted)
                {
                    _buffs.Remove(_buffs[i]);
                }
                else
                {
                    _buffs[i].Tick(deltaTime);
                }
            }
        }

        protected override void Awake()
        {
            base.Awake();

            SpeedFactor = 1;

            StaminaFactor = 1;

            MaxStamina = Stamina;
        }

        private void FixedUpdate()
        {
            MovingSpeed = (transform.position - _lastPosition).magnitude;

            _lastPosition = transform.position;

            UpdateBuffs(Time.fixedDeltaTime);
        }

        private void OnEnable()
        {
            Level.Units.Add(this);
        }

        private void OnDisable()
        {
            Level.Units.Remove(this);
        }
    }
}
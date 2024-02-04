using Assets.Scripts.DamageableSystem;
using Assets.Scripts.UI;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBall : AttackWithTarget, ITargetable
    {
        [Space(25)]
        [SerializeField] private SplashDamageText _textTemplate;

        [Space(25)]
        [SerializeField] protected float _speed = 15;
        [SerializeField] protected float _damage = 10;

        private Vector3 _direction;

        protected virtual void Start()
        {
            if(TargetPoint == Vector3.zero)
            {
                TargetPoint = transform.position - Vector3.up;
            }
            _direction = (transform.position - TargetPoint).normalized;
        }

        protected virtual void Update()
        {
            Move();
        }

        public void SetParameters(DamageAndSpeedLevel level)
        {
            _damage = level.Damage;
            _speed = level.Speed;
        }

        public override string ToString()
        {
            return $"Damage: {_damage}\n" +
                $"Stamina: {_staminaPrice}\n" +
                $"Reloading: 0.75s";
        }

        protected void SpawnDamageText(int damage, DamageableObject damageTarget)
        {
            var newText = _container.InstantiatePrefab(_textTemplate, transform.position, Quaternion.identity, null)
            .GetComponent<SplashDamageText>();

            newText.Initialize(damageTarget);

            newText.SetText(damage);
        }

        protected virtual void Move()
        {
            transform.position -= _direction * _speed * Time.deltaTime;
        }

        protected virtual void OnCollisionDetected(Collider other)
        {
            if(other.GetComponent<BaseAttackPart>() != null)
            {
                return;
            }

            if (other.GetComponentInParent<DamageableObject>() != null)
            {
                var damage = (int)(_damage * _getDamageMultiplier);

                var enemy = other.GetComponentInParent<DamageableObject>();
                var damageReceived = (int)enemy.GetDamage(damage, _damageType);

                SpawnDamageText(damageReceived, enemy);
            }

            Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.isTrigger)
            {
                OnCollisionDetected(other);
            }
        }
    }
}
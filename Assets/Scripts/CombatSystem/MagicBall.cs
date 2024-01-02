using Assets.Scripts.DamageableSystem;
using Assets.Scripts.UI;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBall : BaseAttackPart
    {
        [Space(25)]
        [SerializeField] private SplashDamageText _textTemplate;

        [Space(25)]
        [SerializeField] private float _speed = 15;
        [SerializeField] private int _damage = 10;

        [SerializeField] protected float _staminaPrice = 5;

        private Vector3 _direction;

        public Vector3 TargetPoint { get; set; }

        public float StaminaPrice => _staminaPrice;

        protected virtual void Start()
        {
            _direction = (transform.position - TargetPoint).normalized;
        }

        protected virtual void Update()
        {
            Move();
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

            if (other.GetComponent<DamageableObject>() != null)
            {
                var damage = (int)(_damage * _getDamageMultiplier);

                var enemy = other.GetComponent<DamageableObject>();
                enemy.GetDamage(damage, false);

                SpawnDamageText(damage, enemy);
            }

            Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            OnCollisionDetected(other);
        }
    }
}
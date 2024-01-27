using Assets.Scripts.DamageableSystem;
using Assets.Scripts.UI;
using UnityEngine;
using static Assets.Scripts.ImprovementSystem.RiftOfDarknessImprovement;

namespace Assets.Scripts.CombatSystem
{
    public class RiftOfDarkness : BaseAttackPart
    {
        [Space(25)]
        [SerializeField] private SplashDamageText _textTemplate;

        [Space(25)]
        [SerializeField] private float _speed = 15;
        [SerializeField] private float _damage = 10;

        private Vector3 _direction;

        public Vector3 TargetPoint { get; set; }

        public void SetParameters(DamageAndSpeedLevel level)
        {
            _damage = level.Damage;
            _speed = level.Speed;
        }

        protected void SpawnDamageText(int damage, DamageableObject damageTarget)
        {
            var newText = _container.InstantiatePrefab(_textTemplate, transform.position, Quaternion.identity, null)
            .GetComponent<SplashDamageText>();

            newText.Initialize(damageTarget);

            newText.SetText(damage);
        }

        protected virtual void MoveAndRotate()
        {
            transform.position -= _direction * _speed * Time.deltaTime;
            transform.LookAt(transform.position + _direction);
        }

        protected virtual void OnCollisionDetected(Collider other)
        {
            if (other.GetComponentInParent<DamageableObject>() != null)
            {
                var damage = (int)(_damage * _getDamageMultiplier);

                var enemy = other.GetComponentInParent<DamageableObject>();
                enemy.GetDamage(damage, false);

                SpawnDamageText(damage, enemy);
            }
        }

        protected virtual void Start()
        {
            _direction = (transform.position - TargetPoint).normalized;
        }

        protected virtual void Update()
        {
            MoveAndRotate();
        }

        private void OnTriggerEnter(Collider other)
        {
            OnCollisionDetected(other);
        }
    }
}
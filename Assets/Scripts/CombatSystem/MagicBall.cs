using Assets.Scripts.DamageableSystem;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBall : AttackPart
    {
        [Space(25)]
        [SerializeField] private float _speed = 15;
        [SerializeField] private float _damage = 10;

        [SerializeField] protected float _staminaPrice = 5;

        public Vector3 TargetPoint { get; set; }

        public float StaminaPrice => _staminaPrice;

        protected virtual void Update()
        {
            Move();
        }

        protected virtual void Move()
        {
            transform.position -= (transform.position - TargetPoint).normalized * _speed * Time.deltaTime;
        }

        protected virtual void OnCollisionDetected(Collider other)
        {
            if(other.GetComponent<AttackPart>() != null)
            {
                return;
            }

            if (other.GetComponent<DamageableObject>() != null)
            {
                other.GetComponent<DamageableObject>().GetDamage(_damage, false);
            }

            Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            OnCollisionDetected(other);
        }
    }
}
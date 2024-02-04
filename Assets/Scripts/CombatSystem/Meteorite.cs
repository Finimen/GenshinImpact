using Assets.Scripts.DamageableSystem;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class Meteorite : AppearingMagicBall
    {
        [SerializeField] protected float _destroyDelay;

        protected override void OnCollisionDetected(Collider other)
        {
            if (other.GetComponent<BaseAttackPart>() != null)
            {
                return;
            }

            if (other.GetComponentInParent<DamageableObject>() != null)
            {
                var damage = (int)(_damage * _getDamageMultiplier);

                var enemy = other.GetComponentInParent<DamageableObject>();
                enemy.GetDamage(damage, _damageType);

                SpawnDamageText(damage, enemy);
            }

            Destroy(gameObject, _destroyDelay);
        }
    }
}
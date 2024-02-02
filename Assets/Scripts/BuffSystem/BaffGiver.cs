using Assets.Scripts.CombatSystem;
using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.BuffSystem
{
    public class BuffGiver : MonoBehaviour
    {
        [SerializeField] protected BaseBuff[] _buffTemplates = new BaseBuff[0];

        [SerializeField] protected bool _destroyOnGiven = true;

        protected virtual void OnCollisionDetected(Collider other)
        {
            if (other.GetComponent<BaseAttackPart>() != null)
            {
                return;
            }

            if (other.GetComponentInParent<Unit>() != null)
            {
                var unit = other.GetComponentInParent<Unit>();

                foreach (var buff in _buffTemplates)
                {
                    unit.AddBuff(Instantiate(buff).Initialize(unit));
                }
            }

            if (_destroyOnGiven)
            {
                Destroy(gameObject);
            }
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
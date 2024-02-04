using Assets.Scripts.DamageableSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class DamageEveryFrameZone : MonoBehaviour
    {
        [SerializeField] private int _damagePerTick = 5;
        [SerializeField] private float _tickTime = 1;

        [SerializeField] private DamageType _damageType;

        private float _tickCounter;

        private List<DamageableObject> _damageableObjects = new List<DamageableObject>();

        [field: SerializeField] public bool DamageEnabled { get; set; } = true;

        private void Update()
        {
            _tickCounter += Time.deltaTime;

            if(_tickCounter > _tickTime)
            {
                _tickCounter = 0;

                foreach(var damageable in  _damageableObjects)
                {
                    damageable.GetDamage(_damagePerTick, _damageType);
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (DamageEnabled && other.GetComponentInParent<DamageableObject>() != null)
            {
                var damageable = other.GetComponentInParent<DamageableObject>();

                damageable.OnDestroyed += () => _damageableObjects.Remove(damageable);

                _damageableObjects.Add(damageable);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<DamageableObject>() != null)
            {
                _damageableObjects.Remove(other.GetComponentInParent<DamageableObject>());
            }
        }
    }
}
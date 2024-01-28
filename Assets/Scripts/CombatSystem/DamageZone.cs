using Assets.Scripts.DamageableSystem;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class DamageZone : MonoBehaviour
    {
        [SerializeField] private int _damage = 50;
        
        [SerializeField] private DamageType _damageType;

        [field:SerializeField] public bool DamageEnabled { get; set; } = true;

        private void OnTriggerEnter(Collider other)
        {
            if(DamageEnabled && other.GetComponentInParent<DamageableObject>() != null)
            {
                other.GetComponentInParent<DamageableObject>().GetDamage(_damage, _damageType);
            }
        }
    }
}
using Assets.Scripts.CharacterMovementSystem;
using Assets.Scripts.DamageableSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.DebugSystem
{
    public class DamageableParticles : MonoBehaviour
    {
        [SerializeField] private DamageableObject _target;

        [SerializeField] private int _damagePerHit;

        private ParticleSystem _system;

        private List<ParticleSystem.Particle> _enter = new List<ParticleSystem.Particle>();

        private void Start()
        {
            _system = GetComponent<ParticleSystem>();

            if(_target == null)
            {
                Debug.Log("UnsafeCode");

                _target = FindObjectOfType<PlayerCharacterInput>().GetComponent<DamageableObject>();
                _system.trigger.AddCollider(_target.GetComponentInChildren<Collider>());
            }
        }

        private void OnParticleTrigger()
        {
            int numEnter = _system.GetTriggerParticles(ParticleSystemTriggerEventType.Enter, _enter);
            
            if(numEnter > 0)
            {
                _target.GetDamage(_damagePerHit * numEnter);
            }
        }
    }
}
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
        }

        private void OnParticleTrigger()
        {
            int numEnter = _system.GetTriggerParticles(ParticleSystemTriggerEventType.Enter, _enter);
            
            if(numEnter > 0)
            {
                Debug.Log("Damage");

                _target.GetDamage(_damagePerHit * numEnter);
            }
        }
    }
}
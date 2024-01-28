using Assets.Scripts.DamageableSystem;
using Assets.Scripts.UnitSystem;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.DebugSystem
{
    public class DamageableParticles : MonoBehaviour
    {
        [SerializeField] private DamageType _damageType;

        [SerializeField] private int _damagePerHit;

        [Inject] private PlayerUnit _player;

        private ParticleSystem _system;

        private List<ParticleSystem.Particle> _enter = new List<ParticleSystem.Particle>();

        private void OnParticleTrigger()
        {
            int numEnter = _system.GetTriggerParticles(ParticleSystemTriggerEventType.Enter, _enter);

            if (numEnter > 0)
            {
                _player.GetDamage(_damagePerHit * numEnter, _damageType);
            }
        }

        private void Start()
        {
            _system = GetComponent<ParticleSystem>();

            _system.trigger.AddCollider(_player.Collider);
        }
    }
}
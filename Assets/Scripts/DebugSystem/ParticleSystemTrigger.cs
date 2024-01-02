using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.DebugSystem
{
    public class ParticleSystemTrigger : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _system;

        private List<ParticleSystem.Particle> _enter = new List<ParticleSystem.Particle>();

        private void OnParticleTrigger()
        {
            int numEnter = _system.GetTriggerParticles(ParticleSystemTriggerEventType.Enter, _enter);

            if (numEnter > 0)
            {
                Debug.Log("Collide");
            }
        }
    }
}
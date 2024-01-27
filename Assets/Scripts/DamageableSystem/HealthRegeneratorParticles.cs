using UnityEngine;

namespace Assets.Scripts.DamageableSystem
{
    public class HealthRegeneratorParticles : MonoBehaviour
    {
        [SerializeField] private HealthRegenerator _healthRegenerator;

        [SerializeField] private ParticleSystem[] _particles;

        private void EnableParticles()
        {
            foreach (var particle in _particles)
            {
                particle.enableEmission = true;
            }
        }

        private void DisableParticles()
        {
            foreach (var particle in _particles)
            {
                particle.enableEmission = false;
            }
        }

        private void OnEnable()
        {
            _healthRegenerator.OnRegenerationStarted += EnableParticles;
            _healthRegenerator.OnRegenerationCompleted += DisableParticles;

            DisableParticles();
        }

        private void OnDisable()
        {
            _healthRegenerator.OnRegenerationStarted -= EnableParticles;
            _healthRegenerator.OnRegenerationCompleted -= DisableParticles;
        }
    }
}
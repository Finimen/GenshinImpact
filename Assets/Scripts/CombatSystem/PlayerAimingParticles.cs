using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class PlayerAimingParticles : MonoBehaviour
    {
        [SerializeField] private ParticleSystem[] _particles;

        [SerializeField] private BaseAttackWithTargetPlayerInput[] _attack;

        private void Update()
        {
            bool isAiming = false;

            foreach (var attack in _attack)
            {
                if (attack.IsAiming)
                {
                    isAiming = true;
                }
            }

            foreach (var particle in _particles)
            {
                particle.enableEmission = isAiming;
            }
        }
    }
}
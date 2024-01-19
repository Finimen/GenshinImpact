using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class UnitAttackingParticles : MonoBehaviour
    {
        [SerializeField] private ParticleSystem[] _particles;

        [SerializeField] private Unit _unit;

        private void Update()
        {
            foreach (var particle in _particles)
            {
                particle.enableEmission = _unit.AttackingState != AttackState.None;
            }
        }
    }
}
using Assets.Scripts.Environment;
using UnityEngine;

namespace Assets.Scripts.InteractiveSystem
{
    [RequireComponent(typeof(Chest))]
    public class ChestParticles : MonoBehaviour
    {
        [SerializeField] private ParticleSystem[] _particles;

        private void Start()
        {
            GetComponent<Chest>().OnOpened += DisableParticles;
        }

        private void DisableParticles()
        {
            if(GetComponent<ParticlesLOD>() != null)
            {
                Destroy(GetComponent<ParticlesLOD>());
            }

            foreach (var particle in _particles)
            {
                particle.enableEmission = false;
            }
        }
    }
}
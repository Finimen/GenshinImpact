using System.Collections;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Environment
{
    public class ParticlesLOD : MonoBehaviour
    {
        [SerializeField] private float _renderDistance = 75;

        [SerializeField] private float _tickTime = .5f;

        [Inject] private Camera _playerCamera;

        private ParticleSystem[] _particles;

        private IEnumerator Start()
        {
            _particles = GetComponentsInChildren<ParticleSystem>();

            var timer = new WaitForSeconds(_tickTime);

            while (true)
            {
                if (Vector3.Distance(_playerCamera.transform.position, transform.position) < _renderDistance)
                {
                    foreach(var particle in _particles)
                    {
                        particle.enableEmission = true;
                    }
                }
                else
                {
                    foreach (var particle in _particles)
                    {
                        particle.enableEmission = false;
                    }
                }

                yield return timer;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;

            Gizmos.DrawWireSphere(transform.position, _renderDistance);
        }
    }
}
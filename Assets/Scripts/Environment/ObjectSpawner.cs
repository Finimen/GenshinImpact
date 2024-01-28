using System.Collections;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Environment
{
    public class ObjectSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject _template;

        [Space(25)]
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private Transform _parent;

        [Space(25)]
        [SerializeField] private float _startDelay = 1;
        [SerializeField] private int _loopCount = -1;
        [SerializeField] private float _loopDelay = 5;

        [Inject] private DiContainer _container;

        private int _currentLoop;

        private void Reset()
        {
            _spawnPoint = transform;
            _parent = transform;
        }

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(_startDelay);

            if (_loopCount == -1)
            {
                _currentLoop = _loopCount - 1;
            }

            while (_currentLoop < _loopCount)
            {
                _container.InstantiatePrefab(_template, _spawnPoint.position, _spawnPoint.rotation, _parent);

                if (_loopCount != -1)
                {
                    _currentLoop++;
                }

                yield return new WaitForSeconds(_loopDelay);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;

            Gizmos.DrawSphere(transform.position, .5f);

            Gizmos.DrawWireSphere(transform.position, 3f);
        }
    }
}
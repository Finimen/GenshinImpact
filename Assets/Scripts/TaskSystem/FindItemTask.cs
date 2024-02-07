using Assets.Scripts.InteractiveSystem;
using Assets.Scripts.UnitSpawnSystem;
using Assets.Scripts.UnitSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.TaskSystem
{
    public class FindItemTask : BaseTask
    {
        [Space(25)]
        [SerializeField] private Transform _deliveryPoint;
        [SerializeField] private float _minDistance;

        [Space(25)]
        [SerializeField] private ScriptedItem _template;
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private Transform _parent;

        [Space(25)]
        [SerializeField] private ScriptedSpawnSystem[] _enemiesSpawns;

        [Inject] private PlayerUnit _player;
        [Inject] private DiContainer _container;

        private ScriptedItem _current;

        private bool _isCollected;

        public override void Initialize()
        {
            _current = _container.InstantiatePrefab(_template, _spawnPoint.position, Quaternion.identity, _parent)
                .GetComponent<ScriptedItem>();

            _current.OnCollected += Complete;
        }

        public override void Tick()
        {
            if (_isCollected && Vector3.Distance(_deliveryPoint.position, _player.transform.position) < _minDistance)
            {
                IsCompleted = true;
            }
        }

        private void Complete()
        {
            _current.OnCollected -= Complete;

            _isCollected = true;
        }
    }
}
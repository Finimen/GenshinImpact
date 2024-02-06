using Assets.Scripts.AISystem;
using Assets.Scripts.AISystem.WaypointSystem;
using Assets.Scripts.UnitSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UnitSpawnSystem
{
    public class ScriptedSpawnSystem : BaseSpawnSystem
    {
        [Serializable]
        private class UnitSpawnData
        {
            public Unit Template;
            public SpawnPoint SpawnPoint;
            public Waypoint[] Waypoints = new Waypoint[0];
        }

        public event Action OnUnitDestroyed;
        public event Action OnEveryUnitDestroyed;

        [Space(25)]
        [SerializeField] private UnitSpawnData[] _unitSpawnData;

        [SerializeField] private float _spawnDistance = 50;
        [SerializeField] private bool _spawnEnabled;

        [Space(25)]
        [SerializeField] private List<Unit> _spawnedUnits = new List<Unit>();

        public override Unit[] CurrentUnits => _spawnedUnits.ToArray();

        public void SetSpawnEnabled(bool spawnEnable)
        {
            _spawnEnabled = spawnEnable;
        }

        public override void Tick()
        {
            var distance = Vector3.Distance(transform.position, _player.transform.position);

            if (_spawnEnabled && distance < _spawnDistance && _spawnedUnits.Count == 0)
            {
                SpawnUnits();
            }
            else if (!_spawnEnabled && _spawnedUnits.Count > 0)
            {
                var minDistance = float.MaxValue;

                foreach(var unit in _spawnedUnits)
                {
                    var currentDistance = Vector3.Distance(unit.transform.position, _player.transform.position);

                    if (currentDistance < minDistance)
                    {
                        minDistance = currentDistance;
                    }
                }

                if(minDistance > _spawnDistance * 1.1f)
                {
                    DestroyUnits();
                }
            }
        }

        private void SpawnUnits()
        {
            _spawnEnabled = false;

            for (int i = 0; i < _unitSpawnData.Length; i++)
            {
                var newUnit = _container.InstantiatePrefab(_unitSpawnData[i].Template, 
                    _unitSpawnData[i].SpawnPoint.Position, Quaternion.identity, _parent).GetComponent<Unit>();

                newUnit.OnDestroyed += () => 
                {
                    _spawnedUnits.Remove(newUnit);

                    OnUnitDestroyed?.Invoke();

                    if (_spawnedUnits.Count == 0)
                    {
                        OnEveryUnitDestroyed?.Invoke();
                    }
                };

                if (_unitSpawnData[i].Waypoints.Length > 0)
                {
                    newUnit.GetComponent<IWaypointsHandler>().SetWaypoints(_unitSpawnData[i].Waypoints);
                }

                _spawnedUnits.Add(newUnit);
            }
        }

        private void DestroyUnits()
        {
            _spawnEnabled = true;

            foreach (var unit in _spawnedUnits)
            {
                Destroy(unit.gameObject);
            }

            _spawnedUnits.Clear();
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;

            Gizmos.DrawSphere(transform.position, .5f);

            Gizmos.DrawWireSphere(transform.position, _spawnDistance);
        }
    }
}
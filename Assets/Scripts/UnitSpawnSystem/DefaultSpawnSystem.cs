using Assets.Scripts.Settings;
using Assets.Scripts.UnitSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UnitSpawnSystem
{
    public class DefaultSpawnSystem : BaseSpawnSystem
    {
        [Serializable]
        private class UnitTemplate
        {
            public float SpawnChance;
            
            public Unit Template;
        }

        [Space(25)]
        [SerializeField] private UnitTemplate[] _templates;
        [SerializeField] private SpawnPoint[] _spawnPoints;

        [SerializeField] private bool _useRayCast = true;

        [SerializeField] private int _maxCount = 10;
        [SerializeField] private int _minDistanceForSpawn = 15;
        [SerializeField] private int _activateDistance = 25;

        [SerializeField] private RaycastSettings _settings;

        private List<Unit> _spawnedUnits = new List<Unit>();

        public override Unit[] CurrentUnits => _spawnedUnits.ToArray();

        public override void Tick()
        {
            if(Vector3.Distance(_player.transform.position, transform.position) < _activateDistance && _spawnedUnits.Count < _maxCount)
            {
                SpawnUnit();
            }
        }

        private void SpawnUnit()
        {
            var chanceSum = 0f;

            foreach(var template in _templates)
            {
                chanceSum += template.SpawnChance;
            }

            var currentChance = UnityEngine.Random.Range(0, chanceSum);
            var chanceCounter = 0f;

            foreach (var template in _templates)
            {
                chanceCounter += template.SpawnChance;

                if (currentChance < chanceCounter)
                {
                    var newUnit = _container.InstantiatePrefab(template.Template, 
                        GetRandomSpawnPoint(), Quaternion.identity, _parent).GetComponent<Unit>();
                    
                    _spawnedUnits.Add(newUnit);

                    newUnit.OnDestroyed += () => _spawnedUnits.Remove(newUnit);

                    break;
                }
            }
        }

        private Vector3 GetRandomSpawnPoint()
        {
            var availablePoints = FindAvailableSpawnPoints();

            var point = availablePoints[UnityEngine.Random.Range(0, availablePoints.Length)];

            return point;
        }

        private Vector3[] FindAvailableSpawnPoints()
        {
            var spawnPoints = new List<Vector3>();

            foreach(var spawnPoint in _spawnPoints)
            {
                var disanceCoindition = Vector3.Distance(_player.transform.position, spawnPoint.Position) > _minDistanceForSpawn;

                var rayCastCondition = !_useRayCast || (Physics.Raycast(spawnPoint.Position, spawnPoint.Position - _player.transform.position,
                    out var hit, _settings.Distance, _settings.LayerMask, _settings.TriggerInteraction)
                    && hit.collider.GetComponentInParent<Unit>() != _player);

                if (disanceCoindition && rayCastCondition)
                {
                    spawnPoints.Add(spawnPoint.Position + spawnPoint.GetRandomness());
                }
            }

            return spawnPoints.ToArray();
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;

            Gizmos.DrawSphere(transform.position, .5f);

            Gizmos.DrawWireSphere(transform.position, _activateDistance);
        }
    }
}
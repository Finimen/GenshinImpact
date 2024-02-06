using UnityEngine;

namespace Assets.Scripts.UnitSpawnSystem
{
    public class SpawnSystemsUpdater : MonoBehaviour
    {
        [SerializeField] private BaseSpawnSystem[] _spawnSystems = new BaseSpawnSystem[0];

        private void Start()
        {
            _spawnSystems = FindObjectsOfType<BaseSpawnSystem>(true);

            foreach (var spawnSystem in _spawnSystems)
            {
                spawnSystem.Initialize();
            }
        }

        private void Update()
        {
            foreach (var spawnSystem in _spawnSystems)
            {
                if (spawnSystem.UpdateEnabled)
                {
                    spawnSystem.Tick();
                }
            }
        }
    }
}
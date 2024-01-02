using System.Collections;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBallRain : BaseAttackPart
    {
        [Space(25)]
        [SerializeField] private Vector3 _spawnOffset = Vector3.up;
        [SerializeField] private MagicBall _template;

        [Space(25)]
        [SerializeField] private int _ballsCount;
        [SerializeField] private float _maxRadius;
        [SerializeField, Min(.15f)] private float _maxSpawnTime;

        [SerializeField] protected float _staminaPrice = 25f;

        public float StaminaPrice => _staminaPrice;

        private void Start()
        {
            for (int i = 0; i < _ballsCount; i++)
            {
                StartCoroutine(SpawnBall());
            }
        }

        private IEnumerator SpawnBall()
        {
            yield return new WaitForSeconds(Random.Range(0, _maxSpawnTime));

            var spawnPoint = transform.position + _spawnOffset + new Vector3(
                Random.Range(-_maxRadius, _maxRadius), 0, Random.Range(-_maxRadius, _maxRadius));

            var newBall = _container.InstantiatePrefab(_template, spawnPoint, Quaternion.identity, null)
                .GetComponent<MagicBall>();

            newBall.TargetPoint = newBall.transform.position - Vector3.up * float.MaxValue;
        }
    }
}
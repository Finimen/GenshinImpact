using System.Collections;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBallCombo : BaseAttackPart
    {
        [SerializeField] private int _staminaPrice = 100;

        [Space(25)]
        [SerializeField] private float _randomOffset = 1;

        [Space(25)]
        [SerializeField] private MagicBall _template;

        [SerializeField] private Vector3 _maxSpawnOffset;

        [Space(25)]
        [SerializeField] private float _fadeInTime = 1;
        [SerializeField] private int _fadeInBalls = 10;

        [Space(25)]
        [SerializeField] private float _delay = 1;

        [Space(25)]
        [SerializeField] private float _fadedTime = 1;
        [SerializeField] private int _fadedBalls = 50;

        public Vector3 TargetPoint { get; set; }

        public float StaminaPrice => _staminaPrice;

        private IEnumerator Start()
        {
            for (int i = 0; i < _fadeInBalls; i++)
            {
                StartCoroutine(SpawnBall(Random.Range(0, _fadeInTime)));
            }

            yield return new WaitForSeconds(_delay);

            for (int i = 0; i < _fadedBalls; i++)
            {
                StartCoroutine(SpawnBall(Random.Range(0, _fadedTime)));
            }
        }

        private IEnumerator SpawnBall(float _delay)
        {
            yield return new WaitForSeconds(_delay);

            var spawnPoint = transform.position + new Vector3(Random.Range(-_maxSpawnOffset.x, _maxSpawnOffset.x),
                Random.Range(-_maxSpawnOffset.y, _maxSpawnOffset.y), Random.Range(-_maxSpawnOffset.z, _maxSpawnOffset.z));

            var newBall = _container.InstantiatePrefab(_template, spawnPoint, Quaternion.identity, null)
                .GetComponent<MagicBall>();

            newBall.TargetPoint = TargetPoint + new Vector3(Random.Range(-_randomOffset, _randomOffset),
                Random.Range(-_randomOffset, _randomOffset), Random.Range(-_randomOffset, _randomOffset));
        }
    }
}
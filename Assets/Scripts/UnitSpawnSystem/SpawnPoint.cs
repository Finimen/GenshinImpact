using UnityEngine;

namespace Assets.Scripts.UnitSpawnSystem
{
    public class SpawnPoint : MonoBehaviour
    {
        [SerializeField] private float _poisonRandomness = 1;

        public Vector3 Position => transform.position;

        public Vector3 GetRandomness()
        {
            return new Vector3(Random.Range(-_poisonRandomness, _poisonRandomness)
                , 0, Random.Range(-_poisonRandomness, _poisonRandomness));
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0, 0, 1, .5f);
            Gizmos.DrawWireSphere(transform.position, _poisonRandomness);

            Gizmos.color = new Color(0, 0, 1, .25f);
            Gizmos.DrawSphere(transform.position, .5f);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(transform.position, .5f);
        }
    }
}
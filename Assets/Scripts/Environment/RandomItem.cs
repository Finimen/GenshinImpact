using UnityEngine;

namespace Assets.Scripts.Environment
{
    public class RandomItem : MonoBehaviour
    {
        [SerializeField] private Transform[] _templates;

        private void Awake()
        {
            Instantiate(_templates[Random.Range(0, _templates.Length)], transform.position, transform.rotation, transform);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1, 0, 1, .5f);
            Gizmos.DrawSphere(transform.position, .25f);
        }
    }
}
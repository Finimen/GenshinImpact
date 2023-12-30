using UnityEngine;

namespace Assets.Scripts.DebugSystem
{
    public class Ball : MonoBehaviour
    {
        [SerializeField] private float _speed;

        public Vector3 TargetPoint { get; set; }

        private void Update()
        {
            transform.position -= (transform.position - TargetPoint).normalized * _speed * Time.deltaTime;
        }
    }
}
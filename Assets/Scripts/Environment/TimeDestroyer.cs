using UnityEngine;

namespace Assets.Scripts.Environment
{
    public class TimeDestroyer : MonoBehaviour
    {
        [SerializeField] private float _delay = 10;

        private void Start()
        {
            Destroy(gameObject, _delay);
        }
    }
}
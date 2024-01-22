using UnityEngine;

namespace Assets.Scripts.DebugSystem
{
    public class SpawnPosition : MonoBehaviour
    {
        private void Start()
        {
            Debug.Log($"SP {transform.position}");
        }
    }
}
using UnityEngine;

namespace Assets.Scripts.Environment
{
    public class LocalPositionFreezer : MonoBehaviour
    {
        private void Update()
        {
            transform.localPosition = Vector3.zero;
        }
    }
}
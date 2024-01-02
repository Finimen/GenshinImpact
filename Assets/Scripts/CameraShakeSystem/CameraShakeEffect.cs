using EZCameraShake;
using UnityEngine;

namespace Assets.Scripts.CameraSystem
{
    public class CameraShakeEffect : MonoBehaviour
    {
        [SerializeField] private float _magnitude;
        [SerializeField] private float _roughness;
        [SerializeField] private float _fadeInTime;
        [SerializeField] private float _fadeOutTime;

        [Space(25)]
        [SerializeField] private float _dependByDistance = 0;

        private void OnEnable()
        {
            var distance = Vector3.Distance(transform.position, CameraShaker.Instance.transform.position);

            distance = _dependByDistance == 0? 1 : distance * _dependByDistance;

            CameraShaker.Instance.ShakeOnce(_magnitude / distance, _roughness, _fadeInTime, _fadeOutTime);
        }
    }
}
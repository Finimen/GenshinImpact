using UnityEngine;

namespace Assets.Scripts.Environment
{
    public class DynamicSkybox : MonoBehaviour
    {
        [SerializeField] private float _rotationSpeed = 1.0f;

        private void Update()
        {
            RenderSettings.skybox.SetFloat("_Rotation", Time.time * _rotationSpeed);
        }
    }
}
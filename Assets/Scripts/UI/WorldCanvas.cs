using UnityEngine;

namespace Assets.Scripts.UI
{
    public class WorldCanvas : MonoBehaviour
    {
        [SerializeField] private bool _isMirrored;

        private Camera _mainCamera;

        private void Start()
        {
            _mainCamera = FindObjectOfType<Camera>();

            GetComponent<Canvas>().worldCamera = _mainCamera;
        }

        private void Update()
        {
            transform.LookAt(_mainCamera.transform.position);

            if(_isMirrored)
            {
                transform.Rotate(0, 180, 0);
            }
        }
    }
}
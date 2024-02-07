using UnityEngine;
using Zenject;

namespace Assets.Scripts.UI
{
    public class WorldCanvas : MonoBehaviour
    {
        [SerializeField] private bool _isMirrored;

        [Inject] private Camera _mainCamera;

        private void Start()
        {
            if(GetComponent<Camera>() != null)
            {
                GetComponent<Canvas>().worldCamera = _mainCamera;
            }
        }

        private void Update()
        {
            if(_mainCamera == null)
            {
                throw new System.NullReferenceException();
            }

            transform.LookAt(_mainCamera.transform.position);

            if (_isMirrored)
            {
                transform.Rotate(0, 180, 0);
            }
        }
    }
}
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Environment
{
    public class VirtualCursorController : MonoBehaviour
    {
        [SerializeField] private KeyCode _changeActive;

        [SerializeField] private bool _disableOnStart;

        [SerializeField] private Transform _cursor;
        
        [SerializeField] private float _sensitivity;

        private MainInput _input;

        private Vector3 _defaultPosition;

        public Vector3 Position => _cursor.position;

        private void OnEnable()
        {
            _defaultPosition = new Vector3(Screen.width, Screen.height, 0) / 2;

            _input = new MainInput();
            _input.Enable();

            if (_disableOnStart)
            {
                Disable();
            }
        }

        private void OnDisable()
        {
            if (_cursor != null)
            {
                Disable();
            }
        }

        private void Update()
        {
            _cursor.transform.position += new Vector3(_input.Gameplay.MouseHorizontal.ReadValue<float>(),
                _input.Gameplay.MouseVertical.ReadValue<float>(), 0) * _sensitivity;

            if (Input.GetKeyDown(_changeActive))
            {
                var enabled = !Cursor.visible;

                if (enabled)
                {
                    Enable();
                }
                else
                {
                    Disable();
                }
            }
        }

        public void Enable()
        {
            _cursor.gameObject.SetActive(true);
         
            _cursor.transform.position = _defaultPosition;
        }

        public void Disable()
        {
            _cursor.gameObject.SetActive(false);
        }
    }
}
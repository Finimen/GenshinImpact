using UnityEngine;

namespace Assets.Scripts.Environment
{
    public class CursorController : MonoBehaviour
    {
        [SerializeField] private KeyCode _changeActive;

        [SerializeField] private bool _disableOnStart;

        private void Start()
        {
            if (!_disableOnStart)
            {
                return;
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (Input.GetKeyDown(_changeActive))
            {
                var enabled = !Cursor.visible;

                if(enabled)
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
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        public void Disable()
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}
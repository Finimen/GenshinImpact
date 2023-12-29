using UnityEngine;

namespace Assets.Scripts.Environment
{
    public class TimeSpeedChanger : MonoBehaviour
    {
        [SerializeField] private float _slowedSpeed;

        private bool _isSlowed;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.CapsLock))
            {
                _isSlowed = !_isSlowed;

                Time.timeScale = _isSlowed? _slowedSpeed : 1;
            }
        }
    }
}
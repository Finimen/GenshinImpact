using UnityEngine;

namespace Assets.Scripts.DebugSystem
{
    public class VurtialTarget : MonoBehaviour
    {
        [SerializeField] private Transform _virtualCursor;
        [SerializeField] private float _sensivity;

        private MainInput _input;

        private void Start ()
        {
            _input = new MainInput();
            _input.Enable();
        }

        private void Update()
        {
            _virtualCursor.transform.position += new Vector3(_input.Gameplay.MouseHorizontal.ReadValue<float>(),
                _input.Gameplay.MouseVertical.ReadValue<float>(), 0) * _sensivity;
        }
    }
}
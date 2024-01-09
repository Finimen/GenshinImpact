using UnityEngine;

namespace Assets.Scripts.DebugSystem
{
    public class NewMouse : MonoBehaviour
    {
        [SerializeField] private MainInput _mainInput;

        [SerializeField] private float _summ;
        [SerializeField] private float _current;

        private void Start ()
        {
            _mainInput = new MainInput();
            _mainInput.Enable();
        }

        private void Update()
        {
            _current = _mainInput.Gameplay.MouseHorizontal.ReadValue<float>();

            _summ += _current;
        }
    }
}
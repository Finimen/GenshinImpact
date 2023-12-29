using UnityEngine;

namespace Assets.Scripts.CharacterMovementSystem
{
    [RequireComponent(typeof(CharacterMover))]
    public class PlayerCharacterInput : MonoBehaviour
    {
        [SerializeField] private float _sensitivity = .1f;

        private CharacterMover _mover;

        private void Start ()
        {
            _mover = GetComponent<CharacterMover>();
        }

        private void Update()
        {
            _mover.MoveInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

            ReadRotateInput();
        }

        private void ReadRotateInput()
        {
            var delta = Input.GetAxis("Mouse X") * _sensitivity;

            _mover.RotateInput = delta;
        }
    }
}
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class TeleportAbility : BaseAttackController
    {
        [SerializeField] private int _staminaPrice = 100;

        [SerializeField] private float _teleportDistance = 10;

        private MainInput _mainInput;

        public override bool UseAvailable => base.UseAvailable && _handler.Stamina >= _staminaPrice;

        protected override void CreateAttack()
        {
            throw new System.NotImplementedException();
        }

        private void Teleport(Vector3 direction)
        {
            _handler.DecreaseStamina(_staminaPrice);

            transform.position += direction * _teleportDistance + Vector3.up / 2;

            _reloadCoroutine = StartCoroutine(Reload(3));
        }

        private void Update()
        {
            if(_handler.Stamina < _staminaPrice || _reloadCoroutine != null)
            {
                return;
            }

            if(_mainInput.Gameplay.Attack4.IsPressed())
            {
                if (Input.GetKey(KeyCode.W))
                {
                    Teleport(transform.forward);
                }
                else if (Input.GetKey(KeyCode.S))
                {
                    Teleport(-transform.forward);
                }
                if (Input.GetKey(KeyCode.D))
                {
                    Teleport(transform.right);
                }
                else if (Input.GetKey(KeyCode.A))
                {
                    Teleport(-transform.right);
                }
            }
        }

        private void OnEnable()
        {
            _mainInput = new MainInput();
            _mainInput.Enable();
        }

        private void OnDisable()
        {
            _mainInput.Disable();
        }
    }
}
using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class TeleportAbility : BaseAttackController
    {
        [SerializeField] private int _staminaPrice = 100;

        [SerializeField] private float _teleportDistance = 10;

        [Space(25)]
        [SerializeField] private Unit _handler;

        private MainInput _mainInput;

        public override bool UseAvailable => base.UseAvailable && _handler.Stamina >= _staminaPrice;

        private void Update()
        {
            if(_handler.Stamina < _staminaPrice || _reloadCoroutine != null)
            {
                return;
            }

            if(_mainInput.Gameplay.Ability.IsPressed())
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

        protected override void CreateAttack()
        {
            throw new System.NotImplementedException();
        }

        private void Teleport(Vector3 direction)
        {
            _handler.DecreaseStamina(_staminaPrice);

            transform.position += direction * _teleportDistance + Vector3.up / 2;

            _reloadCoroutine = StartCoroutine(Reload());
        }

        private void Start()
        {
            _mainInput = new MainInput();
            _mainInput.Enable();
        }
    }
}
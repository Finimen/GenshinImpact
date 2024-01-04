using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class MagicBallPlayerInput : BaseAttackPlayerInput
    {
        [SerializeField] private KeyCode _useKey = KeyCode.Mouse0;

        [SerializeField] private MagicBallController _attackController;

        private void Update()
        {
            if (!_attackController.UseAvailable)
            {
                return;
            }

            if (Input.GetKeyDown(_useKey))
            {
                StartAiming();
            }

            if (Input.GetKeyUp(_useKey))
            {
                StopAiming();

                _attackController.SetTargetPoint(_targetPoint);

                _attackController.Attack();
            }
        }
    }
}
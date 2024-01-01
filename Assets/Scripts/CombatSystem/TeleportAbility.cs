using Assets.Scripts.UnitSystem;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class TeleportAbility : MonoBehaviour
    {
        [SerializeField] private int _staminaPrice = 100;

        [SerializeField] private float _teleportDistance = 10;
        [SerializeField] private float _reloadTime = 5;

        [Space(25)]
        [SerializeField] private Unit _handler;

        private Coroutine _reloadCoroutine;

        private void Update()
        {
            if(_handler.Stamina < _staminaPrice || _reloadCoroutine != null)
            {
                return;
            }

            if(Input.GetKey(KeyCode.LeftShift))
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

        private void Teleport(Vector3 direction)
        {
            _handler.DecreaseStamina(_staminaPrice);

            transform.position += direction * _teleportDistance + Vector3.up / 2;

            _reloadCoroutine = StartCoroutine(Reload());
        }

        private IEnumerator Reload()
        {
            yield return new WaitForSeconds(_reloadTime);

            _reloadCoroutine = null;
        }
    }
}
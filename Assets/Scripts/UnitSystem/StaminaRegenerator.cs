using System.Collections;
using UnityEngine;

namespace Assets.Scripts.UnitSystem
{
    [RequireComponent(typeof(Unit))]
    public class StaminaRegenerator : MonoBehaviour
    {
        [SerializeField] private float _delay = 1;
        [SerializeField] private float _staminaPerFrame = 1f;

        private Unit _unit;

        private Coroutine _regeneration;

        private void OnEnable()
        {
            _unit = GetComponent<Unit>();
            _unit.OnStaminaDecreased += StartRegeneration;
        }

        private void StartRegeneration(float stamina)
        {
            if(_regeneration != null)
            {
                StopCoroutine(_regeneration);
            }

            _regeneration = StartCoroutine(Regeneration());
        }

        private IEnumerator Regeneration()
        {
            yield return new WaitForSeconds(_delay);

            while(_unit.Stamina < _unit.MaxStamina)
            {
                _unit.IncreaseStamina(_staminaPerFrame * _unit.StaminaFactor * Time.deltaTime);

                yield return null;
            }
        }
    }
}
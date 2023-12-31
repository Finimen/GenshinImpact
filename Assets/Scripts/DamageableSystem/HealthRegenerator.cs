using System.Collections;
using UnityEngine;

namespace Assets.Scripts.DamageableSystem
{
    [RequireComponent(typeof(DamageableObject))]
    public class HealthRegenerator : MonoBehaviour
    {
        [SerializeField] private float _delay = 1;
        [SerializeField] private float _healthPerFrame = 1f;

        private DamageableObject _damageableObject;

        private Coroutine _regeneration;

        private void OnEnable()
        {
            _damageableObject = GetComponent<DamageableObject>();
            _damageableObject.OnDamaged += StartRegeneration;
        }

        private void StartRegeneration(float health)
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

            while(_damageableObject.Health < _damageableObject.MaxHealth)
            {
                _damageableObject.Regenerate(_healthPerFrame * Time.deltaTime);

                yield return null;
            }
        }
    }
}
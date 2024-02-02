using UnityEngine;

namespace Assets.Scripts.DamageableSystem
{
    public class DamageableObjectAudio : MonoBehaviour
    {
        [SerializeField] private DamageableObject _damageableObject;

        [SerializeField] private Transform _parent;

        [SerializeField] private float _minDamage = 15;
        
        [SerializeField] private float _minPitch = 1;
        [SerializeField] private float _maxPitch = 1;

        [Space(25)]
        [SerializeField] private AudioSource[] _damageTemplates;

        private void Start()
        {
            _damageableObject.OnDamaged += PlayClip;
        }

        private void PlayClip(float amount)
        {
            if(amount > _minDamage)
            {
                Instantiate(_damageTemplates[Random.Range(0, _damageTemplates.Length)], transform.position, transform.rotation, _parent)
                    .pitch = Random.Range(_minPitch, _maxPitch);
            }
        }
    }
}
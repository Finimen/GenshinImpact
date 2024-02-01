using Assets.Scripts.Settings;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.DamageableSystem
{
    [RequireComponent(typeof(DamageableObject))]
    public class DamageableObjectParticles : MonoBehaviour
    {
        [SerializeField] private GameObject _template;

        [Inject] private SceneParentsSettings _parentsSettings;

        private void SpawnParticles(float health)
        {
            Instantiate(_template, transform.position, transform.rotation, _parentsSettings.ParticlesParent);
        }

        private void OnEnable()
        {
            GetComponent<DamageableObject>().OnDamaged += SpawnParticles;
        }

        private void OnDisable()
        {
            GetComponent<DamageableObject>().OnDamaged -= SpawnParticles;
        }
    }
}
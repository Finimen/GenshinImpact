using Assets.Scripts.CombatSystem;
using UnityEngine;

namespace Assets.Scripts.Environment
{
    public class RandomWeapon : MonoBehaviour
    {
        [SerializeField, Range(0, 1)] private float _chanceSpawn = .5f;

        [SerializeField] private Transform[] _templates;

        [SerializeField] private MeleeController[] _meleeControllers;

        private void Awake()
        {
            if (_chanceSpawn > Random.Range(0f, 1f))
            {
                var newItem = Instantiate(_templates[Random.Range(0, _templates.Length)], transform.position, transform.rotation);
                newItem.transform.parent = transform;

                var itemDamages = newItem.GetComponents<DamageZone>();

                foreach(var melee in _meleeControllers)
                {
                    melee.SetDamageZones(itemDamages);
                }
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1, 0, 1, .5f);
            Gizmos.DrawSphere(transform.position, .25f);
        }
    }
}
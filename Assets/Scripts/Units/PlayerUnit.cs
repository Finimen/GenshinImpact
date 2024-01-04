using UnityEngine;

namespace Assets.Scripts.UnitSystem
{
    public class PlayerUnit : Unit
    {
        [Space(25)]
        [SerializeField] private Transform _spawnPoint;

        public Collider Collider {get;private set;}

        protected override void Awake()
        {
            base.Awake();

            Collider = GetComponentInChildren<Collider>();
        }

        protected override void DestroyObject()
        {
            Regenerate(MaxHealth);

            transform.position = _spawnPoint.position;
        }
    }
}
using UnityEngine;

namespace Assets.Scripts.UnitSystem
{
    public class PlayerUnit : Unit
    {
        public Collider Collider {get;private set;}

        protected override void Awake()
        {
            base.Awake();

            Collider = GetComponentInChildren<Collider>();
        }
    }
}
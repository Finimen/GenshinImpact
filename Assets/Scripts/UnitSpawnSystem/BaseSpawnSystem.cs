using Assets.Scripts.UnitSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.UnitSpawnSystem
{
    public abstract class BaseSpawnSystem : MonoBehaviour
    {
        [SerializeField] protected Transform _parent;

        [Inject] protected PlayerUnit _player;
        [Inject] protected DiContainer _container;
       
        [field: SerializeField] public bool UpdateEnabled { get; set; }

        public abstract Unit[] CurrentUnits { get; }

        public virtual void Initialize()
        {

        }

        public virtual void Tick()
        {

        }

        public void SetUpdateEnabled(bool updateEnable)
        {
            UpdateEnabled = updateEnable;
        }
    }
}
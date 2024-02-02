using Assets.Scripts.UnitSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.UnitSpawnSystem
{
    public abstract class BaseSpawnSystem : MonoBehaviour
    {
        [Inject] protected PlayerUnit _player;
        [Inject] protected DiContainer _container;

        public virtual void Initialize()
        {

        }

        public virtual void Tick()
        {

        }
    }
}
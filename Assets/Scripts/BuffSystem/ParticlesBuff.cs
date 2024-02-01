using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.BuffSystem
{
    [CreateAssetMenu(menuName = "Combat/Buffs/ParticlesBuff")]
    public class ParticlesBuff : BaseBuff
    {
        [SerializeField] private GameObject _particles;

        [SerializeField] private float _time;

        private GameObject _spawned;

        private float _counter;

        private bool _effectRemoved;

        public ParticlesBuff(Unit handler) : base(handler)
        {

        }

        public override void Tick(float deltaTime)
        {
            if(_spawned == null)
            {
                _spawned = Instantiate(_particles, _handler.transform.position, _handler.transform.rotation, _handler.transform);
            }

            _counter += deltaTime;

            if(_counter >= _time)
            {
                RemoveBuffEffect();

                IsCompleted = true;
            }
        }

        public override void RemoveBuffEffect()
        {
            if (!_effectRemoved)
            {
                Destroy(_spawned.gameObject);

                _effectRemoved = true;
            }
        }
    }
}
using Assets.Scripts.UnitSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Environment
{
    public class TerrainOptimizer : MonoBehaviour
    {
        [SerializeField] private Terrain _terrain;

        [Space(25)]
        [SerializeField] private float _detailDistance = 100;
        [SerializeField] private float _detailScale = 15;
        [SerializeField] private float _distanceDepend = 2;

        [Space(25)]
        [SerializeField] private float _currentValue;

        [Inject] private PlayerUnit _player;

        private void FixedUpdate()
        {
            var distance = Vector3.Distance(transform.position, _player.transform.position);

            if (distance > _detailDistance)
            {
                _currentValue = Mathf.Clamp((distance - _detailDistance) * _distanceDepend + _detailScale, _detailScale, 200);
            }
            else
            {
                _currentValue = _detailScale;
            }

            _terrain.heightmapPixelError = _currentValue;
        }
    }
}
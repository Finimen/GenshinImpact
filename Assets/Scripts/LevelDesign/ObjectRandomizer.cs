using Assets.Scripts.Settings;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.LevelDesign
{
    public class ObjectRandomizer : MonoBehaviour
    {
        [SerializeField] private bool _randomize;
        [SerializeField] private bool _replaceObject;

        [Space(25)]
        [SerializeField] private float _minHeight = .75f;
        [SerializeField] private float _maxHeight = 1.5f;

        [SerializeField] private float _minWidth = .75f;
        [SerializeField] private float _maxWidth = 1.25f;

        [Space(25)]
        [SerializeField] private float _minRotate = -2.5f;
        [SerializeField] private float _maxRotate = 2.5f;

        [Space(25)]
        [SerializeField, Range(0, 1)] private float _anotherObjectChance = .5f;
        [SerializeField] private ObjectRandomizer[] _anotherObjects;

        [Space(25)]
        [SerializeField] private bool _checkGround;
        [SerializeField] private RaycastSettings _settings;

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(.1f, .75f, .1f, .25f);
            Gizmos.DrawWireCube(transform.position + Vector3.up * 2, new Vector3(1, 3, 1));

            if (_randomize)
            {
                _randomize = false;

                Randomize();
            }

            if (_replaceObject)
            {
                _replaceObject = false;

                ReplaceTree();
            }

            if (_checkGround)
            {
                CheckGround();

                _checkGround = false;
            }
        }

        private void CheckGround()
        {
            if (Physics.Raycast(transform.position + Vector3.up * 5, -transform.up, out var hit,
                _settings.Distance, _settings.LayerMask, _settings.TriggerInteraction))
            {
                transform.position = hit.point;
            }
        }

        private void ReplaceTree()
        {
            Instantiate(_anotherObjects[Random.Range(0, _anotherObjects.Length)],
                    transform.position, transform.rotation);

            DestroyImmediate(gameObject);
        }

        private void Randomize()
        {
            transform.localScale = new Vector3(Random.Range(_minWidth, _maxWidth), Random.Range(_minHeight, _maxHeight),
                Random.Range(_minWidth, _maxWidth));

            transform.Rotate(Random.Range(_minRotate, _maxRotate), Random.Range(0, 360), Random.Range(_minRotate, _maxRotate));

            CheckGround();

            if (_anotherObjectChance > Random.Range(0f, 1f))
            {
                ReplaceTree();
            }
        }
    }
}
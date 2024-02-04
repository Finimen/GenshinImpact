using UnityEngine;
using System.Collections;
using System;

namespace Assets.Scripts.InventorySystem
{
    [RequireComponent(typeof(IInventory))]
    public class InventoryOpener : MonoBehaviour
    {
        public event Action OnInventoryOpened;

        [SerializeField] private float _delayTime = 1;
        [SerializeField] private float _openRadius = 3;

        [SerializeField] private InventoryOpenerUI _ui;

        private Coroutine lastRoutine;

        private IRenderer _current;

        private bool _isOpening;

        public float OpenRadius
        {
            get
            {
                return _openRadius;
            }
        }

        public void OpenInventory(Action onOpened = null)
        {
            if(!_isOpening)
            {
                lastRoutine = StartCoroutine(Open(onOpened));
            }
        }

        public void StopOpening()
        {
            if (lastRoutine != null)
            {
                StopCoroutine(lastRoutine);
            }

            _isOpening = false;
            _ui.SetProgress(0, 1);
        }

        private IEnumerator Open(Action onOpened = null)
        {
            _ui.SetProgress(1, _delayTime);

            _isOpening = true;

            yield return new WaitForSeconds(_delayTime);

            _current.Render();

            _isOpening = false;

            _ui.SetProgress(0, 1);

            OnInventoryOpened?.Invoke();

            onOpened();
        }

        private void Awake()
        {
            _current = GetComponent<IRenderer>();
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(transform.position, _openRadius);
        }
    }
}
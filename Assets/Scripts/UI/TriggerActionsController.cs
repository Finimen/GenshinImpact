using Assets.Scripts.UnitSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts.Environment
{
    public class TriggerActionsController : MonoBehaviour
    {
        [SerializeField] private bool _onlyPlayer;

        [SerializeField] private UnityEvent _onTriggerEnter;
        [SerializeField] private UnityEvent _onTriggerExit;

        private void OnTriggerEnter(Collider other)
        {
            if(_onlyPlayer && !other.GetComponentInParent<PlayerUnit>())
            {
                return;
            }   

            _onTriggerEnter.Invoke();
        }

        private void OnTriggerExit(Collider other)
        {
            if (_onlyPlayer && !other.GetComponentInParent<PlayerUnit>())
            {
                return;
            }

            _onTriggerExit.Invoke();
        }
    }
}
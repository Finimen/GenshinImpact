using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UnitSystem
{
    [RequireComponent(typeof(Unit))]
    public class UnitStaminaBarUI : MonoBehaviour
    {
        [SerializeField] private Image _amount;

        private Unit _handler;

        private void Start()
        {
            _handler = GetComponent<Unit>();
            _handler.OnStaminaChanged += UpdateBar;
        }

        private void UpdateBar(float amount)
        {
            _amount.fillAmount = amount / _handler.MaxStamina;
        }
    }
}
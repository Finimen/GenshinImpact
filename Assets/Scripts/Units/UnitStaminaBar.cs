using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UnitSystem
{
    public class UnitStaminaBarUI : MonoBehaviour
    {
        [SerializeField] private Unit _handler;

        [SerializeField] private Image _amount;

        private void OnEnable()
        {
            _handler.OnStaminaChanged += UpdateBar;
        }

        private void OnDisable()
        {
            _handler.OnStaminaChanged -= UpdateBar;
        }

        private void UpdateBar(float amount)
        {
            _amount.fillAmount = amount / _handler.MaxStamina;
        }
    }
}
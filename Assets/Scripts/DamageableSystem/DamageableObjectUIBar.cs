using Assets.Scripts.UI;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.DamageableSystem
{
    [RequireComponent(typeof(DamageableObject))]
    public class DamageableObjectUIBar : MonoBehaviour
    {
        [SerializeField] private bool _dontHide;
        [SerializeField] private float _duration = .25f;

        [Space(25)]
        [SerializeField] private Image _amount;
        [SerializeField] private Image _background;

        [Space(25)]
        [SerializeField] private Color _maxHealthColor;
        [SerializeField] private Color _minHealthColor;

        private Tween _tween1;
        private Tween _tween2;

        private DamageableObject _damageableObject;

        private float _maxHealth;

        private void Reset()
        {
            _maxHealthColor = Color.green;
            _minHealthColor = Color.red;
        }

        private void OnEnable()
        {
            _damageableObject = GetComponent<DamageableObject>();

            _damageableObject.OnHealthChanged += UpdateIU;
            _maxHealth = _damageableObject.Health;
            UpdateIU(_damageableObject.MaxHealth);
        }

        private void OnDisable()
        {
            _damageableObject.OnHealthChanged -= UpdateIU;

            _tween1?.Kill();
            _tween2?.Kill();
        }

        private void UpdateIU(float health)
        {
            float amountValue = health / _maxHealth;

            if (_dontHide)
            {
                _amount.DOFillAmount(amountValue, _duration / 2);
                _amount.DOColor(Color.Lerp(_minHealthColor, _maxHealthColor, amountValue), _duration / 2);
            }
            else
            {
                ShowAndHide(amountValue, _duration);
            }
        }

        private void ShowAndHide(float amount, float duration)
        {
            _tween1 = DOTween.Sequence()
                .SetLink(gameObject)
                .Append(_background.DOFade(1, duration))
                .AppendInterval(duration)
                .Append(_background.DOFade(0, duration));

            _tween2 = DOTween.Sequence()
                .SetLink(gameObject)
                .Append(_amount.DOFillAmount(amount, duration / 2))
                .Append(_amount.DOColor(Color.Lerp(_minHealthColor, _maxHealthColor, amount), duration / 2))
                .AppendInterval(duration)
                .Append(_amount.DOFade(0, duration));
        }
    }
}
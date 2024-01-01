using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.DamageableSystem
{
    [RequireComponent(typeof(DamageableObject))]
    public class DamageableObjectUIBarWithDifference : MonoBehaviour
    {
        [SerializeField] private bool _dontHide;
        [SerializeField] private float _duration = .25f;
        [SerializeField] private float _differenceShowedTime = .5f;

        [Space(25)]
        [SerializeField] private Image _amount;
        [SerializeField] private Image _background;
        [SerializeField] private Image _difference;

        [Space(25)]
        [SerializeField] private Color _maxHealthColor;
        [SerializeField] private Color _minHealthColor;

        private Tween _tweenBackground;
        private Tween _tweenAmount;
        private Tween _tweenDifference;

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

            _tweenBackground?.Kill();
            _tweenAmount?.Kill();
        }

        private void UpdateIU(float health)
        {
            float amountValue = health / _maxHealth;

            _tweenBackground?.Kill();
            _tweenDifference?.Kill();
            _tweenAmount?.Kill();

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
            _tweenBackground = DOTween.Sequence()
                .Append(_background.DOFade(1, duration))
                .AppendInterval(duration * 4)
                .Append(_background.DOFade(0, duration))
                .SetLink(gameObject);

            _tweenDifference = DOTween.Sequence()
                .AppendInterval(_differenceShowedTime)
                .Append(_difference.DOFade(1, duration))
                .Append(_difference.DOFillAmount(amount, duration / 2))
                .Append(_difference.DOFade(0, duration))
                .SetLink(gameObject);

            _tweenAmount = DOTween.Sequence()
                .Append(_amount.DOFillAmount(amount, duration / 2))
                .Append(_amount.DOColor(Color.Lerp(_minHealthColor, _maxHealthColor, amount), duration / 2))
                .AppendInterval(duration * 4)
                .Append(_amount.DOFade(0, duration))
                .SetLink(gameObject);
        }
    }
}
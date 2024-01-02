using Assets.Scripts.DamageableSystem;
using Assets.Scripts.UnitSystem;
using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts.UI
{
    [RequireComponent(typeof(TextMesh))]
    public class SplashDamageText : MonoBehaviour
    {
        [SerializeField] private TextMesh _text;

        [SerializeField] private float _radiusForAddition;

        [Space(25)]
        [SerializeField] private Ease _scaleEase;

        [SerializeField] private float _scalingTime = .25f;
        [SerializeField] private float _showedTime = 2;

        [SerializeField] private float _scaleMultiplier = 1.5f;

        private DamageableObject _damageTarget;
        private Tween _destroyTween;

        private Vector3 _defaultScale;

        private int _damage => Mathf.Abs(int.Parse(_text.text));

        public void Initialize(DamageableObject damageTarget)
        {
            _damageTarget = damageTarget;
        }

        public void SetText(int damage)
        {
            _text.text = (-damage).ToString();

            _destroyTween?.Kill();

            _destroyTween = DOTween.Sequence()
                .Append(transform.DOScale(_defaultScale * _scaleMultiplier, _scalingTime))
                .AppendInterval(_showedTime)
                .Append(transform.DOScale(Vector3.zero, _scalingTime))
                .AppendCallback(() => Destroy(gameObject));
        }

        private void Destroy()
        {
            _destroyTween?.Kill();

            Destroy(gameObject);
        }

        private void OnEnable()
        {
            Level.DamageTexts.Add(this);

            _defaultScale = transform.localScale;
        }

        private void OnDisable()
        {
            Level.DamageTexts.Remove(this);
        }

        private void Update()
        {
            for (int i = 0; i < Level.DamageTexts.Count; i++)
            {
                var otherText = Level.DamageTexts[i];

                if (otherText != this && _damageTarget == otherText._damageTarget && otherText._damage <= _damage)
                {
                    SetText(otherText._damage + _damage);

                    otherText.Destroy();
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(transform.position, _radiusForAddition);
        }
    }
}
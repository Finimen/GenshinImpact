using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class UIAnimator : MonoBehaviour
    {
        [SerializeField] private float _duration = .25f;
        [SerializeField] private Ease _ease = Ease.InOutSine;

        [SerializeField] private bool _active;
        [SerializeField] private bool _playOnAwake;

        private Tween _last;

        public float Duration => _duration;

        public void SetActive(bool active)
        {
            _active = active;

            UpdateScale();
        }

        private void UpdateScale()
        {
            _last?.Kill();

            _last = transform.DOScale(_active ? Vector3.one : Vector3.zero, _duration).SetEase(_ease);
        }

        private void OnEnable()
        {
            if (_playOnAwake)
            {
                SetActive(_active);
            }
        }
    }
}
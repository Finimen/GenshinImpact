using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts.Environment
{
    public class DoScaler : MonoBehaviour
    {
        [SerializeField] private Vector3 _size;

        [SerializeField] private float _duration;

        [SerializeField] private Ease _ease;

        [SerializeField] private bool _destroyOnPlayed;

        [SerializeField] private bool _playOnAwake = true;

        private Vector3 _lastScale = -Vector3.one;

        private Tween _tween;

        public void Stop()
        {
            _tween?.Kill();
        }

        public void SetDestroyOnPlayed(bool destroy)
        {
            _destroyOnPlayed = destroy;
        }

        public virtual void SetScale(Vector3 size)
        {
            if(size == _lastScale)
            {
                return;
            }

            _lastScale = size;

            _size = size;

            _tween = transform.DOScale(_size, _duration).SetEase(_ease);

            if (_destroyOnPlayed)
            {
                Destroy(gameObject, _duration + 1);
            }
        }

        private void OnEnable()
        {
            if (_playOnAwake)
            {
                SetScale(_size);
            }
        }

        private void OnDestroy()
        {
            _tween?.Kill();
        }
    }
}
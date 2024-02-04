using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.InventorySystem
{
    [RequireComponent(typeof(Image))]
    public class TrashBin : MonoBehaviour
    {
        [SerializeField] private Color _red = Color.red;

        [SerializeField] private float _duration = .25f;

        private Color _default;

        private Image _image;

        private void Start()
        {
            _image = GetComponent<Image>();

            _default = _image.color;
        }

        public void Animate()
        {
            DOTween.Sequence()
                .Append(_image.DOColor(_red, _duration))
                .AppendInterval(_duration)
                .Append(_image.DOColor(_default, _duration));
        }
    }
}
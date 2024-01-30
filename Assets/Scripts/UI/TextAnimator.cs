using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.UI
{
    [RequireComponent(typeof(TMP_Text))]
    public class TextAnimator : MonoBehaviour
    {
        [SerializeField] private float _duration = .5f;

        private TMP_Text _text;

        private void Awake()
        {
            _text = GetComponent<TMP_Text>();

            SetActive(false);
        }

        public void SetActive(bool active)
        {
            _text.DOFade(active? 1 : 0, _duration);
        }

        public void SetText(string text)
        {
            _text.text = text;
        }
    }
}
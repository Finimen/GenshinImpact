using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.DialogSystem
{
    public class ChoseOption : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private Image _icon;

        [SerializeField] private Button _button;

        private float _duration = 1;

        public void Initialize(float duration, string text, Action onChanged)
        {
            _text.text = text;
            _button.onClick.AddListener(() => onChanged.Invoke());

            _text.DOFade(1, _duration);
            _icon.DOFade(1, _duration);
        }

        public void Hide()
        {
            _button.interactable = false;

            _text.DOFade(0, _duration);
            _icon.DOFade(0, _duration);
            Destroy(gameObject, _duration);
        }
    }
}
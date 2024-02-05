using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.DialogSystem
{
    public class ChoseOption : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        [SerializeField] private Button _button;

        public void Initialize(string text, Action onChanged)
        {
            _text.text = text;
            _button.onClick.AddListener(() => onChanged.Invoke());
        }

        public void Hide()
        {
            _button.interactable = false;
            Destroy(gameObject, 1);
        }
    }
}
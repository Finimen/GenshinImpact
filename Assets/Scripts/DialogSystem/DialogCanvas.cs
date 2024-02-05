using Assets.Scripts.InteractiveSystem;
using DG.Tweening;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.DialogSystem
{
    public class DialogCanvas : MonoBehaviour
    {
        [SerializeField] private TMP_Text _phraseText;

        [SerializeField] private float _duration;

        [SerializeField] private ChoseOption _template;
        [SerializeField] private Transform _choseParent;

        private List<ChoseOption> _spawnedOptions = new List<ChoseOption>();

        private DialogHandler _currentHandler;

        public float Duration => _duration;

        public void SetCurrent(DialogHandler handler)
        {
            _currentHandler = handler;
        }

        public void RenderText(string text, float showedTime, Action onTextHidden = null)
        {
            CloseChose();

            _phraseText.text = text;

            DOTween.Sequence()
                .Append(_phraseText.DOFade(1, _duration))
                .AppendInterval(showedTime)
                .Append(_phraseText.DOFade(0, _duration))
                .AppendCallback(() => onTextHidden?.Invoke());
        }

        public void RenderChose(string[] optionTexts, Action[] optionActions)
        {
            CloseChose();
            ClosePhrase();

            for (int i = 0; i < optionTexts.Length; i++)
            {
                var index = i;

                var newOption = Instantiate(_template, _choseParent);

                newOption.Initialize(_duration, optionTexts[index], () =>
                {
                    optionActions[index]?.Invoke();
                    
                    foreach(var option in _spawnedOptions)
                    {
                        option.Hide();
                    }

                    _spawnedOptions.Clear();
                });

                _spawnedOptions.Add(newOption);
            }
        }

        public void RenderChoseWithTimer()
        {

        }

        public void CloseChose()
        {
            foreach (var option in _spawnedOptions)
            {
                option.Hide();
            }

            _spawnedOptions.Clear();
        }

        public void ClosePhrase()
        {
            _phraseText.DOFade(0, _duration);
        }

        public void CloseIfMyDialog(DialogHandler handler)
        {
            if(_currentHandler == handler)
            {
                CloseChose();
                ClosePhrase();
            }
        }
    }
}
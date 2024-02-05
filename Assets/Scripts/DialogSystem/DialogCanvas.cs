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

        [SerializeField] private float _textDuration;

        [SerializeField] private ChoseOption _template;
        [SerializeField] private Transform _choseParent;

        private List<ChoseOption> _spawnedOptions = new List<ChoseOption>();

        public void RenderText(string text, float showedTime, Action onTextHidden = null)
        {
            _phraseText.text = text;

            DOTween.Sequence()
                .Append(_phraseText.DOFade(1, _textDuration))
                .AppendInterval(showedTime)
                .Append(_phraseText.DOFade(0, _textDuration))
                .AppendCallback(() => onTextHidden?.Invoke());
        }

        public void RenderChose(string[] optionTexts, Action[] optionActions)
        {
            for (int i = 0; i < optionTexts.Length; i++)
            {
                var newOption = Instantiate(_template, _choseParent);

                newOption.Initialize(optionTexts[i], () =>
                {
                    Debug.Log($"I{i} L{optionActions.Length}");

                    optionActions[i]?.Invoke();
                    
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
    }
}
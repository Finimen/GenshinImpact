using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Assets.Scripts.ImprovementSystem.PlayerImprovementChanger;

namespace Assets.Scripts.ImprovementSystem
{
    public class ImprovementCell : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _name;

        [SerializeField] private Button _replace;

        private Action _lastReplaceAction;

        public void RenderInfo(Improvement improvement)
        {
            _replace.gameObject.SetActive(false);

            if(improvement != null)
            {
                SetTextAndName(improvement);
            }
        }

        public void RenderForReplace(Improvement improvement, Action replaceAction)
        {
            _replace.gameObject.SetActive(true);

            if(improvement != null)
            {
                SetTextAndName(improvement);

            }

            BindButtonAction(replaceAction);
        }

        private void SetTextAndName(Improvement improvement)
        {
            _icon.sprite = improvement.ImprovementData.Icon;
            _name.text = improvement.ImprovementData.Name;
        }

        private void BindButtonAction(Action replaceAction)
        {
            _lastReplaceAction = replaceAction;

            if (_lastReplaceAction != null)
            {
                _replace.onClick.RemoveListener(() => _lastReplaceAction.Invoke());
            }

            _replace.onClick.AddListener(() => replaceAction.Invoke());
        }
    }
}
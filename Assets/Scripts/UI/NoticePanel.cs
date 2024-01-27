using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class NoticePanel : UIAnimator
    {
        [SerializeField] private Button _completeButton;
        [SerializeField] private Button _cancelButton;

        [SerializeField] private TMP_Text _completeText;
        [SerializeField] private TMP_Text _cancelText;

        public void Render(Action completeAction, string completeName, Action cancelAction = null, string cancelName = "")
        {
            _completeButton.onClick.AddListener(() => completeAction.Invoke());
            _completeText.text = completeName;

            if(cancelAction != null)
            {
                _cancelButton.onClick.AddListener(() => cancelAction.Invoke());
                _cancelText.text = cancelName;
            }
        }
    }
}
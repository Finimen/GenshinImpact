using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class NoticePanel : UIAnimator
    {
        [Space(25)]
        [SerializeField] private Button _completeButton;
        [SerializeField] private Button _cancelButton;

        [SerializeField] private TMP_Text _completeText;
        [SerializeField] private TMP_Text _cancelText;
        
        [Space(25)]
        [SerializeField] private TMP_Text _header;
        [SerializeField] private TMP_Text _text;
        
        [SerializeField] private UIAnimator _lockImage;
        [SerializeField] private float _destroyDelay = 1f;

        [field: SerializeField] public bool CloseOnSelected { get; private set; }
        [field: SerializeField] public bool LockOtherUI { get; private set; }

        public NoticePanel SetCloseOnSelected(bool closeOnSelected)
        {
            CloseOnSelected = closeOnSelected;

            return this;
        }

        public NoticePanel SetLockOtherUI(bool lockOtherUI)
        {
            LockOtherUI = lockOtherUI;

            return this;
        }

        public NoticePanel SetHeader(string text) 
        {
            _header.text = text;

            return this;
        }

        public NoticePanel SetText(string text)
        {
            _text.text = text;

            return this;
        }

        public NoticePanel BindButtons(Action completeAction, string completeName, Action cancelAction = null, string cancelName = "")
        {
            _completeButton.onClick.AddListener(() =>
            {
                completeAction.Invoke();
                DisableButtons();
            });
            _completeText.text = completeName;

            if(cancelAction != null)
            {
                _cancelButton.onClick.AddListener(() =>
                {
                    cancelAction.Invoke();
                    DisableButtons();
                });
                _cancelText.text = cancelName;
            }

            return this;
        }

        private void DisableButtons()
        {
            _completeButton.interactable = false;
            _cancelButton.interactable = false;

            if (CloseOnSelected)
            {
                SetActive(false);

                Destroy(gameObject, _destroyDelay);
            }
        }

        public void Close()
        {
            DisableButtons();
        }

        private void Start()
        {
            if (LockOtherUI)
            {
                _lockImage.SetActive(true);
            }
        }
    }
}
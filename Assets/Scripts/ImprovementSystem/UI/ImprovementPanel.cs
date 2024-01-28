using Assets.Scripts.ExperienceSystem;
using Assets.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.ImprovementSystem
{
    public class ImprovementPanel : UIAnimator
    {
        [Space(25)]
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _parameters;

        [SerializeField] private Image _icon;

        [Space(25)]
        [SerializeField] private Button _selectOrBuyButton;
        [SerializeField] private TMP_Text _selectOrBuyText;
        [SerializeField] private Button _improveButton;

        [Space(25)]
        [SerializeField] private NoticePanel _template;
        [SerializeField] private Transform _parent;

        [Inject] private CurrentImprovementPanel _panel;
        [Inject] private PlayerExperienceHandler _experienceHandler;
        [Inject] private TextColorsSettings _colorSettings;

        private ImprovementData _current;

        public void Render(ImprovementData data, bool isSelected)
        {
            _current = data;

            _icon.sprite = _current.Icon;
            _name.text = _current.Name;

            _parameters.text = _current.GetParameters();

            _selectOrBuyButton.interactable = true;

            if (isSelected)
            {
                _selectOrBuyButton.interactable = false;
                _selectOrBuyText.text = "Selected";
            }
            else if (_current.State == ImprovementState.Purchased)
            {
                _selectOrBuyText.text = "Select";
            }
            else
            {
                _selectOrBuyText.text = "Buy";
            }
        }

        private void BindButtonActions()
        {
            _selectOrBuyButton.onClick.AddListener(SelectOrBuyImprovement);
            _improveButton.onClick.AddListener(ImproveCurrent);
        }

        private void SelectOrBuyImprovement()
        {
            if (_current.State == ImprovementState.Purchased)
            {
                _panel.SetActive(true);
                _panel.RenderForReplace(_current);
            }
            else
            {
                var noticePanel = Instantiate(_template, _parent);
                
                noticePanel
                    .SetHeader("Buy improvement")
                    .SetText($"You definitely want to spend {_current.ExperiencePointsPrice}" +
                    $" experience points?")
                    .BindButtons(() =>
                    {
                        if (_experienceHandler.ExperiencePoints >= _current.ExperiencePointsPrice)
                        {
                            _experienceHandler.ChangeExperiencePoints(-_current.ExperiencePointsPrice);

                            _current.Buy();

                            _selectOrBuyText.text = "Select";
                        }
                    }, "Yes", () => noticePanel.SetActive(false), "No")
                    .SetCloseOnSelected(true)
                    .SetLockOtherUI(true);
            }
        }

        private void ImproveCurrent()
        {
            var noticePanel = Instantiate(_template, _parent);

            noticePanel
                .SetHeader("Buy improvement")
                .SetText($"You definitely improve current improvement <color={_colorSettings.AttentionHex}>{_current.ExperiencePointsPrice}</color>" +
                $" experience points?")
                .BindButtons(() =>
                {
                    if (_experienceHandler.ExperiencePoints >= _current.AttackImprovement.IncreaseLevelPrice)
                    {
                        _current?.AttackImprovement.TryIncreaseLevel();
                        _experienceHandler.ChangeExperiencePoints(-_current.AttackImprovement.IncreaseLevelPrice);
                    }
                }, "Yes", () => noticePanel.SetActive(false), "No")
                .SetCloseOnSelected(true)
                .SetLockOtherUI(true);

            
        }

        private void Start()
        {
            BindButtonActions();
        }
    }
}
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

        [Inject] private CurrentImprovementPanel _panel;
        [Inject] private PlayerExperienceHandler _experienceHandler;
        [Inject] private PlayerImprovementChanger _changer;

        private ImprovementData _current;

        public void Render(ImprovementData data)
        {
            _current = data;

            _icon.sprite = _current.Icon;
            _name.text = _current.Name;

            _parameters.text = _current.GetParameters();

            _selectOrBuyButton.interactable = true;

            if (_changer.IsAlreadySelected(_current))
            {
                _selectOrBuyButton.interactable = false;
                _selectOrBuyText.text = "Selected";
            }
            else if (_current.IsPurchased)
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
            if (_current.IsPurchased)
            {
                _panel.SetActive(true);
                _panel.RenderForReplace(_current);
            }
            else if (_experienceHandler.ExperiencePoints >= _current.ExperiencePointsPrice)
            {
                _experienceHandler.ChangeExperiencePoints(-_current.ExperiencePointsPrice);

                _current.Buy();

                _selectOrBuyText.text = "Select";
            }
        }

        private void ImproveCurrent()
        {
            _current?.AttackImprovement.TryIncreaseLevel();
        }

        private void Start()
        {
            BindButtonActions();
        }
    }
}
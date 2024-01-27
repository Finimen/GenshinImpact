using Assets.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
        [SerializeField] private Button _improveButton;

        private ImprovementData _current;

        private CurrentImprovementPanel _panel;

        public void Render(ImprovementData data)
        {
            _current = data;

            _icon.sprite = _current.Icon;
            _name.text = _current.Name;

            _parameters.text = _current.GetParameters();

            BindButtonActions();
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
                _panel.RenderForReplace(_current);
            }
            else
            {

            }
        }

        private void ImproveCurrent()
        {
            _current?.AttackImprovement.TryIncreaseLevel();
        }

        private void Start()
        {
            _panel = FindObjectOfType<CurrentImprovementPanel>();
        }
    }
}
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.ExperienceSystem
{
    public class ExperienceHandlerUI : MonoBehaviour
    {
        [SerializeField] private PlayerExperienceHandler _handler;

        [Space(25)]
        [SerializeField] private TMP_Text _amountText;
        [SerializeField] private TMP_Text _levelText;
        
        [SerializeField] private Image _amountBar;

        [Space(25)]
        [SerializeField] private float _duration;
        [SerializeField] private Ease _ease;

        private void OnEnable()
        {
            _handler.OnExperienceUpdated += UpdateUI;

            UpdateUI();
        }

        private void OnDisable()
        {
            _handler.OnExperienceUpdated -= UpdateUI;
        }

        private void UpdateUI()
        {
            var progress = (float)_handler.TotalExperience / _handler.NextLevel.ExperienceRequirement;
            
            _amountBar.DOFillAmount(progress, _duration).SetEase(_ease);

            _amountText.text = $"{_handler.TotalExperience} / {_handler.NextLevel.ExperienceRequirement}";
            _levelText.text = $"Level {_handler.CurrentLevel}";
        }
    }
}
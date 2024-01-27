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

        private void UpdateUI(bool levelIncreased)
        {
            var progress = (float)_handler.TotalExperience / _handler.NextLevel.ExperienceRequirement;

            if (levelIncreased)
            {
                DOTween.Sequence()
                    .Append(_amountBar.DOFillAmount(1, _duration).SetEase(_ease))
                    .Append(_amountBar.DOFillAmount(0, _duration / 2).SetEase(_ease))
                    .Append(_amountBar.DOFillAmount(progress, _duration * 1.5f).SetEase(_ease));
            }
            else
            {
                _amountBar.DOFillAmount(progress, _duration).SetEase(_ease);
            }

            _amountText.text = $"{_handler.TotalExperience} / {_handler.NextLevel.ExperienceRequirement}";
            _levelText.text = $"Level {_handler.CurrentLevel}";
        }

        private void OnEnable()
        {
            _handler.OnExperienceUpdated += UpdateUI;

            UpdateUI(false);
        }

        private void OnDisable()
        {
            _handler.OnExperienceUpdated -= UpdateUI;
        }
    }
}
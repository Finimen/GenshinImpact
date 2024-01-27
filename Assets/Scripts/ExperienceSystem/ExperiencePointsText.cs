using TMPro;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ExperienceSystem
{
    [RequireComponent(typeof(TMP_Text))]
    public class ExperiencePointsText : MonoBehaviour
    {
        [Inject] private PlayerExperienceHandler _experienceHandler;

        private TMP_Text _text;

        private void UpdateText()
        {
            _text.text = $"Experience points: {_experienceHandler.ExperiencePoints}";
        }

        private void OnEnable()
        {
            _experienceHandler.OnExperiencePointsChanged += UpdateText;

            _text = GetComponent<TMP_Text>();

            UpdateText();
        }

        private void OnDisable()
        {
            _experienceHandler.OnExperiencePointsChanged -= UpdateText;
        }
    }
}
using Assets.Scripts.UI;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.ExperienceSystem.Upgrades
{
    public class UpgradesUI : MonoBehaviour
    {
        [SerializeField] private PlayerExperienceHandler _handler;

        [SerializeField] private UIAnimator _canvas;
        [SerializeField] private TMP_Text _rewards;

        private void Start()
        {
            _handler.OnExperienceLevelIncreased += UpdateUI;
        }

        private void UpdateUI(List<ExperienceLevel> completedLevels)
        {
            Debug.Log(completedLevels.Count);

            for (int i = 0; i < completedLevels.Count; i++)
            {
                var result = GetUpgradesText(completedLevels[i]);

                StartCoroutine(HideAndShowUI(_canvas.Duration * i * 4, result));
            }
        }

        private string GetUpgradesText(ExperienceLevel level)
        {
            var result = new StringBuilder("Upgrades:\n");
            result.AppendLine($"ExperiencePoints: +{level.ExperiencePoints}\n");

            foreach (var upgrade in level.Upgrades)
            {
                if(upgrade is HealthUpgrade)
                {
                    result.AppendLine($"Health: +{((HealthUpgrade)upgrade).Amount}\n");
                }
                else if (upgrade is StaminaUpgrade)
                {
                    result.AppendLine($"Stamina: +{((StaminaUpgrade)upgrade).Amount}\n");
                }
            }

            return result.ToString();
        }

        private IEnumerator HideAndShowUI(float delay, string rewards)
        {
            yield return new WaitForSeconds(delay);

            _rewards.text = rewards;

            _canvas.SetActive(true);

            yield return new WaitForSeconds(_canvas.Duration * 2);

            _canvas.SetActive(false);
        }
    }
}
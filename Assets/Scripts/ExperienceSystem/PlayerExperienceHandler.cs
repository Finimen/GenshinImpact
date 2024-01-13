using System;
using UnityEngine;

namespace Assets.Scripts.ExperienceSystem
{
    public class PlayerExperienceHandler : MonoBehaviour
    {
        public event Action OnExperienceUpdated;

        [SerializeField] private ExperienceLevel[] _levels;

        [Space(25)]
        [SerializeField] private int _currentLevel;
        [SerializeField] private int _totalExperience;

        public ExperienceLevel NextLevel => _levels[_currentLevel + 1];

        public int CurrentLevel => _currentLevel;
        public int TotalExperience => _totalExperience;

        public void GiveReward(int amount)
        {
            _totalExperience += amount;

            UpdateLevel();

            OnExperienceUpdated?.Invoke();
        }

        private void UpdateLevel()
        {
            for (int i = 0; i < _levels.Length; i++)
            {
                if (_totalExperience < _levels[i].ExperienceRequirement)
                {
                    _currentLevel = i - 1;
                    break;
                }
            }
        }
    }
}
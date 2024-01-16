using System;
using UnityEngine;

namespace Assets.Scripts.ExperienceSystem
{
    public class PlayerExperienceHandler : MonoBehaviour
    {
        public event Action<bool> OnExperienceUpdated;

        [SerializeField] private ExperienceLevel[] _levels;

        [Space(25)]
        [SerializeField] private int _currentLevel;
        [SerializeField] private int _totalExperience;
        [SerializeField] private int _experiencePoints;

        public ExperienceLevel NextLevel => _levels[_currentLevel + 1];

        public int CurrentLevel => _currentLevel;
        public int TotalExperience => _totalExperience;
        public int ExperiencePoints => _experiencePoints;

        public void GiveReward(int amount)
        {
            _totalExperience += amount;

            var levelIncreased = UpdateLevel();

            OnExperienceUpdated?.Invoke(levelIncreased);
        }

        private bool UpdateLevel()
        {
            var last = _currentLevel;

            for (int i = 0; i < _levels.Length; i++)
            {
                if (_totalExperience < _levels[i].ExperienceRequirement)
                {
                    _currentLevel = i - 1;
                    break;
                }
            }

            return last < _currentLevel;
        }
    }
}
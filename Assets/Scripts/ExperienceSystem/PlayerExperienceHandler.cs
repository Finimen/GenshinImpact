using Assets.Scripts.UnitSystem;
using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ExperienceSystem
{
    public class PlayerExperienceHandler : MonoBehaviour
    {
        public event Action OnExperiencePointsChanged;

        public event Action<bool> OnExperienceUpdated;
        public event Action<List<ExperienceLevel>> OnExperienceLevelIncreased;

        [SerializeField] private ExperienceLevel[] _levels;

        [Space(25)]
        [SerializeField] private int _currentLevel;
        [SerializeField] private int _totalExperience;
        [SerializeField] private int _experiencePoints;

        [Inject] private PlayerUnit _player;

        public ExperienceLevel NextLevel => _levels[_currentLevel + 1];

        private List<ExperienceLevel> _completedLevels = new List<ExperienceLevel>();
        [SerializeField] private List<ExperienceLevel> _alreadyCompletedLevels = new List<ExperienceLevel>();

        public int CurrentLevel => _currentLevel;
        public int TotalExperience => _totalExperience;
        public int ExperiencePoints => _experiencePoints;

        public void ChangeExperiencePoints(int amount)
        {
            _experiencePoints += amount;

            OnExperiencePointsChanged?.Invoke();
        }

        public void GiveReward(int amount)
        {
            _totalExperience += amount;

            var levelIncreased = UpdateLevel();

            if (levelIncreased)
            {
                GiveUpgrades();

                OnExperienceLevelIncreased?.Invoke(_completedLevels);
            }

            OnExperienceUpdated?.Invoke(levelIncreased);
        }

        private bool UpdateLevel()
        {
            _completedLevels.Clear();

            var last = _currentLevel;

            for (int i = 0; i < _levels.Length; i++)
            {
                if (_totalExperience < _levels[i].ExperienceRequirement)
                {
                    _currentLevel = i - 1;

                    break;
                }
                else if (i > _alreadyCompletedLevels.Count - 1)
                {
                    _experiencePoints += _levels[i].ExperiencePoints;

                    _completedLevels.Add(_levels[i]);
                    _alreadyCompletedLevels.Add(_levels[i]);
                    
                    OnExperiencePointsChanged?.Invoke();
                }
            }

            return last < _currentLevel;
        }

        private void GiveUpgrades()
        {
            foreach(var level in _completedLevels)
            {
                foreach(var upgrade in level.Upgrades)
                {
                    upgrade.Use(_player);
                }
            }
        }
    }
}
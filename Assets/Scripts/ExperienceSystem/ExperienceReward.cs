using UnityEngine;
using Zenject;

namespace Assets.Scripts.ExperienceSystem
{
    public class ExperienceReward : MonoBehaviour
    {
        [SerializeField] private int _amount = 100;

        [Inject] private PlayerExperienceHandler _handler;

        private void OnDestroy()
        {
            _handler.GiveReward(_amount);
        }
    }
}
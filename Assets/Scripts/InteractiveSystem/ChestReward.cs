using Assets.Scripts.ExperienceSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.InteractiveSystem
{
    [RequireComponent(typeof(Chest))]
    public class ChestReward : MonoBehaviour
    {
        [SerializeField] private int _amount = 100;

        [Inject] private PlayerExperienceHandler _handler;

        private void Start()
        {
            GetComponent<Chest>().OnOpened += GiveReward;
        }

        private void GiveReward()
        {
            _handler.GiveReward(_amount);
        }
    }
}
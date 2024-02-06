using Assets.Scripts.DamageableSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.ExperienceSystem
{
    [RequireComponent(typeof(DamageableObject))]
    public class ExperienceReward : MonoBehaviour
    {
        [SerializeField] private int _amount = 100;

        [Inject] private PlayerExperienceHandler _handler;

        private void OnEnable()
        {
            GetComponent<DamageableObject>().OnDestroyed += GiveReward;
        }

        private void GiveReward()
        {
            _handler.GiveReward(_amount);
        }
    }
}
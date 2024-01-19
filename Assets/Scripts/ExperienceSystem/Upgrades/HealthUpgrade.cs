using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.ExperienceSystem.Upgrades
{
    [CreateAssetMenu(menuName = "Upgrades/Health")]
    public class HealthUpgrade : BaseUpgrade
    {
        [SerializeField] private float _amount = 100;

        public float Amount => _amount;

        public override void Use(PlayerUnit player)
        {
            player.IncreaseMaxHealth(_amount);
        }
    }
}
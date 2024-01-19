using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.ExperienceSystem.Upgrades
{
    public abstract class BaseUpgrade : ScriptableObject
    {
        public abstract void Use(PlayerUnit player);
    }
}
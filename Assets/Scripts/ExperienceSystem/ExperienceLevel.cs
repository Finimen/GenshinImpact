using Assets.Scripts.ExperienceSystem.Upgrades;
using UnityEngine;

namespace Assets.Scripts.ExperienceSystem
{
    [CreateAssetMenu(menuName = "ExperienceLevel")]
    public class ExperienceLevel : ScriptableObject
    {
        [field:SerializeField] public int ExperienceRequirement { get; private set; }
        [field: SerializeField] public int ExperiencePoints { get; private set; } = 1;

        [field: SerializeField] public BaseUpgrade[] Upgrades { get; private set; } = new BaseUpgrade[0];
    }
}
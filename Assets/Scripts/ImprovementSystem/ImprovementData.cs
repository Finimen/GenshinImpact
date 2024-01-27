using Assets.Scripts.CombatSystem;
using UnityEngine;

namespace Assets.Scripts.ImprovementSystem
{
    [CreateAssetMenu(menuName = "Improvements/Data")]
    public class ImprovementData : ScriptableObject
    {
        [field: SerializeField] public bool IsPurchased { get; private set; }
        [field: SerializeField, Space(25)] public int ExperiencePointsPrice { get; private set; } = 1;

        [field: SerializeField] public AttackImprovement AttackImprovement { get; private set; }
        [field: SerializeField] public BaseAttackController Template { get; private set; }

        [field:SerializeField, Space(25)] public Sprite Icon { get; private set; }
        [field: SerializeField] public string Name { get; private set; } = "Name";
        
        public string GetParameters()
        {
            return AttackImprovement == null? "Improvement null" : AttackImprovement.GetAttackPart().ToString();
        } 

        public void Buy()
        {
            IsPurchased = true;
        }
    }
}
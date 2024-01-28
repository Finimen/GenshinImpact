using Assets.Scripts.CombatSystem;
using UnityEngine;

namespace Assets.Scripts.ImprovementSystem
{
    [RequireComponent(typeof(BaseAttackPart))]
    public abstract class AttackImprovement : MonoBehaviour
    {
        [field: SerializeField] public int IncreaseLevelPrice { get; private set; } = 1;

        public abstract int CurrentLevel { get; }
        public abstract int Levels { get; }

        public abstract void SetLevel(int id);
        public abstract void TryIncreaseLevel();

        public BaseAttackPart GetAttackPart()
        {
            return GetComponent<BaseAttackPart>();
        }
    }
}
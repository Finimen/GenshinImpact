using Assets.Scripts.CombatSystem;
using System;

namespace Assets.Scripts.AISystem
{
    [Serializable]
    public struct AttackSettings
    {
        public BaseAttackController AttackController;
        public float AttackDistance;
    }
}
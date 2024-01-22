using Assets.Scripts.CombatSystem;
using System;

namespace Assets.Scripts.AISystem
{
    [Serializable]
    public struct AttackWithTargetSettings
    {
        public BaseAttackControllerWithTarget AttackController;
        public float AttackDistance;
        public float UpOffset;
    }
}
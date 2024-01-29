using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public abstract class AttackWithTarget : BaseAttackPart, ITargetable
    {
        public Vector3 TargetPoint { get; set; }
    }
}
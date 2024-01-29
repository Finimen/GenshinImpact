using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public interface ITargetable
    {
        public Vector3 TargetPoint { get; set; }
    }
}
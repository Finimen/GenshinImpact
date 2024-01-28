using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.BuffSystem
{
    [CreateAssetMenu(menuName = "Combat/Buffs/StaminaDebuff")]
    public class StaminaDebuff : BaseBuff
    {
        public StaminaDebuff(Unit handler) : base(handler)
        {

        }

        public override void Tick(float deltaTime)
        {
            throw new System.NotImplementedException();
        }
    }
}
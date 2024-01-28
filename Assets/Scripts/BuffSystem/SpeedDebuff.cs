using Assets.Scripts.UnitSystem;
using UnityEngine;

namespace Assets.Scripts.BuffSystem
{
    [CreateAssetMenu(menuName = "Buffs/SpeedDebuff")]
    public class SpeedDebuff : BaseBuff
    {
        public SpeedDebuff(Unit handler) : base(handler)
        {

        }

        public override void Tick(float deltaTime)
        {
            throw new System.NotImplementedException();
        }
    }
}
using Assets.Scripts.BuffSystem;
using UnityEngine;

namespace Assets.Scripts.ImmunitySystem
{
    [CreateAssetMenu(menuName = "Combat/Immunity/Multiplier")]
    public class MultiplierImmunity : BaseBuffImmunity
    {
        [SerializeField, Range(-1, 1)] private float _multiplier = .5f;

        public override void Use(BaseBuff buff)
        {
            buff.ChangeEfficiency(-_multiplier);
        }
    }
}
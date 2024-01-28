using Assets.Scripts.BuffSystem;
using UnityEngine;

namespace Assets.Scripts.ImmunitySystem
{
    [CreateAssetMenu(menuName = "Combat/Immunity/Threshold")]
    public class ThresholdImmunity : BaseBuffImmunity
    {
        [SerializeField] private float _value = 1f;

        public override void Use(BaseBuff buff)
        {
            buff.ChangeThreshold(_value);
        }
    }
}
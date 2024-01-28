using System;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    [Serializable]
    public struct DamageAndSpeedLevel
    {
        [Delayed] public float Speed;
        [Delayed] public float Damage;
    }
}
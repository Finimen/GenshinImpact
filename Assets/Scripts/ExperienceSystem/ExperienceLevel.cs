using System;
using UnityEngine;

namespace Assets.Scripts.ExperienceSystem
{
    [Serializable]
    public class ExperienceLevel
    {
        [field:SerializeField] public int ExperienceRequirement { get; private set; }
    }
}
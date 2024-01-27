using Assets.Scripts.CombatSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.ImprovementSystem
{
    public class PlayerImprovementChanger : MonoBehaviour
    {
        [Serializable]
        public class Improvement
        {
            public BaseAttackController AttackController;
            public ImprovementData ImprovementData;
        }

        [SerializeField] private List<Improvement> _attacks;

        public List<Improvement> GetCurrentImprovements()
        {
            return _attacks;
        }
    }
}
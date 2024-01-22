using Assets.Scripts.CombatSystem;
using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Scripts.ImprovementSystem 
{
    [RequireComponent(typeof(MagicBall))]
    public class MagicBallImprovement : AttackImprovement
    {
        [Serializable]
        public struct MagicBallLevel
        {
            public float Speed;
            public float Damage;
        }

        [SerializeField] private int _current; 

        [SerializeField] private MagicBallLevel[] _levels = new MagicBallLevel[0];

        public override int Levels => _levels.Length;

        public override void SetLevel(int id)
        {
            _current = id;

            SetParameters();
        }

        public override void TryIncreaseLevel()
        {
            if(_current < _levels.Length)
            {
                SetLevel(_current + 1);
            }
        }

        private void SetParameters()
        {
            var ball = GetComponent<MagicBall>();

            ball.SetParameters(_levels[_current]);
        }
    }
}
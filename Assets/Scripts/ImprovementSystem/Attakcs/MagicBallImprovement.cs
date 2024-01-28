using Assets.Scripts.CombatSystem;
using UnityEngine;

namespace Assets.Scripts.ImprovementSystem 
{
    [RequireComponent(typeof(MagicBall))]
    public class MagicBallImprovement : AttackImprovement
    {
        [SerializeField] private int _current; 

        [SerializeField] private DamageAndSpeedLevel[] _levels = new DamageAndSpeedLevel[0];

        public override int Levels => _levels.Length;
        public override int CurrentLevel => _current;

        public override void SetLevel(int id)
        {
            _current = id;

            SetParameters();
        }

        public override void TryIncreaseLevel()
        {
            if(_current < _levels.Length - 1)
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
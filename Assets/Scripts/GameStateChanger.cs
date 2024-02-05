using Assets.Scripts.Environment;
using Assets.Scripts.UI;
using Assets.Scripts.UnitSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts
{
    public class GameStateChanger : MonoBehaviour
    {
        public enum State
        {
            Combat,
            Dialog,
            InSafe,
        }

        [SerializeField] private State _state;

        [SerializeField] private UIAnimator _experience;
        [SerializeField] private UIAnimator _healthAndStamina;

        [Inject] private CursorController _cursorController;
        [Inject] private PlayerUnit _player;

        public void SetState(State state)
        {
            _state = state;

            switch (_state)
            {
                case State.Combat:
                    SetEnabledCombatState(true);
                    _cursorController.Disable();
                    break;

                case State.Dialog:
                    _cursorController.Enable();
                    break;

                case State.InSafe:
                    SetEnabledCombatState(false);
                    break;
            }
        }

        public void SetCombatState()
        {
            SetState(State.Combat);
        }

        public void SetSafeState()
        {
            SetState(State.InSafe);
        }

        private void SetEnabledCombatState(bool enable)
        {
            _experience.SetActive(enable);
            _healthAndStamina.SetActive(enable);

            _player.SetInvulnerability(!enable);
            _player.SetInfinityStamina(!enable);
        }
    }
}
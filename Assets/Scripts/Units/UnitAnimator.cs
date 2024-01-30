using UnityEngine;

namespace Assets.Scripts.UnitSystem
{
    [RequireComponent(typeof(Unit))]
    [DisallowMultipleComponent]
    public class UnitAnimator : MonoBehaviour
    {
        [SerializeField] private string _idleName = "Idle";
        [SerializeField] private string _walkName = "Walk";
        [SerializeField] private string _runName = "Run";
        [SerializeField] private string _attackDefaultName = "Attack";
        [SerializeField] private string _attackSupportName = "Attack";
        [SerializeField] private string _gettingName = "Getting";

        [Space(25)]
        [SerializeField] private float _walkSpeed = .001f;
        [SerializeField] private float _runSpeed = .01f;

        private Animator _animator;
        private Unit _unit;

        private string _lastAnimation;

        private void SetAnimation(string name)
        {
            if(name == _lastAnimation)
            {
                return;
            }

            _lastAnimation = name;

            _animator.SetBool(_runName, _runName == name);
            _animator.SetBool(_walkName, _walkName == name);
            _animator.SetBool(_attackDefaultName, _attackDefaultName == name);
            _animator.SetBool(_attackSupportName, _attackSupportName == name);
            _animator.SetBool(_gettingName, _gettingName == name);
        }

        private void Start()
        {
            _animator = GetComponentInChildren<Animator>();

            _unit = GetComponent<Unit>();
        }

        private void Update()
        {
            var speed = _unit.MovingSpeed;

            if (speed > _runSpeed)
            {
                SetAnimation(_runName);
            }
            else if (speed > _walkSpeed)
            {
                SetAnimation(_walkName);
            }
            else if (_unit.AttackingState == CombatSystem.AttackState.Default)
            {
                SetAnimation(_attackDefaultName);
            }
            else if (_unit.AttackingState == CombatSystem.AttackState.Support)
            {
                SetAnimation(_attackSupportName);
            }
            else if (_unit.IsGetting)
            {
                SetAnimation(_gettingName);
            }
            else
            {
                SetAnimation(_idleName);
            }
        }
    }
}
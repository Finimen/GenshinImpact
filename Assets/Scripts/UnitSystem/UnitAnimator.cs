using Assets.Scripts.CombatSystem;
using System;
using UnityEngine;

namespace Assets.Scripts.UnitSystem
{
    [RequireComponent(typeof(Unit))]
    [DisallowMultipleComponent]
    public class UnitAnimator : MonoBehaviour
    {
        [Serializable]
        private struct AttackAnimation
        {
            public AttackState State;
            public string AnimationName;
        }

        [SerializeField] private string _idleName = "Idle";
        [SerializeField] private string _walkName = "Walk";
        [SerializeField] private string _runName = "Run";
        [SerializeField] private string _gettingName = "Getting";

        [SerializeField] private AttackAnimation[] _attacks = new AttackAnimation[0];

        [Space(25)]
        [SerializeField] private float _walkSpeed = .001f;
        [SerializeField] private float _runSpeed = .01f;

        [Space(25)]
        [SerializeField] private bool _useRagdoll; 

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
            _animator.SetBool(_gettingName, _gettingName == name);

            foreach(var attack in _attacks)
            {
                _animator.SetBool(attack.AnimationName, attack.AnimationName == name);
            }
        }

        private void Start()
        {
            _animator = GetComponentInChildren<Animator>();

            _unit = GetComponent<Unit>();
            _unit.OnDestroyed += UseRagdoll;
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
            else if (_unit.AttackingState != CombatSystem.AttackState.None)
            {
                foreach(var attack in _attacks)
                {
                    if(attack.State == _unit.AttackingState)
                    {
                        SetAnimation(attack.AnimationName);
                    }
                }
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

        private void UseRagdoll()
        {
            if (_useRagdoll)
            {
                _animator.transform.parent = null;
                _animator.runtimeAnimatorController = null;

                var ragdollRig = _animator.GetComponentInChildren<Rigidbody>();

                if (ragdollRig != null)
                {
                    ragdollRig.isKinematic = false;
                    ragdollRig.useGravity = true;
                }
            }
        }
    }
}
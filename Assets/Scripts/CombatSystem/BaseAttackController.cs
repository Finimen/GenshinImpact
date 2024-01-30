using Assets.Scripts.Settings;
using Assets.Scripts.UnitSystem;
using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.CombatSystem
{
    public abstract class BaseAttackController : MonoBehaviour
    {
        public virtual event Action OnUsed;

        [SerializeField] protected float _reloadTime = 5;

        [Space(25)]
        [SerializeField] protected Unit _handler;

        [Space(25)]
        [SerializeField] protected float _attackTime = .5f;
        [SerializeField] protected AttackState _attackState = AttackState.Default;

        [Inject] protected DiContainer _container;
        [Inject] protected SceneParentsSettings _parentsSettings;

        protected Coroutine _reloadCoroutine;

        public float Progress { get; private set; } = 1;

        public virtual bool UseAvailable => _reloadCoroutine == null;

        public void Initialize(Unit handler)
        {
            _handler = handler;
        }

        public void Attack()
        {
            if(_reloadCoroutine != null)
            {
                throw new System.InvalidOperationException();
            }

            _handler.StartAttack(_attackTime, _attackState);

            CreateAttack();

            OnUsed?.Invoke();
        }

        protected abstract void CreateAttack();

        protected IEnumerator Reload()
        {
            Progress = 0;

            DOTween.To(() => Progress, x => Progress = x, 1, _reloadTime);

            yield return new WaitForSeconds(_reloadTime);

            _reloadCoroutine = null;
        }
    }
}
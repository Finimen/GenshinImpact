using DG.Tweening;
using System.Collections;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.CombatSystem
{
    public abstract class BaseAttackController : MonoBehaviour
    {
        [SerializeField] protected float _reloadTime = 5;

        [Inject] protected DiContainer _container;

        protected Coroutine _reloadCoroutine;

        public float Progress { get; private set; } = 1;

        protected IEnumerator Reload()
        {
            Progress = 0;

            DOTween.To(() => Progress, x => Progress = x, 1, _reloadTime);

            yield return new WaitForSeconds(_reloadTime);

            _reloadCoroutine = null;
        }
    }
}
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public class AppearingMagicBall : MagicBall
    {
        [Space(25)]
        [SerializeField] private float _delay = 1f;

        [SerializeField] private bool _hideOnAwake;

        private bool _movingEnabled;

        protected override void Update()
        {
            if(_movingEnabled)
            {
                Move();
            }
        }

        protected override void Awake()
        {
            base.Awake();

            if (_hideOnAwake)
            {
                transform.localScale = Vector3.zero;
            }
        }

        protected override void Start()
        {
            base.Start();

            StartCoroutine(EnableMoving());
        }

        private IEnumerator EnableMoving()
        {
            yield return new WaitForSeconds(_delay);

            _movingEnabled = true;
        }
    }
}
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.CombatSystem
{
    public class AttackReloadingBarUI : MonoBehaviour
    {
        [SerializeField] private BaseAttackController _attackController;

        [SerializeField] private Image _amountBar;

        [Space(25)]
        [SerializeField] private Color _minAble = Color.green;
        [SerializeField] private Color _maxAble = Color.green;

        [SerializeField] private Color _notAble = Color.red;

        public void SetController(BaseAttackController attackController)
        {
            _attackController = attackController;
        }

        private void Update()
        {
            _amountBar.fillAmount = _attackController.Progress;

            if (_attackController.Progress == 1 && !_attackController.UseAvailable)
            {
                _amountBar.color = _notAble;
            }
            else
            {
                _amountBar.color = Color.Lerp(_minAble, _maxAble, _attackController.Progress);
            }
        }
    }
}
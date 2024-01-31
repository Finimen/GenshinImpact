using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.CombatSystem
{
    public class AttackReloadingBarUI : MonoBehaviour
    {
        [SerializeField] private BaseAttackController _attackController;

        [SerializeField] private Image _amountBar;

        [Space(25)]
        [SerializeField] private Color _min = Color.red;
        [SerializeField] private Color _max = Color.green;

        public void SetController(BaseAttackController attackController)
        {
            _attackController = attackController;
        }

        private void Update()
        {
            _amountBar.fillAmount = _attackController.Progress;
            _amountBar.color = Color.Lerp(_min, _max, _attackController.Progress);
        }
    }
}
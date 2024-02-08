using Assets.Scripts.CombatSystem;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class AttackReloadingUI : MonoBehaviour
    {
        [SerializeField] private AttackReloadingBarUI _bar;
        [SerializeField] private Image _icon;

        public void Render(BaseAttackController controller, Sprite icon)
        {
            _bar.SetController(controller);
            _icon.sprite = icon;
        }
    }
}
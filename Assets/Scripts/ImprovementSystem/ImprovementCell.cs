using UnityEngine;
using UnityEngine.UI;
using static Assets.Scripts.ImprovementSystem.PlayerImprovementChanger;

namespace Assets.Scripts.ImprovementSystem
{
    public class ImprovementCell : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private Text _name;

        [SerializeField] private Button _replace;

        public void Render(Improvement improvement)
        {
            _icon.sprite = improvement.ImprovementData.Icon;
            _name.text = improvement.ImprovementData.Name;
        }
    }
}
using UnityEngine;

namespace Assets.Scripts.ImprovementSystem
{
    [CreateAssetMenu(menuName = "Improvements/ColorSettings")]
    public class ImprovementColorSettings : ScriptableObject
    {
        [SerializeField] private Color _selected;
        [SerializeField] private Color _purchased;
        [SerializeField] private Color _ableToBuy;
        [SerializeField] private Color _default;

        public Color Selected => _selected;
        public Color Purchased => _purchased;
        public Color AbleToBuy => _ableToBuy;
        public Color Default => _default;
    }
}
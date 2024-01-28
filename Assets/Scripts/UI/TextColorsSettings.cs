using UnityEngine;

namespace Assets.Scripts.UI
{
    [CreateAssetMenu(menuName = "UI/ColorSettings")]
    public class TextColorsSettings : ScriptableObject
    {
        [field: SerializeField] public Color LiteAttention { get; private set; }
        [field: SerializeField] public Color Attention { get; private set; }
        [field: SerializeField] public Color Reward { get; private set; }

        public string LiteAttentionHex => $"#{ColorUtility.ToHtmlStringRGB(LiteAttention).ToLower()}";
        public string AttentionHex => $"#{ColorUtility.ToHtmlStringRGB(Attention).ToLower()}";
        public string RewardHex => $"#{ColorUtility.ToHtmlStringRGB(Reward).ToLower()}";
    }
}
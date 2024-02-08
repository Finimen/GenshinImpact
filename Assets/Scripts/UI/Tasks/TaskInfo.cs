using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class TaskInfo : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private Image _icon;

        public void Initialize(string text, Color iconColor)
        {
            _text.text = text;
            _icon.color = iconColor;
        }
    }
}
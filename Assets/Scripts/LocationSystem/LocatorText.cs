using TMPro;
using UnityEngine;

namespace Assets.Scripts.LocationSystem
{
    public class LocatorText : MonoBehaviour
    {
        [SerializeField] private Locator _locator;

        [SerializeField] private TMP_Text _text;

        private void Start()
        {
            _locator.OnNewLocation += UpdateText;

            UpdateText();
        }

        private void UpdateText()
        {
            _text.SetText(_locator.CurrentLocation.Name);
        }
    }
}
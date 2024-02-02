using Assets.Scripts.UI;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.LocationSystem
{
    public class LocatorTextAnimated : MonoBehaviour
    {
        [SerializeField] private Locator _locator;

        [SerializeField] private TextAnimator _textAnimator;
        [SerializeField] private UIAnimator _backgroundAnimator;

        private void Start()
        {
            _locator.OnNewLocation += UpdateText;

            _textAnimator.SetText(_locator.CurrentLocation.Name);
        }

        private void UpdateText()
        {
            _textAnimator.SetActive(true);
            _backgroundAnimator.SetActive(true);

            _textAnimator.SetText(_locator.CurrentLocation.Name);

            StartCoroutine(Hide());
        }

        private IEnumerator Hide()
        {
            yield return new WaitForSeconds(2.5f);

            _textAnimator.SetActive(false);
            _backgroundAnimator.SetActive(false);
        }
    }
}
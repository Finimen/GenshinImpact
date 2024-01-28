using System.Collections;
using UnityEngine;

namespace Assets.Scripts.UI
{
    [RequireComponent(typeof(UIAnimator))]
    public class UIAnimatorDelayed : MonoBehaviour
    {
        [SerializeField] private float _delay;
        [SerializeField] private bool _active;

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(_delay);

            GetComponent<UIAnimator>().SetActive(_active);
        }
    }
}
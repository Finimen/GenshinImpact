using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class WaypointLabel : MonoBehaviour
    {
        [SerializeField] private UIAnimator _animator;
        [SerializeField] private Image _indicatorIcon;
        [SerializeField] private TMP_Text _distanceText;

        [Space(25)]
        [SerializeField] private Vector3 _offset;

        [Space(25)]
        [SerializeField] private Transform _locator;
        [SerializeField] private Transform _target;

        private float _hideDistance;

        public void Initialize(Transform locator, Transform target, float hideDistance)
        {
            _locator = locator;
            _target = target;
        }

        private void Update()
        {
            var distance = (int)Vector3.Distance(_target.position, _locator.transform.position);

            if(distance < _hideDistance)
            {
                _animator.SetActive(false);
                return;
            }
            
            _animator.SetActive(true);

            float minX = _indicatorIcon.GetPixelAdjustedRect().width / 2;
            float maxX = Screen.width - minX;

            float minY = _indicatorIcon.GetPixelAdjustedRect().height / 2;
            float maxY = Screen.height - minY;

            Vector2 position = Camera.main.WorldToScreenPoint(_target.position + _offset);

            // Check if the target is behind us, to only show the icon once the target is in front
            if (Vector3.Dot(_target.position - _locator.transform.position, _locator.transform.forward) < 0)
            {
                // Check if the target is on the left side of the screen
                if (position.x < Screen.width / 2)
                {
                    // Place it on the right (Since it's behind the player, it's the opposite)
                    position.x = maxX;
                }
                else
                {
                    // Place it on the left side
                    position.x = minX;
                }
            }

            position.x = Mathf.Clamp(position.x, minX, maxX);
            position.y = Mathf.Clamp(position.y, minY, maxY);

            _indicatorIcon.transform.position = position;
            _distanceText.text = (distance).ToString() + "m";
        }
    }
}
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class WaypointsCanvas : MonoBehaviour
    {
        [SerializeField] private WaypointLabel _template;
        [SerializeField] private Transform _parent;

        public WaypointLabel CreateLabel(Transform locator, Transform target, float hideDistance)
        {
            var newLabel = Instantiate(_template, _parent);
            newLabel.Initialize(locator, target, hideDistance);

            return newLabel;
        }
    }
}
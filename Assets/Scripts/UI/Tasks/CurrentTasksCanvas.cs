using UnityEngine;

namespace Assets.Scripts.UI
{
    public class CurrentTasksCanvas : MonoBehaviour
    {
        [SerializeField] private TaskInfo _template;
        [SerializeField] private Transform _parent;

        public TaskInfo CreateInfo(string text, Color iconColor)
        {
            var newInfo = Instantiate(_template, _parent);
            newInfo.Initialize(text, iconColor);

            return newInfo;
        }
    }
}
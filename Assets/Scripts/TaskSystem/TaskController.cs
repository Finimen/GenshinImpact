using UnityEngine;

namespace Assets.Scripts.TaskSystem
{
    public class TaskController : MonoBehaviour
    {
        [SerializeField] private Rank _playerRank;

        [Space(25)]
        [SerializeField] private BaseTask[] _bronzeTasks;
        [SerializeField] private BaseTask[] _silverTasks;
        [SerializeField] private BaseTask[] _goldTasks;
        [SerializeField] private BaseTask[] _mithrilTasks;
        [SerializeField] private BaseTask[] _adamantiteTasks;

        public BaseTask[] GetAvailableTasks()
        {
            return _bronzeTasks;
        }
    }
}
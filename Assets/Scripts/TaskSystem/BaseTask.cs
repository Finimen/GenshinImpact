using Assets.Scripts.UI;
using Assets.Scripts.UnitSystem;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.TaskSystem
{
    public abstract class BaseTask : MonoBehaviour
    {
        [field: SerializeField] public bool IsCompleted { get; protected set; }
        [field: SerializeField] public bool IsFailed { get; protected set; }

        [field: SerializeField] public TaskReward Reward { get; private set; }
        [field: SerializeField] public TaskData Data { get; private set; }

        [Inject] protected PlayerUnit _player;

        [Inject] protected WaypointsCanvas _waypointsCanvas;
        [Inject] protected CurrentTasksCanvas _tasksCanvas;

        public virtual void Initialize()
        {

        }

        public virtual void Tick()
        {

        }
    }
}
using UnityEngine;

namespace Assets.Scripts.TaskSystem
{
    public abstract class BaseTask : MonoBehaviour
    {
        [field: SerializeField] public bool IsCompleted { get; protected set; }
        [field: SerializeField] public bool IsFailed { get; protected set; }

        [field: SerializeField] public TaskReward Reward { get; private set; } 

        public virtual void Initialize()
        {

        }

        public virtual void Tick()
        {

        }
    }
}
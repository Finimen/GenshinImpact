using UnityEngine;

namespace Assets.Scripts.TaskSystem
{
    public abstract class BaseTask : ScriptableObject
    {
        [field: SerializeField] public bool IsCompleted { get; private set; }

        [field: SerializeField] public TaskReward Reward { get; private set; } 

        public virtual void Initialize()
        {

        }

        public virtual void Tick()
        {

        }
    }
}
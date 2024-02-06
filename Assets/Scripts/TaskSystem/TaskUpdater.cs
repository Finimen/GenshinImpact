using UnityEngine;

namespace Assets.Scripts.TaskSystem
{
    public class TaskUpdater : MonoBehaviour
    {
        [SerializeField] private BaseTask _currentTask;

        public void Activate(BaseTask taskToActivate)
        {
            _currentTask = taskToActivate;

            _currentTask.Initialize();
        }

        private void Start()
        {
            if(_currentTask != null)
            {
                Activate(_currentTask);
            }
        }

        private void Update()
        {
            if(_currentTask != null)
            {
                _currentTask.Tick();

                if (_currentTask.IsCompleted)
                {
                    _currentTask = null;
                    
                    Debug.Log("Completed");
                }
            }
        }
    }
}
using Assets.Scripts.Environment;
using Assets.Scripts.TaskSystem;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.UI
{
    public class TaskSelectCanvas : MonoBehaviour
    {
        [SerializeField] private TaskSelectInfo _template;
        [SerializeField] private Transform _parent;

        [SerializeField] private UIAnimator _animator;

        [Inject] private TaskController _taskController;
        [Inject] private TaskUpdater _updater;
        [Inject] private CursorController _cursorController;

        private List<TaskSelectInfo> _spawnedInfo = new List<TaskSelectInfo>();

        public void Show()
        {
            _cursorController.Enable();

            _animator.SetActive(true);

            var tasks = _taskController.GetAvailableTasks();

            DestroyInfo();

            foreach (var task in tasks)
            {
                var info = Instantiate(_template, _parent);
                info.Initialize(task.Data.ShortDescription, task.Reward.ToString(), () => 
                {
                    _updater.Activate(task);
                    Hide();
                });

                _spawnedInfo.Add(info);
            }
        }

        public void Hide()
        {
            _animator.SetActive(false);

            _cursorController.Disable();
        }

        private void DestroyInfo()
        {
            foreach (var info in _spawnedInfo)
            {
                Destroy(info.gameObject);
            }

            _spawnedInfo.Clear();
        }
    }
}
using Assets.Scripts.UI;
using Assets.Scripts.UnitSpawnSystem;
using UnityEngine;

namespace Assets.Scripts.TaskSystem
{
    public class KillEnemiesTask : BaseTask
    {
        [SerializeField] private ScriptedSpawnSystem _scriptedSystem;

        private WaypointLabel _label;
        private TaskInfo _info;

        public override void Initialize()
        {
            _scriptedSystem.SetUpdateEnabled(true);
            _scriptedSystem.SetSpawnEnabled(true);

            _scriptedSystem.OnEveryUnitDestroyed += Complete;

            _label = _waypointsCanvas.CreateLabel(_player.transform, _scriptedSystem.transform, 7.5f);
            _info = _tasksCanvas.CreateInfo(Data.ShortDescription, Data.IconColor);
        }

        private void Complete()
        {
            IsCompleted = true;

            Destroy(_label.gameObject);
            Destroy(_info.gameObject);
        }
    }
}
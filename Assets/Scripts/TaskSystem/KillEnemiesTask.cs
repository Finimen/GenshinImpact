using Assets.Scripts.UnitSpawnSystem;
using UnityEngine;

namespace Assets.Scripts.TaskSystem
{
    public class KillEnemiesTask : BaseTask
    {
        [SerializeField] private ScriptedSpawnSystem _scriptedSystem;

        public override void Initialize()
        {
            _scriptedSystem.SetUpdateEnabled(true);
            _scriptedSystem.SetSpawnEnabled(true);

            _scriptedSystem.OnEveryUnitDestroyed += Complete;
        }

        private void Complete()
        {
            IsCompleted = true;
        }
    }
}
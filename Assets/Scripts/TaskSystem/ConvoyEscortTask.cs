using Assets.Scripts.UI;
using Assets.Scripts.UnitSpawnSystem;
using UnityEngine;

namespace Assets.Scripts.TaskSystem
{
    public class ConvoyEscortTask : BaseTask
    {
        [Space(25)]
        [SerializeField] private ScriptedSpawnSystem _convoyUnits;
        [SerializeField] private ScriptedSpawnSystem _enemyUnits;

        [Space(25)]
        [SerializeField] private Transform _targetPoint;
        
        [SerializeField] private float _minDistance;
        
        private WaypointLabel _label;
        private TaskInfo _info;
        
        public override void Initialize()
        {
            _convoyUnits.SetUpdateEnabled(true);
            _convoyUnits.SetSpawnEnabled(true);

            _enemyUnits.SetUpdateEnabled(true);
            _enemyUnits.SetSpawnEnabled(true);

            _convoyUnits.OnUnitDestroyed += Fail;

            _info = _tasksCanvas.CreateInfo(Data.ShortDescription, Data.IconColor);
        }

        public override void Tick()
        {
            foreach (var unit in _convoyUnits.CurrentUnits)
            {
                if(_label == null)
                {
                    _label = _waypointsCanvas.CreateLabel(_player.transform, unit.transform, 7.5f);
                }

                if (Vector3.Distance(unit.transform.position, _targetPoint.position) < _minDistance)
                {
                    Complete();
                }
            }
        }

        private void Complete()
        {
            IsCompleted = true;

            Destroy(_label.gameObject);
            Destroy(_info.gameObject);
        }

        private void Fail()
        {
            IsFailed = true;

            Destroy(_label.gameObject);
            Destroy(_info.gameObject);
        }
    }
}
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

        public override void Initialize()
        {
            _convoyUnits.SetUpdateEnabled(true);
            _convoyUnits.SetSpawnEnabled(true);

            _enemyUnits.SetUpdateEnabled(true);
            _enemyUnits.SetSpawnEnabled(true);

            _convoyUnits.OnUnitDestroyed += Fail;
        }

        public override void Tick()
        {
            foreach (var unit in _convoyUnits.CurrentUnits)
            {
                if(Vector3.Distance(unit.transform.position, _targetPoint.position) < _minDistance)
                {
                    Complete();
                }
            }
        }

        private void Complete()
        {
            IsCompleted = true;
        }

        private void Fail()
        {
            IsFailed = true;
        }
    }
}
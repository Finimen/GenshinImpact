using UnityEngine;

namespace Assets.Scripts.CombatSystem
{
    public abstract class BaseAttackControllerWithTarget : BaseAttackController
    {
        protected Vector3 _targetPoint;

        public void SetTargetPoint(Vector3 targetPoint)
        {
            _targetPoint = targetPoint;
        }
    }
}
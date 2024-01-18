using Assets.Scripts.CombatSystem;
using Assets.Scripts.DamageableSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees.Tasks
{
    public class AttackWithBaseAttackController : Node
    {
        private BaseAttackController _attackController;

        public AttackWithBaseAttackController(ref Dictionary<string, object> dataContext,
            BaseAttackController attackController) : base(ref dataContext)
        {
            _attackController = attackController;
        }

        public override NodeState Evaluate()
        {
            var target = ((DamageableObject)GetData("Player")).transform;
            var transform = (Transform)GetData("Transform");

            if (_attackController.UseAvailable)
            {
                transform.LookAt(target.position);

                _attackController.Attack();
            }

            return _state;
        }
    }
}
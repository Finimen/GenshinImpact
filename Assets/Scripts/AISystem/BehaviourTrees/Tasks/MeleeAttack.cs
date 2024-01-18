using Assets.Scripts.DamageableSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees.Tasks
{
    public class MeleeAttack : Node
    {
        public MeleeAttack(ref Dictionary<string, object> dataContext) : base(ref dataContext) 
        {
            
        }

        public override NodeState Evaluate()
        {
            var target = ((DamageableObject)GetData("Player")).transform;

            Debug.Log("Rin");
            
            _state = NodeState.Running;
            return _state;
        }
    }
}
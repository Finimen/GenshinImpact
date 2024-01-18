using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class Sequence : Node
    {
        public Sequence(ref Dictionary<string, object> dataContext, List<Node> children) 
            : base(children, ref dataContext) 
        {
        
        }

        public override NodeState Evaluate()
        {
            bool anyChildrenRunning = false;

            foreach (var child in _children)
            {
                switch (child.Evaluate()) 
                {
                    case NodeState.Failure:
                        _state = NodeState.Failure;
                        return _state;

                    case NodeState.Success:
                        continue;

                    case NodeState.Running:
                        anyChildrenRunning = true;
                        continue;
                            
                    default:
                        _state = NodeState.Success;
                        return _state;
                }               
            }

            _state = anyChildrenRunning ? NodeState.Running : NodeState.Success;
            return _state;
        }
    }
}
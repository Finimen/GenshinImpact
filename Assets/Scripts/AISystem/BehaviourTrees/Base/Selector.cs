using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    public class Selector : Node
    {
        public Selector(List<Node> children) : base(children)
        {

        }

        public override NodeState Evaluate()
        {
            foreach (var child in _children)
            {
                switch (child.Evaluate())
                {
                    case NodeState.Failure:
                        continue;

                    case NodeState.Success:
                        _state = NodeState.Success;
                        return _state;

                    case NodeState.Running:
                        _state = NodeState.Running;
                        return _state;

                    default:
                        continue;
                }
            }

            _state = NodeState.Failure;
            return _state;
        }
    }
}
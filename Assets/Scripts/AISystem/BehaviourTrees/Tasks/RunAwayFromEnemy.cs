using System.Collections.Generic;

namespace Assets.Scripts.AISystem.BehaviourTrees.Tasks
{
    public class RunAwayFromEnemy : Node
    {
        public RunAwayFromEnemy(ref Dictionary<string, object> dataContext) : base(ref dataContext)
        {
            
        }

        public override NodeState Evaluate()
        {


            return NodeState.Failure;
        }
    }
}
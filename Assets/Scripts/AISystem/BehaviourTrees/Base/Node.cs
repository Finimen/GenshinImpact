using System.Collections.Generic;

namespace Assets.Scripts.AISystem.BehaviourTrees 
{
    public enum NodeState
    {
        Running,
        Success,
        Failure,
    }

    public class Node
    {
        public Node Parent;

        protected List<Node> _children = new List<Node>();

        protected NodeState _state;

        private Dictionary<string, object> _dataContext = new Dictionary<string, object>();

        public NodeState State => _state;

        public Node() 
        {
            Parent = null;
        }

        public Node(List<Node> children)
        {
            foreach (var child in children)
            {
                Attach(child);
            }
        }

        public virtual NodeState Evaluate()
        {
            return NodeState.Failure;
        }

        private void Attach(Node node)
        {
            node.Parent = this;
            _children.Add(node);
        }

        public void SetData(string key, object value)
        {
            _dataContext[key] = value;
        }

        public object GetData(string key)
        {
            object data = null;

            if(_dataContext.TryGetValue(key, out data))
            {
                return data;
            }

            var node = Parent;

            while(node != null)
            {
                data = node.GetData(key);

                if(data != null)
                {
                    return data;
                }

                node = node.Parent;
            }

            return null;
        }

        public bool ClearData(string key)
        {
            object data = null;

            if (_dataContext.TryGetValue(key, out data))
            {
                _dataContext.Remove(key);

                return true;
            }

            var node = Parent;

            while (node != null)
            {
                if (node.ClearData(key))
                {
                    return true;
                }

                node = node.Parent;
            }

            return false;
        }
    }
}
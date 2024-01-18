using System.Collections.Generic;
using UnityEngine;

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

        private readonly Dictionary<string, object> _dataContext;

        public NodeState State => _state;

        public Node(ref Dictionary<string, object> dataContext)
        {
            Parent = null;

            _dataContext = dataContext;
        }

        public Node(List<Node> children, ref Dictionary<string, object> dataContext)
        {
            foreach (var child in children)
            {
                Attach(child);
            }

            _dataContext = dataContext;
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

        public object GetData(string key)
        {
            object data = null;

            if(_dataContext.TryGetValue(key, out data))
            {
                return data;
            }

            throw new System.InvalidOperationException($"KEY NOT FOUND {key}");
        }

        public bool ClearData(string key)
        {
            object data = null;

            if (_dataContext.TryGetValue(key, out data))
            {
                _dataContext.Remove(key);

                return true;
            }

            return false;
        }
    }
}
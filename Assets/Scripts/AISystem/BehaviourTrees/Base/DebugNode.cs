using System;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    [Serializable]
    public class DebugNode
    {
        [SerializeField] private string _name;
        [SerializeField] private NodeState _state;

        [SerializeField] private float _lastRunningAgo;

        private Node _node;

        public DebugNode(Node node, string name)
        {
            _node = node;
            _name = name;
        }

        public void Update()
        {
            if (_node != null)
            {
                _state = _node.State;

                _lastRunningAgo = _state == NodeState.Running ? 0 : _lastRunningAgo + Time.deltaTime;
            }
        }
    }
}
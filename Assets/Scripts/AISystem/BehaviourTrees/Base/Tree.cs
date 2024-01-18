using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.AISystem.BehaviourTrees
{
    [DisallowMultipleComponent]
    public abstract class Tree : MonoBehaviour
    {
        protected Node _root = null;

        protected Dictionary<string, object> _dataContext = new Dictionary<string, object>();

        protected virtual void Start()
        {
            _root = SetupTree();
        }

        protected void Update()
        {
            if (_root != null)
            {
                _root.Evaluate();
            }
        }

        protected void SetData(string key, object value)
        {
            _dataContext.Add(key, value);
        }

        protected abstract Node SetupTree();
    }
}
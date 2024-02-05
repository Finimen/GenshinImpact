using UnityEngine;
using Zenject;

namespace Assets.Scripts.DialogSystem
{
    public abstract class DialogNode : ScriptableObject
    {
        protected DialogCanvas _canvas;

        public virtual void Select()
        {
            _canvas = FindObjectOfType<DialogCanvas>();
        }

        public virtual void Close()
        {

        }
    }
}
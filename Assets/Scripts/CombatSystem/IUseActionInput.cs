using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.CombatSystem
{
    public interface IUseActionInput
    {
        public void SetAction(InputActionReference useAction);
    }
}
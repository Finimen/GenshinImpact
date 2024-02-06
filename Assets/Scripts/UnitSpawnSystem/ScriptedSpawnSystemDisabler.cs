using UnityEngine;

namespace Assets.Scripts.UnitSpawnSystem
{
    [RequireComponent(typeof(ScriptedSpawnSystem))]
    public class ScriptedSpawnSystemDisabler : MonoBehaviour
    {
        private void Start()
        {
            var system = GetComponent<ScriptedSpawnSystem>();

            system.OnEveryUnitDestroyed += () => system.SetUpdateEnabled(false);
        }
    }
}
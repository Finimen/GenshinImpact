using UnityEngine;

namespace Assets.Scripts.Settings
{
    public class SceneParentsSettings : MonoBehaviour
    {
        [field: SerializeField] public Transform AttacksParent { get; private set; }

        [field: SerializeField] public Transform ParticlesParent { get; private set; }
    }
}
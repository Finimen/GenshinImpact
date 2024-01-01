using UnityEngine;

namespace Assets.Scripts.Environment
{
    [DisallowMultipleComponent]
    public class Surface : MonoBehaviour
    {
        public enum SurfaceType
        {
            Enemy,
            Stone,
            Dirt
        }

        [field:SerializeField] public SurfaceType Type { get; private set; }
    }
}
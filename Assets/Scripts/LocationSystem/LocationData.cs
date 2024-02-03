using UnityEngine;

namespace Assets.Scripts.LocationSystem
{
    [CreateAssetMenu(menuName = "LocationData")]
    public class LocationData : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public AudioClip Clip { get; private set; }
        [field: SerializeField] public float FogDensity { get; private set; } = .0125f;
        [field: SerializeField] public Color FogColor { get; private set; } = Color.blue;
    }
}
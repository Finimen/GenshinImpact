using UnityEngine;

namespace Assets.Scripts.LocationSystem
{
    [CreateAssetMenu(menuName = "LocationData")]
    public class LocationData : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; }
    }
}
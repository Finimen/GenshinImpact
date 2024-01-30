using UnityEngine;

namespace Assets.Scripts.LocationSystem
{
    public class Location : MonoBehaviour
    {
        [SerializeField] private LocationData _data;

        public LocationData Data => _data;
    }
}
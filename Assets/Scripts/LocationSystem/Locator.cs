using System;
using UnityEngine;

namespace Assets.Scripts.LocationSystem
{
    public class Locator : MonoBehaviour
    {
        public event Action OnNewLocation;

        [SerializeField] private LocationData _currentLocation;

        public LocationData CurrentLocation => _currentLocation;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<Location>())
            {
                _currentLocation = other.GetComponent<Location>().Data;

                OnNewLocation?.Invoke();
            }
        }
    }
}
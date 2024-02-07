using UnityEngine;

namespace Assets.Scripts.AISystem.WaypointSystem
{
    public class Waypoint : MonoBehaviour
    {
        [SerializeField] private Waypoint[] _nextWaypoints = new Waypoint[0];

        [SerializeField] private float _waitTime = 1;

        public float WaitTime => _waitTime;

        public bool IsEnd => _nextWaypoints.Length == 0;

        public Waypoint GetNextWaypoint()
        {
            return _nextWaypoints[Random.Range(0, _nextWaypoints.Length)];
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;

            foreach(var waypoint in _nextWaypoints)
            {
                Gizmos.DrawLine(transform.position, waypoint.transform.position);
            }
        }
    }
}
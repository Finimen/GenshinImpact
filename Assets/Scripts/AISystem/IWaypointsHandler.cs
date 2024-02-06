using Assets.Scripts.AISystem.WaypointSystem;

namespace Assets.Scripts.AISystem
{
    public interface IWaypointsHandler
    {
        public void SetWaypoints(Waypoint[] waypoints);
    }
}
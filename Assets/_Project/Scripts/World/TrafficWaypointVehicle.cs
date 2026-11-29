using UnityEngine;

namespace EgyptBetweenWorlds.World
{
    /// <summary>
    /// Drives a traffic vehicle along an authored waypoint loop.
    /// Use a kinematic Rigidbody and simple collider for this prototype.
    /// </summary>
    public sealed class TrafficWaypointVehicle : MonoBehaviour
    {
        [SerializeField] private Transform[] route;
        [SerializeField, Min(1f)] private float cruisingSpeed = 8f;
        [SerializeField, Min(0.1f)] private float turnSpeed = 3f;
        [SerializeField, Min(0.1f)] private float reachDistance = 2f;
        [SerializeField] private bool loopRoute = true;
        [SerializeField] private bool pauseAtWaypoints;
        [SerializeField, Min(0f)] private float pauseDuration = 1.5f;

        private int targetIndex;
        private float pauseTimer;

        private void Update()
        {
            if (route == null || route.Length == 0)
                return;

            if (pauseTimer > 0f)
            {
                pauseTimer -= Time.deltaTime;
                return;
            }

            Transform target = route[targetIndex];
            if (target == null)
            {
                Advance();
                return;
            }

            Vector3 direction = target.position - transform.position;
            direction.y = 0f;

            if (direction.magnitude <= reachDistance)
            {
                Advance();
                return;
            }

            Quaternion desiredRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation,
                turnSpeed * Time.deltaTime);
            transform.position += transform.forward * cruisingSpeed * Time.deltaTime;
        }

        private void Advance()
        {
            if (pauseAtWaypoints)
                pauseTimer = pauseDuration;

            if (targetIndex < route.Length - 1)
                targetIndex++;
            else if (loopRoute)
                targetIndex = 0;
            else
                enabled = false;
        }
    }
}

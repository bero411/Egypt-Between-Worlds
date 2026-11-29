using UnityEngine;

namespace EgyptBetweenWorlds.World
{
    /// <summary>
    /// Minimal pedestrian movement for early population tests.
    /// Requires a baked path represented by ordered waypoint Transforms.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PedestrianWaypointWalker : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField, Min(0.1f)] private float walkingSpeed = 1.4f;
        [SerializeField, Min(0.1f)] private float turnSpeed = 6f;
        [SerializeField, Min(0.1f)] private float waypointReachDistance = 0.6f;
        [SerializeField] private bool loop = true;
        [SerializeField] private float gravity = 18f;

        private CharacterController controller;
        private int targetIndex;
        private float verticalSpeed;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (waypoints == null || waypoints.Length == 0 || waypoints[targetIndex] == null)
                return;

            Vector3 toTarget = waypoints[targetIndex].position - transform.position;
            toTarget.y = 0f;

            if (toTarget.magnitude <= waypointReachDistance)
            {
                AdvanceWaypoint();
                return;
            }

            Vector3 direction = toTarget.normalized;
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
                turnSpeed * Time.deltaTime);

            if (controller.isGrounded && verticalSpeed < 0f)
                verticalSpeed = -2f;

            verticalSpeed -= gravity * Time.deltaTime;
            Vector3 movement = direction * walkingSpeed;
            movement.y = verticalSpeed;
            controller.Move(movement * Time.deltaTime);
        }

        private void AdvanceWaypoint()
        {
            if (targetIndex < waypoints.Length - 1)
                targetIndex++;
            else if (loop)
                targetIndex = 0;
            else
                enabled = false;
        }
    }
}

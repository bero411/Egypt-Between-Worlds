using UnityEngine;

namespace EgyptBetweenWorlds.Vehicles
{
    /// <summary>
    /// Lightweight prototype vehicle controller for the first driving test.
    /// Requires a non-kinematic Rigidbody. Tune values per vehicle in the Inspector.
    /// This is an arcade foundation, not a final simulation model.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class ArcadeVehicleController : MonoBehaviour
    {
        [Header("Power")]
        [SerializeField, Min(0f)] private float acceleration = 18f;
        [SerializeField, Min(0f)] private float reverseAcceleration = 9f;
        [SerializeField, Min(1f)] private float maximumForwardSpeed = 28f;
        [SerializeField, Min(1f)] private float maximumReverseSpeed = 10f;
        [SerializeField, Min(0f)] private float brakeStrength = 28f;

        [Header("Handling")]
        [SerializeField, Min(0f)] private float steeringStrength = 5f;
        [SerializeField, Min(0f)] private float lateralGrip = 5f;
        [SerializeField, Min(0f)] private float rollingResistance = 0.6f;

        [Header("Ground check")]
        [SerializeField] private Transform groundCheck;
        [SerializeField, Min(0.1f)] private float groundCheckDistance = 0.7f;
        [SerializeField] private LayerMask groundLayers = ~0;

        private Rigidbody body;
        private float throttle;
        private float steering;
        private bool braking;

        public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;
        public bool IsGrounded { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void Update()
        {
            throttle = Input.GetAxisRaw("Vertical");
            steering = Input.GetAxisRaw("Horizontal");
            braking = Input.GetKey(KeyCode.Space);
        }

        private void FixedUpdate()
        {
            CheckGrounded();

            if (!IsGrounded)
                return;

            Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);
            float forwardSpeed = localVelocity.z;

            if (throttle > 0f && forwardSpeed < maximumForwardSpeed)
                body.AddForce(transform.forward * throttle * acceleration, ForceMode.Acceleration);
            else if (throttle < 0f && forwardSpeed > -maximumReverseSpeed)
                body.AddForce(transform.forward * throttle * reverseAcceleration, ForceMode.Acceleration);

            if (braking)
                body.AddForce(-body.velocity.normalized * brakeStrength, ForceMode.Acceleration);

            float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 4f);
            float direction = forwardSpeed >= 0f ? 1f : -1f;
            body.AddTorque(Vector3.up * (steering * steeringStrength * speedFactor * direction),
                ForceMode.Acceleration);

            Vector3 lateralVelocity = transform.right * Vector3.Dot(body.velocity, transform.right);
            body.AddForce(-lateralVelocity * lateralGrip, ForceMode.Acceleration);

            if (Mathf.Abs(throttle) < 0.01f && !braking)
                body.AddForce(-body.velocity * rollingResistance, ForceMode.Acceleration);
        }

        private void CheckGrounded()
        {
            Vector3 origin = groundCheck != null
                ? groundCheck.position
                : transform.position + Vector3.up * 0.2f;

            IsGrounded = Physics.Raycast(origin, Vector3.down, groundCheckDistance, groundLayers,
                QueryTriggerInteraction.Ignore);
        }

        public void SetDrivingEnabled(bool enabled)
        {
            this.enabled = enabled;
            if (!enabled)
            {
                throttle = 0f;
                steering = 0f;
                braking = false;
            }
        }
    }
}

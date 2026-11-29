using UnityEngine;

namespace EgyptBetweenWorlds.Player
{
    /// <summary>
    /// Basic CharacterController-based movement for the first playable milestone.
    /// Requires a CharacterController component on the same GameObject.
    /// Uses Unity's legacy Input Manager axes (Horizontal, Vertical, Mouse X, Mouse Y).
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float walkSpeed = 4f;
        [SerializeField, Min(0f)] private float runSpeed = 6.5f;
        [SerializeField, Min(0f)] private float jumpHeight = 1.2f;
        [SerializeField, Min(0f)] private float gravity = 20f;

        [Header("Grounding")]
        [SerializeField] private float groundedVerticalSpeed = -2f;

        private CharacterController controller;
        private float verticalSpeed;

        public bool IsGrounded => controller != null && controller.isGrounded;
        public Vector3 HorizontalVelocity { get; private set; }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            Move();
        }

        private void Move()
        {
            float inputX = Input.GetAxisRaw("Horizontal");
            float inputZ = Input.GetAxisRaw("Vertical");

            Vector3 input = new Vector3(inputX, 0f, inputZ);
            input = Vector3.ClampMagnitude(input, 1f);

            Vector3 worldDirection = transform.TransformDirection(input);
            float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

            HorizontalVelocity = worldDirection * speed;

            if (controller.isGrounded)
            {
                if (verticalSpeed < 0f)
                    verticalSpeed = groundedVerticalSpeed;

                if (Input.GetButtonDown("Jump"))
                    verticalSpeed = Mathf.Sqrt(2f * jumpHeight * gravity);
            }

            verticalSpeed -= gravity * Time.deltaTime;

            Vector3 velocity = HorizontalVelocity;
            velocity.y = verticalSpeed;

            controller.Move(velocity * Time.deltaTime);
        }
    }
}

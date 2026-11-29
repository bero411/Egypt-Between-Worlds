using UnityEngine;

namespace EgyptBetweenWorlds.CameraSystem
{
    /// <summary>
    /// Mouse look for the player body and camera pivot.
    /// Attach to the player root and assign a child camera pivot.
    /// </summary>
    public sealed class PlayerLook : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField, Min(0f)] private float sensitivity = 2f;
        [SerializeField] private float minimumPitch = -80f;
        [SerializeField] private float maximumPitch = 80f;
        [SerializeField] private bool lockCursorOnStart = true;

        private float pitch;

        private void Start()
        {
            if (cameraPivot == null)
            {
                Debug.LogError("PlayerLook: Assign a camera pivot in the Inspector.", this);
                enabled = false;
                return;
            }

            if (lockCursorOnStart)
                SetCursorLocked(true);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                SetCursorLocked(false);

            if (Input.GetMouseButtonDown(0))
                SetCursorLocked(true);

            if (Cursor.lockState != CursorLockMode.Locked)
                return;

            float yaw = Input.GetAxis("Mouse X") * sensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

            transform.Rotate(Vector3.up * yaw);

            pitch = Mathf.Clamp(pitch - mouseY, minimumPitch, maximumPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private static void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}

using UnityEngine;

namespace EgyptBetweenWorlds.CameraSystem
{
    /// <summary>
    /// Toggles between two preconfigured camera rigs.
    /// Assign the first-person and third-person camera roots in the Inspector.
    /// Press V to switch modes.
    /// </summary>
    public sealed class CameraModeSwitcher : MonoBehaviour
    {
        public enum CameraMode
        {
            FirstPerson,
            ThirdPerson
        }

        [Header("Camera rigs")]
        [SerializeField] private GameObject firstPersonRig;
        [SerializeField] private GameObject thirdPersonRig;
        [SerializeField] private CameraMode startingMode = CameraMode.ThirdPerson;

        [Header("Input")]
        [SerializeField] private KeyCode switchKey = KeyCode.V;

        public CameraMode CurrentMode { get; private set; }

        private void Awake()
        {
            if (firstPersonRig == null || thirdPersonRig == null)
            {
                Debug.LogError("CameraModeSwitcher: Assign both camera rigs in the Inspector.", this);
                enabled = false;
                return;
            }

            if (firstPersonRig == thirdPersonRig)
            {
                Debug.LogError("CameraModeSwitcher: The two camera rigs must be different objects.", this);
                enabled = false;
                return;
            }

            SetMode(startingMode);
        }

        private void Update()
        {
            if (Input.GetKeyDown(switchKey))
            {
                SetMode(CurrentMode == CameraMode.FirstPerson
                    ? CameraMode.ThirdPerson
                    : CameraMode.FirstPerson);
            }
        }

        public void SetMode(CameraMode mode)
        {
            CurrentMode = mode;

            if (firstPersonRig != null)
                firstPersonRig.SetActive(mode == CameraMode.FirstPerson);

            if (thirdPersonRig != null)
                thirdPersonRig.SetActive(mode == CameraMode.ThirdPerson);
        }
    }
}

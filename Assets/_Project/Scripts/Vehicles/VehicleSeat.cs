using UnityEngine;
using EgyptBetweenWorlds.Interaction;
using EgyptBetweenWorlds.Player;
using EgyptBetweenWorlds.CameraSystem;

namespace EgyptBetweenWorlds.Vehicles
{
    /// <summary>
    /// Connects an interactable vehicle to a player and swaps their camera roots.
    /// Add to the vehicle root, then assign the seat, exit point and camera objects.
    /// </summary>
    public sealed class VehicleSeat : MonoBehaviour, IInteractable
    {
        [Header("Vehicle")]
        [SerializeField] private ArcadeVehicleController vehicleController;
        [SerializeField] private Transform driverSeat;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private GameObject vehicleCameraRoot;

        [Header("Player camera")]
        [SerializeField] private GameObject playerCameraRoot;

        [Header("Controls")]
        [SerializeField] private KeyCode exitVehicleKey = KeyCode.F;

        private GameObject currentDriver;
        private CharacterController characterController;
        private PlayerController playerController;
        private PlayerLook playerLook;

        public string InteractionPrompt => currentDriver == null
            ? "Press E to enter vehicle"
            : (currentDriver != null ? "Press F to exit vehicle" : string.Empty);

        private void Update()
        {
            if (currentDriver != null && Input.GetKeyDown(exitVehicleKey))
                ExitVehicle();
        }

        private void Awake()
        {
            if (vehicleController == null)
                vehicleController = GetComponent<ArcadeVehicleController>();

            if (vehicleController != null)
                vehicleController.SetDrivingEnabled(false);

            if (vehicleCameraRoot != null)
                vehicleCameraRoot.SetActive(false);
        }

        public void Interact(GameObject actor)
        {
            if (currentDriver == null)
                EnterVehicle(actor);
            else if (currentDriver == actor)
                ExitVehicle();
        }

        private void EnterVehicle(GameObject actor)
        {
            if (actor == null || driverSeat == null || vehicleController == null ||
                playerCameraRoot == null || vehicleCameraRoot == null)
            {
                Debug.LogWarning("VehicleSeat is missing a required reference.", this);
                return;
            }

            characterController = actor.GetComponent<CharacterController>();
            playerController = actor.GetComponent<PlayerController>();
            playerLook = actor.GetComponent<PlayerLook>();

            if (characterController == null || playerController == null)
            {
                Debug.LogWarning("Vehicle entry requires CharacterController and PlayerController.", actor);
                return;
            }

            currentDriver = actor;
            characterController.enabled = false;
            playerController.enabled = false;

            if (playerLook != null)
                playerLook.enabled = false;

            actor.transform.SetParent(driverSeat);
            actor.transform.localPosition = Vector3.zero;
            actor.transform.localRotation = Quaternion.identity;

            playerCameraRoot.SetActive(false);
            vehicleCameraRoot.SetActive(true);
            vehicleController.SetDrivingEnabled(true);
        }

        private void ExitVehicle()
        {
            if (currentDriver == null || exitPoint == null)
            {
                Debug.LogWarning("Vehicle exit point is not assigned.", this);
                return;
            }

            vehicleController.SetDrivingEnabled(false);
            vehicleCameraRoot.SetActive(false);

            currentDriver.transform.SetParent(null);
            currentDriver.transform.SetPositionAndRotation(exitPoint.position, exitPoint.rotation);

            playerCameraRoot.SetActive(true);
            characterController.enabled = true;
            playerController.enabled = true;

            if (playerLook != null)
                playerLook.enabled = true;

            currentDriver = null;
            characterController = null;
            playerController = null;
            playerLook = null;
        }
    }
}

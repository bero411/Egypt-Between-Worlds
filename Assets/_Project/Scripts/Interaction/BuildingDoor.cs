using UnityEngine;
using EgyptBetweenWorlds.Interaction;

namespace EgyptBetweenWorlds.World
{
    /// <summary>
    /// Prototype doorway that moves the player between two authored doorway markers.
    /// Use separate scene areas or interior rooms; this component does not stream scenes.
    /// </summary>
    public sealed class BuildingDoor : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform outsidePoint;
        [SerializeField] private Transform insidePoint;
        [SerializeField] private bool playerStartsInside;
        [SerializeField] private string enterPrompt = "Press E to enter";
        [SerializeField] private string exitPrompt = "Press E to leave";

        private bool playerInside;

        public string InteractionPrompt => playerInside ? exitPrompt : enterPrompt;

        private void Awake()
        {
            playerInside = playerStartsInside;
        }

        public void Interact(GameObject actor)
        {
            if (actor == null)
                return;

            Transform destination = playerInside ? outsidePoint : insidePoint;
            if (destination == null)
            {
                Debug.LogWarning("BuildingDoor: Assign both inside and outside points.", this);
                return;
            }

            CharacterController controller = actor.GetComponent<CharacterController>();
            bool wasEnabled = controller != null && controller.enabled;

            if (wasEnabled)
                controller.enabled = false;

            actor.transform.SetPositionAndRotation(destination.position, destination.rotation);

            if (wasEnabled)
                controller.enabled = true;

            playerInside = !playerInside;
        }
    }
}

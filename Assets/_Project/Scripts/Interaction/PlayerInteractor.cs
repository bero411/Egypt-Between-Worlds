using UnityEngine;

namespace EgyptBetweenWorlds.Interaction
{
    /// <summary>Simple camera-centred interaction scanner. Press E to interact.</summary>
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField, Min(0.5f)] private float interactionDistance = 3f;
        [SerializeField] private LayerMask interactionLayers = ~0;
        [SerializeField] private KeyCode interactKey = KeyCode.E;

        public string CurrentPrompt { get; private set; }

        private IInteractable currentTarget;

        private void Update()
        {
            currentTarget = FindTarget();
            CurrentPrompt = currentTarget != null ? currentTarget.InteractionPrompt : string.Empty;

            if (currentTarget != null && Input.GetKeyDown(interactKey))
                currentTarget.Interact(transform.root.gameObject);
        }

        private IInteractable FindTarget()
        {
            if (viewCamera == null)
                return null;

            Ray ray = new Ray(viewCamera.transform.position, viewCamera.transform.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactionLayers,
                    QueryTriggerInteraction.Ignore))
                return null;

            MonoBehaviour[] behaviours = hit.collider.GetComponentsInParent<MonoBehaviour>();
            foreach (MonoBehaviour behaviour in behaviours)
            {
                if (behaviour is IInteractable interactable)
                    return interactable;
            }

            return null;
        }
    }
}

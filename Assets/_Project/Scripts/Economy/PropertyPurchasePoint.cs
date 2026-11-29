using UnityEngine;
using EgyptBetweenWorlds.Interaction;

namespace EgyptBetweenWorlds.Economy
{
    public sealed class PropertyPurchasePoint : MonoBehaviour, IInteractable
    {
        [SerializeField] private string propertyName = "Coastal Apartment";
        [SerializeField, Min(1)] private int askingPrice = 25000;
        [SerializeField] private PlayerWallet wallet;

        public bool IsOwned { get; private set; }
        public string InteractionPrompt => IsOwned
            ? propertyName + " — owned"
            : "Press E to buy " + propertyName + " ($" + askingPrice.ToString("N0") + ")";

        public void Interact(GameObject actor)
        {
            if (IsOwned) return;
            if (wallet == null && actor != null) wallet = actor.GetComponent<PlayerWallet>();
            if (wallet == null)
            {
                Debug.LogWarning("PropertyPurchasePoint: No PlayerWallet found.", this);
                return;
            }
            if (!wallet.TrySpend(askingPrice))
            {
                Debug.Log("Not enough money to purchase " + propertyName + ".", this);
                return;
            }
            IsOwned = true;
            Debug.Log("Purchased property: " + propertyName, this);
        }
    }
}

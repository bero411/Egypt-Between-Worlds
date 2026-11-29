using UnityEngine;
using EgyptBetweenWorlds.Interaction;
using EgyptBetweenWorlds.Gameplay;

namespace EgyptBetweenWorlds.Economy
{
    public sealed class JobPayout : MonoBehaviour, IInteractable
    {
        [SerializeField] private string jobName = "Delivery Shift";
        [SerializeField, Min(1)] private int payout = 750;
        [SerializeField] private ObjectiveSequence objectiveSequence;
        [SerializeField] private PlayerWallet wallet;

        private bool paidForCurrentCompletion;

        public string InteractionPrompt => objectiveSequence != null && objectiveSequence.IsComplete &&
                                           !paidForCurrentCompletion
            ? "Press E to collect " + jobName + " pay ($" + payout.ToString("N0") + ")"
            : jobName + " — complete the shift first";

        public void Interact(GameObject actor)
        {
            if (objectiveSequence == null || !objectiveSequence.IsComplete || paidForCurrentCompletion)
                return;
            if (wallet == null && actor != null) wallet = actor.GetComponent<PlayerWallet>();
            if (wallet == null)
            {
                Debug.LogWarning("JobPayout: PlayerWallet reference is missing.", this);
                return;
            }
            wallet.AddMoney(payout);
            paidForCurrentCompletion = true;
            Debug.Log("Collected $" + payout.ToString("N0") + " for " + jobName + ".", this);
        }

        public void StartNextShift()
        {
            paidForCurrentCompletion = false;
            if (objectiveSequence != null) objectiveSequence.Begin();
        }
    }
}

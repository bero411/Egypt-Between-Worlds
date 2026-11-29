namespace EgyptBetweenWorlds.Interaction
{
    /// <summary>Implemented by world objects the player can interact with.</summary>
    public interface IInteractable
    {
        string InteractionPrompt { get; }
        void Interact(UnityEngine.GameObject actor);
    }
}

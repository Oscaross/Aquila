/// <summary>
/// A highlightable object that can be left clicked/hold left clicked to perform some action is IInteractable.
/// </summary>

public interface IInteractable
{
    /// <summary>
    /// Can Interact() legally fire on this object at this instant?
    /// </summary>
    bool CanInteract { get; }
    /// <summary>
    /// How long should click be held before the Interact() function actually fires? 0 for no-hold interactions.
    /// </summary>
    float HoldSeconds { get; }
    /// <summary>
    /// The function that fires once interaction is confirmed.
    /// </summary>
    void Interact();
}

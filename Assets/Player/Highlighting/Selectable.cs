using UnityEngine;

/// <summary>
/// Add a Selectable component to any prefab/GameObject that you wish to be selectable using the hover and highlight system.
/// </summary>

public class Selectable : MonoBehaviour
{
    public IInteractable Interactable { get; private set; }
}

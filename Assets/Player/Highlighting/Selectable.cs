using System;
using UnityEngine;

/// <summary>
/// Add a Selectable component to any prefab/GameObject that you wish to be selectable using the hover and highlight system.
/// Automatically adds the Selectable layer onto all child components with a Collider2D attached to them for highlighting.
/// </summary>

public class Selectable : MonoBehaviour
{
    public IInteractable Interactable { get; private set; }

    private void Reset() => ApplyLayer();

    private void Awake() => Interactable = GetComponent<IInteractable>();

    // Automatically search for Collider2D components on the object and the children, and changes them all to the "Selectable" layer so that they get highlighted properly.
    private void ApplyLayer()
    {
        int layer = LayerMask.NameToLayer("Selectable");

        foreach (var col in GetComponentsInChildren<Collider2D>(true))
        {
            var go = col.gameObject;
            if (go.layer == 0) go.layer = layer; // only replace the default layer which is 0
            else if (go.layer != layer) Debug.LogWarning($"{go.name} is already on layer {LayerMask.LayerToName(go.layer)} (non-default) so the Selectable layer was not applied to it. This object will not highlight properly! Either this is intentional, or you need to manually change the layer to the Selectable layer.");
        }
    }
}

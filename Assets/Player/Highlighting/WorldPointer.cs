using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Lives on the player, and is how they highlight, select and fire actions relating to the world.
/// For example, hovering a tree to highlight it, then left clicking to mark it for destruction.
/// </summary>

public class WorldPointer : MonoBehaviour
{
    [SerializeField] private InputActionReference interact;
    // The object that the raycast uses to detect valid targets
    private ContactFilter2D filter;
    // The colliders that our pointer is currently hitting, irrespective of depth, assigned here so we don't malloc each frame
    private readonly List<Collider2D> hits = new();
    
    public event Action<Selectable> Interacted;
    
    [CanBeNull] private Selectable hovered;
    private readonly HoldTimer hold = new();

    private Camera cam;

    private void Awake()
    {
        cam = Camera.main;
        
        filter.SetLayerMask(LayerMask.GetMask("Selectable"));
        filter.useTriggers = true; // default filter ignores trigger colliders
    }

    private void OnEnable()
    {
        interact.action.started += OnPress;
        interact.action.canceled += OnRelease;
    }

    private void OnDisable()
    {
        interact.action.started -= OnPress;
        interact.action.canceled -= OnRelease;
        hold.Cancel();
        SetHovered(null);
    }

    private void Update()
    {
        // TODO: this'll clash with combat mode so we will need a better system to this in the future
        
        // only show highlights if we're in build mode
        if (!interact.action.enabled)
        {
            if (hovered)
            {
                Highlighter.Unhighlight(hovered.gameObject, this);
                hovered = null;
            }

            return;
        }
        
        SetHovered(Pick());
        if (hold.IsHolding && !CanUseHovered()) hold.Cancel();
        
        hold.Tick(Time.deltaTime);
    }

    private Selectable Pick()
    {
        if (Pointer.current == null || !cam) return null;
        
        Vector2 screenPos = Pointer.current.position.ReadValue();
        Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);

        Physics2D.OverlapPoint(worldPos, filter, hits);
        Selectable best = null;
        float bestDx = float.MaxValue;
        
        foreach (var hit in hits)
        {
            var selectable = hit.GetComponentInParent<Selectable>();
            
            if (!selectable) continue; // not selectable so not interested

            float dx = Mathf.Abs(worldPos.x - selectable.transform.position.x);
            
            if (bestDx > dx)
            {
                best = selectable;
                bestDx = dx;
            }
        }

        return best;
    }

    private bool CanUseHovered() => hovered && hovered.Interactable is { CanInteract: true }; // swanky C# called a pattern, basically I'm checking the interactable is non-null and CanInteract is true

    private void SetHovered(Selectable next)
    {
        if (next == hovered) return;
        
        hold.Cancel(); // target changed so hold on old one is void
        
        if (hovered) Highlighter.Unhighlight(hovered.gameObject, this);
        hovered = next;
        if (hovered) Highlighter.Highlight(hovered.gameObject, this);
    }

    private void OnPress(InputAction.CallbackContext _)
    {
        SetHovered(Pick());
        if (!CanUseHovered()) return;
        
        hold.Begin(hovered!.Interactable.HoldSeconds, Complete);
    }

    private void OnRelease(InputAction.CallbackContext _) => hold.Cancel();

    private void Complete()
    {
        hovered!.Interactable.Interact();
        Interacted?.Invoke(hovered);
    }
}

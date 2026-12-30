using System;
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
    
    public event Action<Selectable> Interacted;

    [CanBeNull] private Selectable hovered;
    private readonly HoldTimer hold = new();

    private Camera cam;

    private void Awake() => cam = Camera.main; 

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
        SetHovered(Pick());
        hold.Tick(Time.deltaTime);
    }

    private Selectable Pick()
    {
        Vector2 screenPos = Pointer.current.position.ReadValue();
        Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);
        
        // Collider2D hit = Physics2D.OverlapPoint(worldPos, )
        return null;
    }

    private void SetHovered(Selectable next)
    {
        
    }

    private void OnPress(InputAction.CallbackContext _)
    {
        
    }

    private void OnRelease(InputAction.CallbackContext _)
    {
        
    }

    private void Complete()
    {
        
    }
}

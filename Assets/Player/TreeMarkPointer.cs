using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Enables a player to mark trees using their cursor.
/// </summary>

public class TreeMarkPointer : MonoBehaviour
{
    private Camera cam;
    private FellableTree selectedTree;
    [SerializeField] private InputActionReference markTree;
    
    private void Awake()
    {
        cam = Camera.main;
    }

    private void OnEnable()
    {
        markTree.action.Enable();
        markTree.action.performed += OnMarkTree;
    }

    private void OnDisable()
    {
        markTree.action.Disable();
        markTree.action.performed -= OnMarkTree;

    }

    private void OnMarkTree(InputAction.CallbackContext ctx)
    {
        if (selectedTree) selectedTree.MarkForFelling();
    }

    private void LateUpdate()
    {
        if (Pointer.current == null)
        {
            Debug.LogError("No mouse/pointer device is currently connected!");
            return;
        }

        if (cam == null)
        {
            Debug.LogError("No camera exists.");
            return;
        }
        
        Vector2 screenPos = Pointer.current.position.ReadValue();
        Vector3 worldPos = cam.ScreenToWorldPoint(screenPos);

        Collider2D hit = Physics2D.OverlapPoint(worldPos, LayerMask.GetMask("Selectable"));
        var tree = hit ? hit.GetComponentInParent<FellableTree>() : null;

        if (tree)
        {
            if (selectedTree && tree != selectedTree)
            {
                Highlighter.Unhighlight(selectedTree.gameObject, selectedTree);
            }
            
            Highlighter.Highlight(tree.gameObject, tree);
            selectedTree = tree;
        }
        else
        {
            if (selectedTree) Highlighter.Unhighlight(selectedTree.gameObject, selectedTree); // we're not mousing over any tree, so remove the old highlight
            selectedTree = null;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Enables the highlighting and un-highlighting of assets in the scene view as the player mouses over them/selects them in various modes.
/// Static singleton Highlighter.Instance is used for all highlighting.
/// </summary>

public class Highlighter : MonoBehaviour
{
    public static Highlighter Instance { get; private set; }

    [Tooltip("The sillhouette shader that tints sprites to the correct highlighted shade.")]
    [SerializeField] private Material outlineMaterial;

    [SerializeField] private Color defaultColour;

    private static readonly Vector2[] Offsets = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

    private class Outline
    {
        public GameObject root;
        public Color colour;
        public readonly List<SpriteRenderer> copies = new();
        public readonly HashSet<object> owners = new();
    }

    private readonly Dictionary<GameObject, Outline> active = new();
    private readonly List<SpriteRenderer> partBuffer = new(); // we allocate this memory once, then use it to fetch all the SpriteRenderers of each target

    private void Awake() => Instance = this;
    
    /// <summary>
    /// Draws an outline around the target GameObject of colour "colour" or the default colour, specified in the Highlighter class.
    /// </summary>
    /// <param name="target">The GameObject to draw an outline around.</param>
    /// <param name="owner">The instance/script that owns this GameObject.</param>
    /// <param name="colour">The colour to make the highlight, null for the default colour.</param>
    public static void Highlight(GameObject target, object owner, Color? colour = null)
    {
        if (!target || !Instance) return;
        // check if we already have this outline
        if (!Instance.active.TryGetValue(target, out var o))
        {
            // if not, create a new one and make it a child of the Highlighter object
            o = new Outline { root = new GameObject($"Outline @ {target.name}") };
            o.root.transform.SetParent(Instance.transform, false);
            Instance.active[target] = o;
        }

        o.colour = colour ?? Instance.defaultColour;
        o.owners.Add(owner);
    }
    
    /// <summary>
    /// Removes the outline from a target GameObject that is highlighted.
    /// </summary>
    /// <param name="target">The GameObject to unhighlight. If this GameObject isn't already highlighted, this function just ignores the call.</param>
    /// <param name="owner">The instance/script that owns this GameObject.</param>
    public static void Unhighlight(GameObject target, object owner)
    {
        if (!target || !Instance || !Instance.active.TryGetValue(target, out var o)) return;
        o.owners.Remove(owner);
        if (o.owners.Count == 0) Instance.Remove(target, o);
    }
    
    /// <summary>
    /// Returns whether this GameObject is highlighted or not.
    /// </summary>
    /// <param name="target">The GameObject to check if there is a highlighted outline around.</param>
    /// <returns>True if highlighted, false otherwise.</returns>
    public static bool IsHighlighted(GameObject target) =>
        Instance && target && Instance.active.ContainsKey(target);
    
    private readonly List<KeyValuePair<GameObject, Outline>> iterBuffer = new(); // copy the list since we may mutate Active when we call Remove()
    
    private void LateUpdate()
    {
        iterBuffer.Clear();
        iterBuffer.AddRange(active);
        
        foreach (var (target, o) in iterBuffer)
        {
            if (!target) { Remove(target, o); continue; } // target was destroyed so we no longer want to update its position/highlight
            Sync(target, o);
        }
    }
    
    // Rebuild the target from its current state.
    void Sync(GameObject target, Outline o)
    {
        target.GetComponentsInChildren(false, partBuffer); // rather than re-allocating a new List<SpriteRenderer> each time, this buffer just gets cleared and refilled each time we're looking at a different target/list of renderers!
        partBuffer.RemoveAll(sr => !sr.enabled || !sr.sprite);

        int needed = partBuffer.Count * Offsets.Length;
        while (o.copies.Count < needed) o.copies.Add(NewCopy(o.root.transform));

        int lowest = int.MaxValue;
        foreach (var p in partBuffer) lowest = Mathf.Min(lowest, p.sortingOrder);

        int i = 0;
        foreach (var part in partBuffer)
        {
            foreach (var off in Offsets)
            {
                var c = o.copies[i++];
                c.enabled = true;
                c.sprite = part.sprite;
                c.flipX = part.flipX;
                c.flipY = part.flipY;
                c.color = o.colour;
                c.sortingLayerID = part.sortingLayerID;
                c.sortingOrder = lowest - 1;
                c.transform.SetPositionAndRotation(
                    part.transform.position + (Vector3)(off / GlobalConstants.PixelsPerUnit), 
                    part.transform.rotation);
                c.transform.localScale = part.transform.lossyScale;
            }
        }

        for (; i < o.copies.Count; i++) o.copies[i].enabled = false;
    }
    
    SpriteRenderer NewCopy(Transform parent)
    {
        var go = new GameObject("OutlineCopy");
        go.transform.SetParent(parent, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sharedMaterial = outlineMaterial;
        return sr;
    }
    
    void Remove(GameObject target, Outline o)
    {
        Destroy(o.root);
        active.Remove(target);
    }
}

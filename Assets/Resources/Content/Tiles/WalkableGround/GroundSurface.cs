using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Wires our GroundProfile data object from the parsed heightmap layer into a physical collider that is used in the game.
/// </summary>

[ExecuteAlways]
[RequireComponent(typeof(EdgeCollider2D))]
public class GroundSurface : MonoBehaviour
{
    public GroundProfile profile;

    private void OnEnable()
    {
        if (!profile) return;
        GetComponent<EdgeCollider2D>().SetPoints(new List<Vector2>(profile.points));
    }
    
    // auto-wires the profile into the asset when it gets created by the import:
    #if UNITY_EDITOR
    private void OnValidate()
    {
        if (profile) return;
        var sr = GetComponentInChildren<SpriteRenderer>();
        if (!sr || !sr.sprite) return;

        string path = UnityEditor.AssetDatabase.GetAssetPath(sr.sprite);
        profile = UnityEditor.AssetDatabase.LoadAssetAtPath<GroundProfile>(path);
        if (profile) UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}

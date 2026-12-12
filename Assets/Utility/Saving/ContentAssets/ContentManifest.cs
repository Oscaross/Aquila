using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ContentManifest : ScriptableObject
{
    public List<ContentAsset> assets = new();

#if UNITY_EDITOR
    [ContextMenu("Rebuild")] 
    public void Rebuild()
    {
        assets = UnityEditor.AssetDatabase.FindAssets("t:ContentAsset")
            .Select(g => UnityEditor.AssetDatabase.LoadAssetAtPath<ContentAsset>(
                UnityEditor.AssetDatabase.GUIDToAssetPath(g)))
            .ToList();
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
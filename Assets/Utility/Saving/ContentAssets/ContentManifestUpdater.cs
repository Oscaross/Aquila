#if UNITY_EDITOR
using System.Linq;
using UnityEditor;

/// <summary>
/// Automatically registers the content manifest of a new "ContentAsset" object when we create it, preventing us from having to manually move them around in the registry
/// or put everything under the "Resources" directory, so ContentAssets can live anywhere in the filesystem.
/// </summary>

class ContentManifestUpdater : AssetPostprocessor
{
    static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        bool contentChanged = imported.Concat(moved)
            .Any(p => typeof(ContentAsset).IsAssignableFrom(AssetDatabase.GetMainAssetTypeAtPath(p)));

        if (contentChanged || deleted.Length > 0) // can't check a deleted asset's type, so rebuild on any delete
        {
            var guid = AssetDatabase.FindAssets("t:ContentManifest").FirstOrDefault();
            if (guid == null) return;
            var manifest = AssetDatabase.LoadAssetAtPath<ContentManifest>(AssetDatabase.GUIDToAssetPath(guid));
            manifest.Rebuild();
            AssetDatabase.SaveAssetIfDirty(manifest);
        }
    }
}
#endif
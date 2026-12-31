#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Automatically registers new "ContentAsset" objects in the content manifest, preventing us from having to manually move them around in the registry
/// or put everything under the "Resources" directory, so ContentAssets can live anywhere in the filesystem.
///
/// The manifest is checked at three points:
///   1. Just after any .asset file is added, changed, moved or deleted. We wait until the import has finished, because asking Unity for its assets in the middle of one can miss the new files.
///   2. When the editor opens or scripts recompile, which catches files that were added while Unity was closed.
///   3. When Play is pressed, so the game never starts with an out of date manifest.
/// It is only saved if something was actually added or removed, so it won't show up as a change in git for no reason.
/// </summary>

class ContentManifestUpdater : AssetPostprocessor
{
    private static bool _checkQueued;

    [InitializeOnLoadMethod]
    private static void OnEditorLoad()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        QueueCheck();
    }

    private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        if (imported.Concat(deleted).Concat(moved).Any(p => p.EndsWith(".asset"))) QueueCheck();
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange change)
    {
        if (change == PlayModeStateChange.ExitingEditMode) UpdateManifest();
    }

    private static void QueueCheck()
    {
        if (_checkQueued) return; // one check covers however many files arrived together
        _checkQueued = true;
        EditorApplication.delayCall += RunQueuedCheck;
    }

    private static void RunQueuedCheck()
    {
        _checkQueued = false;

        if (EditorApplication.isUpdating || EditorApplication.isCompiling)
        {
            QueueCheck(); // Unity is still busy importing, so try again next time round
            return;
        }

        UpdateManifest();
    }

    private static void UpdateManifest()
    {
        var manifest = Resources.Load<ContentManifest>("ContentManifest"); // the same one that ContentRegistry reads
        if (manifest == null) return;

        List<ContentAsset> found = AssetDatabase.FindAssets("t:ContentAsset")
            .Select(g => AssetDatabase.LoadAssetAtPath<ContentAsset>(AssetDatabase.GUIDToAssetPath(g)))
            .Where(a => a != null)
            .Distinct()
            .ToList();

        if (found.Count == 0) return; // never wipe the manifest just because Unity isn't ready yet

        int before = manifest.assets.Count;
        if (before == found.Count && new HashSet<ContentAsset>(manifest.assets).SetEquals(found)) return; // already up to date

        manifest.assets = found;
        EditorUtility.SetDirty(manifest);
        AssetDatabase.SaveAssetIfDirty(manifest);
        Debug.Log($"Content manifest updated: {before} assets before, {found.Count} now.");
    }
}
#endif

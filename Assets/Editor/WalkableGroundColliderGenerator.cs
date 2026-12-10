using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEditor;
using UnityEditor.U2D.Aseprite;
using UnityEngine;

/// <summary>
/// Takes in a ground asset and generates the corresponding collider for that ground asset. Does this by looking for a "Collider" layer, reading the highest pixel as a "heightmap" then creating a continuous collider across the mesh between those values.
/// </summary>

public class WalkableGroundColliderGenerator : AssetPostprocessor
{
    private const string ColliderLayer = "Collider"; // the name that layers have to be recognised as requiring this collider

    public override uint GetVersion() => 1; // change when this logic is changed so existing colliders auto-refresh

    void OnPreprocessAsset()
    {
        if (assetImporter is not AsepriteImporter ase) return;
        
        ase.includeHiddenLayers = false; // stop the collider layer from being seen
        ase.OnPostAsepriteImport += GenerateCollider; // subscribe to this asset import
    }

    static void GenerateCollider(AsepriteImporter.ImportEventArgs args)
    {
        using var file = AsepriteReader.ReadFile(args.importer.assetPath);
        int colliderLayer = FindLayerIndex(file, ColliderLayer);
        if (colliderLayer < 0) return; // no "Collider" layer was found so no collider mesh should be made

        CellChunk cell = null;
        foreach (var chunk in file.frameData[0].chunks)
        {
            if (chunk is CellChunk c && c.layerIndex == colliderLayer)
            {
                cell = c;
                break;
            }
        }

        if (cell == null)
        {
            return;
        }

        NativeArray<Color32> img = cell.image;
        int[] heightmap = new int[file.width];
        Array.Fill(heightmap, -1);
        var raw = new List<Vector2>(file.width);
        
        for (int col = 0; col < cell.width; col++)
        {
            int foundRow = -1;

            for (int row = 0; row < cell.height; row++) 
            {
                if (img[row * cell.width + col].a > 0) { foundRow = row; break; }
            }

            if (foundRow < 0)
            {
                args.context.LogImportError($"{args.importer.assetPath}: column {cell.posX + col} has no collider pixel");
                return;
            }

            int canvasX = cell.posX + col;
            int canvasY = cell.posY + foundRow;
            heightmap[canvasX] = file.height - canvasY; // surface height in pixels, measured from the bottom

            float localX = (canvasX + 0.5f) / GlobalConstants.PixelsPerUnit;
            float localY = heightmap[canvasX] / GlobalConstants.PixelsPerUnit;
            
            raw.Add(new Vector2(localX, localY));
        }

        var points = new List<Vector2>();
        
        raw.Insert(0, new Vector2(0f, heightmap[0] / GlobalConstants.PixelsPerUnit));
        raw.Add(new Vector2(file.width / GlobalConstants.PixelsPerUnit, heightmap[file.width - 1] / GlobalConstants.PixelsPerUnit));
        
        LineUtility.Simplify(raw, 0.75f / GlobalConstants.PixelsPerUnit, points);

        var profile = ScriptableObject.CreateInstance<GroundProfile>();
        profile.heights = heightmap;
        profile.points = points.ToArray();
        
        profile.name = "GroundProfile";
        args.context.AddObjectToAsset("GroundProfile", profile);
    }
    
    // Searches for the "Collider" layer in the imported asset
    static int FindLayerIndex(AsepriteFile file, string layerName)
    {
        int idx = 0;
        foreach (var chunk in file.frameData[0].chunks)
        {
            if (chunk is LayerChunk layer)
            {
                if (layer.name == layerName)
                {
                    return idx;
                }
                idx++;
            }
        }

        return -1;
    }
}

using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEditor;
using UnityEditor.U2D.Aseprite;
using UnityEngine;

/// <summary>
/// Takes in a ground asset and generates the corresponding collider for that ground asset. Does this by looking for a "Path" layer, reading the highest pixel as a "heightmap" then creating a continuous collider across the mesh between those values.
/// </summary>

public class WalkableGroundColliderGenerator : AssetPostprocessor
{ 
    private const float WalkPivot = 0.65f; // the fraction up between the [min, max] pixel in the collider layer that entities walking along this layer are positioned at
    private const int SensibleThicknessWorldUnits = 4;
    
    public override uint GetVersion() => 2; // change when this logic is changed so existing colliders auto-refresh

    void OnPreprocessAsset()
    {
        if (assetImporter is not AsepriteImporter ase) return;
        
        ase.includeHiddenLayers = false; // stop the collider layer from being seen
        ase.OnPostAsepriteImport -= GenerateCollider;
        ase.OnPostAsepriteImport += GenerateCollider; // subscribe to this asset import
    }

    static void GenerateCollider(AsepriteImporter.ImportEventArgs args)
    {
        using var file = AsepriteReader.ReadFile(args.importer.assetPath);
        int colliderLayer = FindLayerIndex(file, GlobalConstants.PathHeightmapGeneratorLayerName);
        if (colliderLayer < 0) return; 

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
            int min = int.MaxValue;
            int max = int.MinValue;

            for (int row = 0; row < cell.height; row++)
            {
                if (img[row * cell.width + col].a == 0) continue;

                if (row < min) min = row;
                if (row > max) max = row;
            }
            
            // loop covers cell.width columns => if drawn band doesn't reach both canvas edges, these columns stay -1
            // for (int x = 0; x < file.width; x++)
            //     if (heightmap[x] < 0)
            //     {
            //         args.context.LogImportError($"{args.importer.assetPath}: no path pixel in column {x}");
            //         return;
            //     }

            if (min == int.MaxValue || max == int.MinValue)
            {
                args.context.LogImportError($"{args.importer.assetPath}: column {cell.posX + col} has no collider pixel");
                return;
            }

            int thicknessWu = Mathf.CeilToInt((max - min) / GlobalConstants.PixelsPerUnit);
            
            if (thicknessWu > SensibleThicknessWorldUnits)
            {
                args.context.LogImportError($"{args.importer.assetPath}: thickness of {thicknessWu} world units exceeds recommended thickness of {SensibleThicknessWorldUnits} world units in its path layer. Are you sure there are no stray pixels on the layer that are being mistaken for path?");
                return;
            }

            int generatedY = Mathf.RoundToInt(Mathf.Lerp(max, min, WalkPivot)); // aseprite stores rows top to bottom, so max => min is correct direction

            int canvasX = cell.posX + col;
            int canvasY = cell.posY + generatedY;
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
    
    // Searches for the heightmap layer in the imported asset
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

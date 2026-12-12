using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Responsible for selecting pseudorandom background and foreground tiles, as well as decorative asset placement after the location of all zones has been determined.
/// </summary>

public class WorldGenerator : MonoBehaviour
{
    /// <summary>
    /// We spawn all tile components beneath each of these "root" objects. 
    /// </summary>
    
    [SerializeField] private Transform groundRoot;
    [SerializeField] private Transform nearBackgroundRoot;
    [SerializeField] private Transform midBackgroundRoot;
    
    private Legion legion;
    private BackgroundGenerator generator;

    private readonly List<(GameObject go, Tile tile)> spawnedTiles = new();

    private GroundSurface[] groundBySlot;
    
    [Tooltip("Game balance for forests such as tree health or minimum tree separation.")]
    [SerializeField] private ForestryBalance forestryBalance;
    [Tooltip("")]
    [SerializeField] private SpeciesPreset[] presets;
    
    private void Awake() 
    {
        legion = GetComponentInParent<Legion>();
        generator = GetComponent<BackgroundGenerator>();
    }

    private void OnEnable()
    {
        GameSession.WhenWorldReady(Generate); // when the world is ready - paint it!
    }

    private void Generate()
    {
        GenerateGround();
        GenerateBackgrounds();
        GenerateForests();
    }

    private void GenerateGround()
    {
        GenerateTilemapFor(TileLayer.Ground, groundRoot);
        
        // Scan through the placed ground tiles, and register them in order
        var b = legion.ZoneManager.WorldBounds;
        groundBySlot = new GroundSurface[Mathf.RoundToInt(b.width / GlobalConstants.TileWidthWorldUnits)];

        foreach (var (go, tile) in spawnedTiles.Where(t => t.tile.layer == TileLayer.Ground))
        {
            int first = Mathf.RoundToInt((go.transform.position.x - b.xMin) / GlobalConstants.TileWidthWorldUnits);
            var surface = go.GetComponent<GroundSurface>();
            for (int k = 0; k < tile.width; k++) groundBySlot[first + k] = surface;
        }
    }

    private void GenerateBackgrounds()
    {
        // Spawn the epic background for the main level (index = 0)
        generator.SpawnEpicBackground(0);
    }

    private void GenerateForests()
    {
        TreeSpeciesTypeWeight[][] presetsWeights = new TreeSpeciesTypeWeight[presets.Length][];

        for (int i = 0; i < presets.Length; i++)
        {
            presetsWeights[i] = presets[i].weights;
        }
        
        foreach (var forest in legion.ZoneManager.GetAllZones().Where(z => z.Type == ZoneType.Forest))
        {
            ForestGenerator.GenerateForest((ForestZone) forest, 0.5f, presetsWeights, forestryBalance);
        }
    }
    
    public float GetYPosAt(float xPos)
    {
        if (groundBySlot == null) return 0f; // world not generated yet

        var b = legion.ZoneManager.WorldBounds;
        int slot = Mathf.Clamp(Mathf.FloorToInt((xPos - b.xMin) / GlobalConstants.TileWidthWorldUnits),
            0, groundBySlot.Length - 1);
        var surface = groundBySlot[slot];
        if (!surface) return 0f; // skipped slot

        int col = Mathf.Clamp(Mathf.FloorToInt((xPos - surface.transform.position.x) * GlobalConstants.PixelsPerUnit),
            0, surface.profile.heights.Length - 1);
        return surface.transform.position.y + surface.profile.heights[col] / GlobalConstants.PixelsPerUnit;
    }
    
    private void GenerateTilemapFor(TileLayer layer, Transform layerRoot)
    {
        var attrs = layer.GetAttributes();
        float s = attrs.FollowFactor;
        Debug.Assert(s > 0f, $"{layer}: static layers shouldn't be generated");

        // Candidates for this layer, grouped by zone, built once
        var byZone = ContentRegistry.All<Tile>()
            .Where(t => t.layer == layer)
            .GroupBy(t => t.zone)
            .ToDictionary(g => g.Key, g => g.ToArray());

        var bounds = legion.ZoneManager.WorldBounds;
        int xMin = Mathf.FloorToInt(WorldToLayer(layer, bounds.xMin));
        int xMax = Mathf.CeilToInt(WorldToLayer(layer, bounds.xMax));
        int salt = Pseudorandom.SaltOf($"tile-choice-{layer}"); // each layer has a different salt to prevent correlation

        int x = xMin;
        while (x < xMax)
        {
            // rounding here might be bad news - maybe a design issue for the zone manager?
            var zone = legion.ZoneManager.GetZoneTypeAt(Mathf.RoundToInt(LayerToWorld(layer, x)));

            if (!byZone.TryGetValue(zone, out var candidates))
            {
                Debug.LogError($"No {layer} tiles for zone {zone} (layer x = {x})");
                x += (int) GlobalConstants.TileWidthWorldUnits; // skip a slot rather than looping forever
                continue;
            }

            var tile = candidates[Pseudorandom.HashRange(0, candidates.Length, x, salt)];
            SpawnTile(tile, layerRoot, new Vector2(x, attrs.BaseY)); // localPosition under layerRoot
            x += tile.width * (int) GlobalConstants.TileWidthWorldUnits;
        }
    }

    private float LayerToWorld(TileLayer l, float x) => x / l.GetAttributes().FollowFactor;
    private float WorldToLayer(TileLayer l, float x) => l.GetAttributes().FollowFactor * x;
    
    private void SpawnTile(Tile tile, Transform root, Vector2 pos)
    {
        var placed = Instantiate(tile.prefab, pos, Quaternion.identity, root);
        placed.transform.localPosition = pos;
        spawnedTiles.Add((placed, tile));
    }
    
    #if UNITY_EDITOR
    void OnDrawGizmos()
    {
        foreach (var tile in spawnedTiles)
        {
            var shade = new Color(Color.red.r,  Color.red.g, Color.red.b, 0.2f);
            UnityEditor.Handles.DrawSolidRectangleWithOutline(
                new Rect(tile.go.transform.position, new Vector2(GlobalConstants.TileWidthWorldUnits, GlobalConstants.ZoneHeightWorldUnits)), tile.tile.debugHighlight ? shade : Color.clear, Color.red); // only highlight debug tiles
            UnityEditor.Handles.Label(tile.go.transform.position + new Vector3(GlobalConstants.TileWidthWorldUnits * 0.5f, 0f, 0f), $"{tile.tile.name} at x={tile.go.transform.position.x}"); // centralised label for the tile this is
        }
    }
    #endif
    
    
}
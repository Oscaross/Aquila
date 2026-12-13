using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Handles the zoning logic for the world, including which zone is where and what, the bounds of each and the global world bounds. Single authority on all zoning lives here through these APIs.
/// </summary>

public class ZoneManager : GameManagerComponent
{
    private List<Zone> zoneInstances = new();
    [SerializeField] private Zone[] zonePrefabs;
    private EntityStore<ZoneModel> Zones => save.ZoneState.Zones;
    
    /// <summary>
    /// The bounds of the area of the world walkable to the player from left to right.
    /// </summary>
    public RectInt WorldBounds => worldBounds;

    [SerializeField] private RectInt worldBounds;

    private WorldState save;
    private WorldContext context;

    public override void Restore(WorldState state, WorldContext ctx)
    {
        save = state;
        context = ctx;
        
        foreach (ZoneModel data in state.ZoneState.Zones.Items)
        {
            SetupZone(data);
        }
    }

    public override void ResolveReferences(WorldContext context)
    {
        foreach (var z in zoneInstances) z.SpawnContent(context);
    }

    public override void GenerateNewWorld(WorldState state)
    {
        save = state;
        CreateNewZone(-32, 64, ZoneType.Forest);
        CreateNewZone(32, 64, ZoneType.Forest);
        CreateNewZone(-96, 64, ZoneType.Forest);
    }
    
    private void CreateNewZone(int xMin, int width, ZoneType type)
    {
        var bounds = new RectInt(xMin, 0, width, GlobalConstants.ZoneHeightWorldUnits);
        if (!ValidateZone(bounds, type)) return;

        Zone prefab = PrefabFor(type);
        if (prefab == null) return;

        ZoneModel data = prefab.CreateModel(bounds);
        Zones.Add(data);
        prefab.GenerateContent(data, save);
    }

    // Creates a zone from an existing data template
    private Zone SetupZone(ZoneModel data) => SetupZone(data, PrefabFor(data.Type));
    
    private Zone SetupZone(ZoneModel data, Zone prefab)
    {
        Zone z = Instantiate(prefab, new Vector3(data.Bounds.xMin, data.Bounds.yMin, 0f), Quaternion.identity, transform);
        z.Bind(data, context);
        
        context.Registry.Register(z);
        
        z.gameObject.name = $"{z.Type.ToString()} @ [{z.Bounds.xMin},{z.Bounds.yMin}]";
        
        zoneInstances.Add(z);
        zoneInstances.Sort((a, b) => a.Bounds.xMin.CompareTo(b.Bounds.xMin)); // sort ascending 
        return z;
    }

    // Fetch the correct prefab for the given zone type so that it has its correct specific logic.
    private Zone PrefabFor(ZoneType z)
    {
        foreach (var p in zonePrefabs)
        {
            if (p.Type == z) return p;
        }

        Debug.LogError($"No zone prefab exists for zone type {z.ToString()}!", this);
        return null;
    }
    
    private bool ValidateZone(RectInt bounds, ZoneType type)
    {
        // Check this zone doesn't overlap with an existing one
        foreach (ZoneModel existing in Zones.Items)
            if (bounds.xMin < existing.Bounds.xMax && existing.Bounds.xMin < bounds.xMax)
            {
                Debug.LogError($"{name}: {type} at [{bounds.xMin},{bounds.xMax}) overlaps " +
                               $"{existing.Type} at [{existing.Bounds.xMin},{existing.Bounds.xMax}).", this);
                return false;
            }
        
        // Check this zone doesn't exit the world area
        if (bounds.xMin < WorldBounds.xMin || bounds.xMax > WorldBounds.xMax)
        {
            Debug.LogError("Can't have a zone that is outside of the world area!");
            return false;
        }
        
        // Check this zone is a multiple of the zone width multiplier
        if (bounds.width % GlobalConstants.TileWidthWorldUnits != 0)
        {
            Debug.LogError($"A zone was created with width {bounds.width} but all zones must be width {GlobalConstants.TileWidthWorldUnits} world units wide!");
            return false;
        }

        return true;
    }
    
    public RectInt GetLegionBounds()
    {
        var matching = new List<ZoneModel>();
        
        foreach (ZoneModel z in Zones.Items)
        {
            if (z.Type == ZoneType.Legion) matching.Add(z);
        }

        if (matching.Count == 0)
        {
            Debug.LogError("No legion zone exists! The game must have one zone of type Legion.", this);
        }

        if (matching.Count > 1)
        {
            Debug.LogError($"{matching.Count} legion zones exist! The legion can only have one contiguous legion zone.", this);
        }

        return matching.First().Bounds;
    }
    
    /// <summary>
    /// Checks whether a rectangular area is fully contained within the bounds of a zone of type.
    /// </summary>
    /// <param name="bounds">The rectangular area to check within, in world coordinates.</param>
    /// <param name="type">The zone type to search for.</param>
    /// <returns>True if it fully is contained within a zone of type, false otherwise. Returns false if the bounds have zero-width.</returns>
    public bool DoesAreaFullyOverlapType(RectInt bounds, ZoneType type)
    {
        if (bounds.width <= 0) return false;
        
        // Loop over each discrete integer step in bounds, i.e. a 5 wide rectangle we check x = 0, 1, .. 4
        // If each of the integer cells lies in the desired zone, then we're fully overlapping. Else, we are not.
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            if (GetZoneTypeAt(x) != type) return false;
        }

        return true;
    }

    public ZoneType GetZoneTypeAt(int x) => GetZoneTypeAt(x, GlobalConstants.GroundY);

    public ZoneType GetZoneTypeAt(int x, int y)
    {
        foreach (Zone z in zoneInstances)
        {
            var pos = new Vector2Int(x, y);
            if (z.Bounds.Contains(pos)) return z.Type;
        }

        return ZoneType.Wilderness; // wilderness is the default
    }

    public IReadOnlyList<Zone> GetAllZones() => zoneInstances;

    #region Unity validation and development
    
    private void OnValidate()
    {
        HashSet<ZoneType> typesRequired = Enum.GetValues(typeof(ZoneType)).Cast<ZoneType>().ToHashSet();

        typesRequired.Remove(ZoneType.Wilderness); // wilderness is not required for the prefab
        
        foreach (var z in zonePrefabs)
        {
            if (typesRequired.Contains(z.Type)) typesRequired.Remove(z.Type);
        }
        
        if (typesRequired.Count > 0) Debug.LogError("The zone manager is missing zone types for the following types: " + string.Join(", ", typesRequired), this); 
        
        if (worldBounds.width % GlobalConstants.TileWidthWorldUnits != 0) 
            Debug.LogError("World bounds must be a multiple of TileWidthWorldUnits (a whole number of tiles).");
    }

    private void OnDrawGizmos()
    {
        if (save == null) return;
        
        foreach (Zone zone in zoneInstances)
        {
            RectInt r = zone.Bounds;
            var centre = new Vector3(r.xMin + r.width * 0.5f, r.yMin + r.height * 0.5f, 0f);
            var size   = new Vector3(r.width, r.height, 0f);

            Color c = ColourFor(zone.Type);

            Gizmos.color = new Color(c.r, c.g, c.b, 0.15f);
            Gizmos.DrawCube(centre, size);

            Gizmos.color = c;
            Gizmos.DrawWireCube(centre, size);

            #if UNITY_EDITOR
                        UnityEditor.Handles.color = c;
                        UnityEditor.Handles.Label(new Vector3(r.xMin, r.yMax + 0.5f, 0f),
                            $"{zone.Type}  {r.width}×{r.height}");
            #endif
        }
    }

    private static Color ColourFor(ZoneType type) => type switch
    {
        ZoneType.Arable => Color.yellow,
        ZoneType.Forest => Color.green,
        ZoneType.Legion => Color.red,
        ZoneType.Wilderness => Color.cyan,
        _ => Color.magenta
    };
    
    #endregion
}

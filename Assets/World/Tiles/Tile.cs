using System;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "Tile", menuName = "Scriptable Objects/Worldgen/Tile")]
public class Tile : ContentAsset
{
    [Tooltip("Unique group that this tile is a part of. For example, a rocky lake scene group.")]
    public TileGroup group;
    [Tooltip("The prefab instance that will be spawned when we spawn this tile.")]
    public GameObject prefab;
    [Tooltip("The zone that this tile occurs in.")]
    public ZoneType zone;
    [Tooltip("The position in the zone's z-stack that this tile is occupying. For example, is it the ground layer the player walks on, or is it a mid background layer?")]
    public TileLayer layer;
    [Tooltip("A flag that, if enabled, shades all Tile instances of this type so they are easily viewable in the editor through Gizmos.")]
    public bool debugHighlight;
    [Tooltip("How many standard tile widths this is in total. Refer to GlobalConstants.TileWidthWorldUnits for this multiple (1 = a standard width tile, 2 = 2x a standard width tile, etc...).")]
    public int width = 1;
}
 
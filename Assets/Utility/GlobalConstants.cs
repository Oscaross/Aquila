using UnityEngine;

/**
 * Global source of truth for game constants.
*/

public static class GlobalConstants
{
    public static readonly float PixelsPerUnit = 16f;
    public static readonly int GroundY = 0;
    /// <summary>
    /// Each "decorative tile", which is a section of world the player walks on or a background must be the same width as zones. All zones must be a multiple of this, or else we'd be unable to generate the world.
    /// </summary>
    public static readonly float TileWidthWorldUnits = 16;
    /// <summary>
    /// An arbitrarily large vertical size to prevent errors when we go over a zone. If they have a vertical component in the future then I'll change this.
    /// </summary>
    public static readonly int ZoneHeightWorldUnits = 40;
    /// <summary>
    /// We auto-generate "channels" or heightmaps from authored pixel art. This is the name that the layers have to be for the system to read the pixel data and generate
    /// the correct heightmap.
    /// </summary>
    public static readonly string PathHeightmapGeneratorLayerName = "Path";
}

public enum TileLayer
{
    Foreground = 0,
    Ground = 1,
    NearBackground = 2,
    MidBackground = 3
}

public static class TileLayerExtensions
{
    private static readonly TileLayerAttributes ForegroundAttributes = new(0f, 100, 1f, 0);
    private static readonly TileLayerAttributes GroundAttributes = new(0f, 0, 1f, 0);
    private static readonly TileLayerAttributes NearBackgroundAttributes = new(0.2f, -50, 0.75f, 1);
    private static readonly TileLayerAttributes MidBackgroundAttributes = new(0.5f, -100, 0.5f, 1);
    
    public static TileLayerAttributes GetAttributes(this TileLayer layer) => layer switch
    {
        TileLayer.Foreground => ForegroundAttributes,
        TileLayer.Ground => GroundAttributes,
        TileLayer.NearBackground => NearBackgroundAttributes,
        TileLayer.MidBackground => MidBackgroundAttributes,
        _ => throw new System.ArgumentOutOfRangeException(nameof(layer), layer, null)
    };
}

public struct TileLayerAttributes
{
    public readonly float Haze;
    public readonly int SortingLayer;
    public readonly float FollowFactor;
    public readonly int BaseY;

    public TileLayerAttributes(float haze, int sortingLayer, float followFactor, int baseY)
    {
        Haze = haze;
        SortingLayer = sortingLayer;
        FollowFactor = followFactor;
        BaseY = baseY;
    }
}
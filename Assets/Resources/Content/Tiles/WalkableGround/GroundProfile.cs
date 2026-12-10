using UnityEngine;

[CreateAssetMenu(fileName = "GroundProfile", menuName = "Scriptable Objects/Worldgen/GroundProfile")]
public class GroundProfile : ScriptableObject
{
    public int[] heights;
    public Vector2[] points;
    public int LeftEdge => heights[0];
    public int RightEdge => heights[^1];
}

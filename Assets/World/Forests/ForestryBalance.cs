using UnityEngine;

[CreateAssetMenu(fileName = "ForestryBalance", menuName = "Scriptable Objects/Forests/ForestryBalance")]
public class ForestryBalance : ScriptableObject
{
    [Tooltip("A lumberjack normally deals 1 hit of damage per chop.")]
    [Min(1)] public int treeMaxHealth = 25;
    [Tooltip("How many seconds elapse from when the tree first spawns as a baby sapling to a fully fellable tree.")]
    [Min(0.5f)] public float secondsToFullyGrow = 1200f;
    [Tooltip("What proportion of the total capacity of a forest zone starts covered by trees at world gen.")]
    [Range(0f, 1f)] public float perForestCarryingCapacity = 0.4f;
    [Tooltip("No tree's centre can be closer than this value to another tree's centre.")]
    [Range(0, 32)] public int minTreeSeparationPx = 8;
    [Tooltip("The ratios for each possible forest preset of trees.")]
    public SpeciesPreset[] presets;
    
    public FellableTree treePrefab;
}

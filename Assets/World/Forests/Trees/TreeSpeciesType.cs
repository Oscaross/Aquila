public enum TreeSpeciesType
{
    Birch,
    Oak,
    Pine
}

// Small helper that lets us define a weighting for how many of a type of tree should spawn in a forest
[System.Serializable]
public struct TreeSpeciesTypeWeight
{
    public TreeSpeciesTypeWeight(TreeSpeciesType treeSpeciesType, int weight)
    {
        Type = treeSpeciesType;
        Weight = weight;
    }
    
    public TreeSpeciesType Type;
    public int Weight;
}

// Class that allows for us to serialize weights and edit them from the inspector (Unity can't serialise a jagged array)
[System.Serializable]
public class SpeciesPreset
{
    public TreeSpeciesTypeWeight[] weights;
}
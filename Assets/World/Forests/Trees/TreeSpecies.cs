using UnityEngine;

[CreateAssetMenu(fileName = "TreeSpecies", menuName = "Scriptable Objects/Forests/TreeSpecies")]
public class TreeSpecies : ContentAsset
{
    public TreeSpeciesType type;
    public Sprite trunk;
    public Sprite leaves;
    public Sprite stump;
    public Sprite fellMarker;
}

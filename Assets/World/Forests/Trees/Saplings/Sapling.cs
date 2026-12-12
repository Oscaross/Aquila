using UnityEngine;

[CreateAssetMenu(fileName = "ForestryBalance", menuName = "Scriptable Objects/Forests/Sapling")]
public class Sapling : ContentAsset
{
    public TreeSpeciesType treeSpecies;
    public Sprite[] growthPhases;
}

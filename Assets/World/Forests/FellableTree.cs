using System;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

public class FellableTree : MonoBehaviour, IEntity<FellableTreeData>, IFindable
{
    [Tooltip("The leaves (i.e. to apply a shader to during the seasons).")]
    [SerializeField] private SpriteRenderer leaves;
    [Tooltip("The trunk and the branches, aka the wooden part of the tree that is NOT the stump that gets left after chopping.")]
    [SerializeField] private SpriteRenderer trunk;
    [Tooltip("The stump that gets left behind after the tree is felled.")]
    [SerializeField] private SpriteRenderer stump;
    [Tooltip("A single sprite that gets rendered, when all the others are false and we have a sapling.")]
    [SerializeField] private SpriteRenderer sapling;

    public int Id => data.Id;
    
    private FellableTreeData data;

    private int TicksPerGrowthPhase =>
        Ticks.FromSeconds(GameSession.Current.Context.Balance.forestry.secondsToFullyGrow / saplings.Length);

    private int currentGrowthPhase;
    private Sprite[] saplings;
    
    public void Bind(FellableTreeData model, WorldContext save)
    {
        data = model;
        
        // i.e. a Birch tree species needs all the growth sprites for Birch trees
        TreeSpeciesType speciesType = data.Species.type;
        Sapling saplingModel;
        
        try
        {
            saplingModel = ContentRegistry.All<Sapling>().First(s => s.treeSpecies == speciesType);
        }
        catch (InvalidOperationException _)
        {
            Debug.LogError("No sapling model exists for the tree species type " + speciesType + ". Create one with a growth phase (3 total at the time of writing) and register under a 'Sapling' ScriptableObject. Make sure the existing Sapling object has the right species under Tree Species.");
            return;
        }
        
        saplings = saplingModel.growthPhases;
        
        ResolveSprites(); 
    }

    public void Refresh(long currentTick)
    {
        long tickDelta = currentTick - data.PlantedAtTick;
        
        Debug.Log("Ticks elapsed since planting: " + tickDelta);
        currentGrowthPhase = Mathf.FloorToInt((float) tickDelta / TicksPerGrowthPhase);
        currentGrowthPhase = Mathf.Clamp(currentGrowthPhase, 0, saplings.Length); // we can only display from sapling phase 1 to the max sapling phase from the species
        ResolveSprites();
        
    }

    private void ResolveSprites()
    {
        var species = ContentRegistry.Get<TreeSpecies>(data.SpeciesID);

        if (species == null)
        {
            Debug.LogError("FellableTree has no species object so it does not know how to render itself!", this);
            return;
        }
        
        // Growth phase needs to be less than saplings.Length if it's a non-fully grown sapling 
        if (currentGrowthPhase < saplings.Length)
        {
            leaves.enabled = false;
            trunk.enabled = false;
            stump.enabled = false;
            sapling.enabled = true;

            sapling.sprite = saplings[currentGrowthPhase];
        }
        else
        {
            leaves.sprite = species.leaves;
            trunk.sprite = species.trunk;
            stump.sprite = species.stump;

            sapling.enabled = false;
            trunk.enabled = true;
            leaves.enabled = true;
            stump.enabled = true;
        }
    }
}

public class FellableTreeData : EntityData
{
    [JsonConstructor]
    public FellableTreeData() {}
    
    public FellableTreeData(int maxHealth, int xPosPx, string speciesID, int zoneID)
    {
        Health = maxHealth;
        XPosPx = xPosPx;
        SpeciesID = speciesID;
        ZoneID = zoneID;
    }
    
    public int Health;
    public int ZoneID;
    public long PlantedAtTick;
    public int XPosPx;
    public bool HasBeenFelled;
    public string SpeciesID;

    [JsonIgnore] public TreeSpecies Species => ContentRegistry.Get<TreeSpecies>(SpeciesID);
}
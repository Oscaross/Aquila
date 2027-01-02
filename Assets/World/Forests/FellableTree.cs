using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

public class FellableTree : EntityBehaviour<FellableTreeModel>, IInteractable
{
    [Tooltip("The leaves (i.e. to apply a shader to during the seasons).")]
    [SerializeField] private SpriteRenderer leaves;
    [Tooltip("The trunk and the branches, aka the wooden part of the tree that is NOT the stump that gets left after chopping.")]
    [SerializeField] private SpriteRenderer trunk;
    [Tooltip("The stump that gets left behind after the tree is felled.")]
    [SerializeField] private SpriteRenderer stump;
    [Tooltip("A single sprite that gets rendered, when all the others are false and we have a sapling.")]
    [SerializeField] private SpriteRenderer sapling;
    [Tooltip("A mark that gets custom drawn for each tree to fit its sprite that appears/disappears when the player queues a tree for felling.")]
    [SerializeField] private SpriteRenderer fellMarker;

    private int TicksPerGrowthPhase =>
        Ticks.FromSeconds(GameSession.Current.Context.Balance.forestry.secondsToFullyGrow / saplings.Length);

    private int currentGrowthPhase;
    private Sprite[] saplings;

    private PolygonCollider2D trunkCollider;
    private PolygonCollider2D stumpCollider;
    private PolygonCollider2D leavesCollider;

    private Shaker shaker;

    private void Awake()
    {
        trunkCollider = trunk.GetComponent<PolygonCollider2D>();
        stumpCollider = stump.GetComponent<PolygonCollider2D>();
        leavesCollider = leaves.GetComponent<PolygonCollider2D>();
        shaker = GetComponentInChildren<Shaker>();
    }

    protected override void OnBind(WorldContext context)
    {
        TreeSpeciesType speciesType = Model.Species.type;
        Sapling saplingModel;
        
        try
        {
            saplingModel = ContentRegistry.All<Sapling>().First(s => s.treeSpecies == speciesType);
        }
        catch (InvalidOperationException)
        {
            Debug.LogError("No sapling model exists for the tree species type " + speciesType + ". Create one with a growth phase (3 total at the time of writing) and register under a 'Sapling' ScriptableObject. Make sure the existing Sapling object has the right species under Tree Species.");
            return;
        }
        
        saplings = saplingModel.growthPhases;
        
        ResolveSprites();
    }

    // performance critical: ticks each second
    public void Refresh(long currentTick)
    {
        int phase = Mathf.Clamp(Mathf.FloorToInt((float)(currentTick - Model.PlantedAtTick) / TicksPerGrowthPhase), 0, saplings.Length);
        if (phase == currentGrowthPhase) return; // nothing changed so prevent wasting work by resolving sprites
        
        currentGrowthPhase = phase;
        ResolveSprites();
    }
    
    /// <summary>
    /// Two work stages: chopping the tree and processing the tree. This function decrements the work needed until we reach the next work phase.
    /// <param name="percentageOfMax">The work required for each phase is 100.</param>
    /// </summary>
    /// <returns>True if we did enough work to advance to the next work stage, false otherwise.</returns>
    public void DoWork(int percentageOfMax)
    {
        Model.WorkRemaining -= percentageOfMax;
        ResolveWorkStage();
    }

    public FellableTreeWorkPhase WorkPhase => Model.WorkPhase;
    public bool IsDone => WorkPhase == FellableTreeWorkPhase.Complete;
    
    // has to return whether we advanced to the next phase
    private void ResolveWorkStage()
    {
        if (Model.WorkPhase == FellableTreeWorkPhase.Complete) return;
        
        if (Model.WorkRemaining <= 0)
        {
            Model.WorkRemaining = 100;
            Model.WorkPhase++;
        }
    }
    
    // TODO: CRITICAL - THE TREE MUST REMAIN MARKED UNTIL IT IS PROCESSED, NOT JUST FELLED
    public bool IsMarkedForFelling => Model.IsMarkedForFelling;
    
    /// <summary>
    /// If unmarked, adds the tree to the lumberjack work queue. If marked, removes it.
    /// If a lumberjack was already working on it, or some damage has been done, the tree remains partially damaged and the lumberjack will stop targetting the tree immediately.
    /// </summary>
    private void MarkForFelling()
    {
        Model.IsMarkedForFelling = !Model.IsMarkedForFelling;
        ResolveSprites();
        shaker.Shake();
    }

    public bool CanInteract => Model.WorkPhase == FellableTreeWorkPhase.CuttingDown;
    public float HoldSeconds => 0f;
    public void Interact() => MarkForFelling();


    private void ResolveSprites()
    {
        var species = ContentRegistry.Get<TreeSpecies>(Model.SpeciesID);

        if (!species)
        {
            Debug.LogError("FellableTree has no species object so it does not know how to render itself!", this);
            return;
        }
        
        // Growth phase needs to be less than saplings.Length if it's a non-fully grown sapling 
        if (currentGrowthPhase < saplings.Length)
        {
            SetPart(leaves, false);
            SetPart(trunk, false);
            SetPart(stump, false);
            SetPart(sapling, true);

            sapling.sprite = saplings[currentGrowthPhase];
        }
        else
        {
            SetPart(fellMarker, Model.IsMarkedForFelling); // if the tree is marked, then toggle the marker, otherwise toggle it off
                
            leaves.sprite = species.leaves;
            trunk.sprite = species.trunk;
            stump.sprite = species.stump;
            fellMarker.sprite = species.fellMarker;
            
            SetPart(leaves, true);
            SetPart(trunk, true);
            SetPart(stump, true);
            SetPart(sapling, false);
            
            // the selectables must have a collider so the game engine knows where the mouse cursor is pointing to look at them
            FitColliderToSprite(trunkCollider, trunk.sprite);
            FitColliderToSprite(stumpCollider, stump.sprite);
            FitColliderToSprite(leavesCollider, leaves.sprite);
        }
    }
    
    // Ensure that both the sprite and any colliders associated with this part of the tree are toggled
    private void SetPart(SpriteRenderer sr, bool toggled)
    {
        sr.enabled = toggled;
        if (sr.TryGetComponent(out PolygonCollider2D col)) col.enabled = toggled;
    }
    
    // A collider is fitted once when it is added. When the sprites change during growth phases/the season cycle we must rebuild the collider.
    // This allows the player to pick trees with accurate collider shapes when they want them cut down.
    
    // TODO: This should be a global system that all point-and-hover components can use.
    private static void FitColliderToSprite(PolygonCollider2D collider, Sprite sprite)
    {
        int count = sprite.GetPhysicsShapeCount();
        var paths = new List<Vector2>[count];

        // read all paths and measure their combined bounds
        Vector2 min = new(float.MaxValue, float.MaxValue), max = new(float.MinValue, float.MinValue);
        for (int i = 0; i < count; i++)
        {
            paths[i] = new List<Vector2>();
            sprite.GetPhysicsShape(i, paths[i]);
            foreach (var p in paths[i])
            {
                min = Vector2.Min(min, p); 
                max = Vector2.Max(max, p);
            }
        }

        // shift the shape so its bounds sit where the rendered sprite actually is
        Vector2 delta = (Vector2)sprite.bounds.center - (min + max) * 0.5f;

        collider.pathCount = count;
        for (int i = 0; i < count; i++)
        {
            for (int j = 0; j < paths[i].Count; j++) paths[i][j] += delta;
            collider.SetPath(i, paths[i]);
        }
    }
}

public class FellableTreeModel : EntityData
{
    [JsonConstructor]
    public FellableTreeModel(int xPosPx, string speciesID, int zoneID, long plantedAtTick)
    {
        WorkRemaining = 100;
        WorkPhase = FellableTreeWorkPhase.CuttingDown;
        XPosPx = xPosPx;
        SpeciesID = speciesID;
        ZoneID = zoneID;
        PlantedAtTick = plantedAtTick;
    }
    
    public int WorkRemaining;
    public FellableTreeWorkPhase WorkPhase;
    public readonly int ZoneID;
    public readonly long PlantedAtTick;
    public readonly int XPosPx;
    public bool IsMarkedForFelling;
    public readonly string SpeciesID;

    [JsonIgnore] public TreeSpecies Species => ContentRegistry.Get<TreeSpecies>(SpeciesID);
}

public enum FellableTreeWorkPhase
{
    CuttingDown = 0,
    Harvesting = 1,
    Complete = 2
}
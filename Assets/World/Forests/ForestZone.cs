using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Defines how a Forest zone behaves, which is responsible for spawning, managing and destroying trees as they are harvested by Lumberjacks. Derives from the base Zone class.
/// </summary>

public class ForestZone : Zone<ForestZoneModel>
{
    public override ZoneType Type => ZoneType.Forest;

    private EntityStore<FellableTreeModel> TreeData => GameSession.Current.State.ZoneState.FellableTrees;

    private readonly List<FellableTree> trees = new();
    private readonly List<LegionSubject> lumberjacks = new();
    
    private Legion legion;

    private void Awake() => legion = GetComponentInParent<Legion>();

    // NEW GAME ONLY. Runs on the PREFAB: use only the parameters, never instance fields
    // (legion, treeInstances, transform), because the prefab's Awake never ran.
    protected override void OnGenerateContent(ForestZoneModel model, WorldState state)
    {
        var balance = GameSession.Current.GameBalance.forestry;
        var presetWeights = balance.presets.Select(p => p.weights).ToArray();

        foreach (var tree in ForestGenerator.GenerateForest(model, 0.5f, presetWeights, balance))
            state.ZoneState.FellableTrees.Add(tree);
    }

    // EVERY GAME. Runs on the INSTANCE, after the ground exists, so GetYPosAt is valid here.
    public override void SpawnContent(WorldContext context)
    {
        foreach (var t in TreeData.Items.Where(d => !d.HasBeenFelled && d.ZoneID == Id))
            SpawnTree(t, context);
    }

    private void SpawnTree(FellableTreeModel tree, WorldContext context)
    {
        float worldX = tree.XPosPx / GlobalConstants.PixelsPerUnit;
        var instance = Instantiate(context.Balance.forestry.treePrefab,
                                   new Vector3(worldX, legion.GetYPosAt(worldX), 0f),
                                   Quaternion.identity, transform);
        instance.Bind(tree, context);
        trees.Add(instance);
    }

    private void FixedUpdate()
    {
        var currTick = GameSession.Current.TicksElapsed;
        
        // runs each second to avoid wasted computation
        if (currTick % Ticks.PerSecond == 0)
        {
            foreach (var t in trees) t.Refresh(currTick);
            MatchLumberjacks();
        }
    }

    private void MatchLumberjacks()
    {
        while (TryFindClosestPair(out LegionSubject lumberjack, out FellableTree tree))
            lumberjack.SwitchTo(new ChopTreeTask(tree));
    }

    private bool TryFindClosestPair(out LegionSubject lumberjack, out FellableTree tree)
    {
        lumberjack = null;
        tree = null;
        float dxMin = float.MaxValue;    // best across ALL pairs

        foreach (FellableTree t in trees.Where(t => t.IsMarkedForFelling))
        {
            foreach (LegionSubject l in lumberjacks.Where(IsFree))
            {
                float dx = Mathf.Abs(l.transform.position.x - t.transform.position.x);
                if (dx >= dxMin) continue;

                dxMin = dx;
                lumberjack = l;
                tree = t;
            }
        }

        return tree;
    }
    
    // TODO: make this look for a task of type Sequence (WanderTask : Sequence) rather than MoveToTask
    private static bool IsFree(LegionSubject l) => l.CurrentTask is MoveToTask or IdleTask;
}

public class ForestZoneModel : ZoneModel
{

}
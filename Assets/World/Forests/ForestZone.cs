using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Defines how a Forest zone behaves, which is responsible for spawning, managing and destroying trees as they are harvested by Lumberjacks. Derives from the base Zone class.
/// </summary>

public class ForestZone : Zone<ForestZoneModel>
{
    public override ZoneType Type => ZoneType.Forest;

    private EntityStore<FellableTreeData> TreeData => GameSession.Current.State.ZoneState.FellableTrees;

    private readonly List<FellableTree> treeInstances = new();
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

    private void SpawnTree(FellableTreeData tree, WorldContext context)
    {
        float worldX = tree.XPosPx / GlobalConstants.PixelsPerUnit;
        var instance = Instantiate(context.Balance.forestry.treePrefab,
                                   new Vector3(worldX, legion.GetYPosAt(worldX), 0f),
                                   Quaternion.identity, transform);
        instance.Bind(tree, context);
        treeInstances.Add(instance);
        context.Registry.Register(instance);
    }

    private void FixedUpdate()
    {
        var currTick = GameSession.Current.TicksElapsed;
        if (currTick % Ticks.PerSecond == 0)
            foreach (var t in treeInstances) t.Refresh(currTick);
    }
}

public class ForestZoneModel : ZoneModel { }
using System;
using Newtonsoft.Json;
using UnityEngine;

public abstract class Zone : EntityBehaviour<ZoneModel>
{
    // Id, Model, Bind and registration all come from EntityBehaviour<ZoneModel>.
    public RectInt Bounds => Model.Bounds;
    public abstract ZoneType Type { get; }

    public abstract ZoneModel CreateModel(RectInt bounds);

    /// NEW GAME ONLY. Called on the zone PREFAB: read the model, write data. No Instantiate, no scene state.
    public virtual void GenerateContent(ZoneModel model, WorldState state) {}

    /// Every game. Called once the ground is built: spawn this zone's entities from the world state.
    public virtual void SpawnContent(WorldContext context) {}

    public virtual void OnZoneDestroyed() {}
}

public abstract class Zone<TModel> : Zone where TModel : ZoneModel, new()
{
    /// Typed view of the base Model. The type is guaranteed by the check in OnBind.
    protected new TModel Model => (TModel)base.Model;

    protected sealed override void OnBind(WorldContext context)
    {
        if (base.Model is not TModel)
            throw new ArgumentException($"{GetType().Name} expects {typeof(TModel).Name}, got {base.Model.GetType().Name}");
        OnBindTyped(context);
    }

    /// Binding only: the ground doesn't exist yet, so don't spawn anything here.
    protected virtual void OnBindTyped(WorldContext context) {}

    public sealed override void GenerateContent(ZoneModel model, WorldState state)
    {
        if (model is not TModel typed)
            throw new ArgumentException($"{GetType().Name} expects {typeof(TModel).Name}, got {model?.GetType().Name ?? "null"}");
        OnGenerateContent(typed, state);
    }

    protected virtual void OnGenerateContent(TModel model, WorldState state) {}

    public override ZoneModel CreateModel(RectInt b)
    {
        var model = new TModel();
        model.Init(Type, b);
        return model;
    }
}

public class ZoneModel : EntityData
{
    public ZoneType Type;
    public int Width, Height, XMin, YMin;

    [JsonIgnore] public RectInt Bounds => new(XMin, YMin, Width, Height);

    public void Init(ZoneType type, RectInt b)
    {
        Type = type;
        Width = b.width; 
        Height = b.height;
        XMin = b.xMin;   
        YMin = b.yMin;
    }
}
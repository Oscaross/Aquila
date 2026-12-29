using Newtonsoft.Json;
using UnityEngine;

public class Building : EntityBehaviour<BuildingModel>
{
    private BuildingType constraints;
    public BuildingType Constraints => constraints;
    public RectInt FootprintInWorldSpace => new(Model.XMin, Model.YMin, constraints.width, constraints.height);

    protected override void OnBind(WorldContext context)
    {
        constraints = Model.Constraints;
    }
}

public class BuildingModel : EntityData
{
    public BuildingModel(string typeKey, int xMin, int yMin)
    {
        TypeKey = typeKey;
        XMin = xMin;
        YMin = yMin;
    }

    public readonly string TypeKey;
    public int XMin;
    public int YMin;

    [JsonIgnore] public BuildingType Constraints => ContentRegistry.Get<BuildingType>(TypeKey);
}

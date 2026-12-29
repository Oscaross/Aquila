using Newtonsoft.Json;

public class ZoneState
{
    public EntityStore<ZoneModel> Zones = new();
    public EntityStore<FellableTreeModel> FellableTrees = new();
}
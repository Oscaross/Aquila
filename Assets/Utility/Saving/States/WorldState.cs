using System;
using UnityEngine;

public class WorldState
{
    [Header("Metadata")]
    public DateTime SavedAtUtc;
    public int Version;
    
    [Header("Core Save System")]
    public int Seed;
    public readonly IdAllocator IdAllocator = new();
    public long TicksElapsed;
    
    [Header("Save Data")]
    public readonly ZoneState ZoneState = new();
    public readonly BuildingState BuildingState = new();
    public readonly NPCState NPCState = new();
}

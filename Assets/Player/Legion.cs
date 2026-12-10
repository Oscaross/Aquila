using UnityEngine;

public class Legion : MonoBehaviour
{
    [SerializeField] private LegionResources resources;
    [SerializeField] private ProjectileManager projectileManager;
    [SerializeField] private LegionSubjectManager subjectManager;
    [SerializeField] private ZoneManager zoneManager;
    [SerializeField] private BuildingManager buildingManager;
    [SerializeField] private Player player;
    [SerializeField] private WorldGenerator worldGenerator;

    public LegionResources Resources => resources;
    public ProjectileManager ProjectileManager => projectileManager;
    public LegionSubjectManager SubjectManager => subjectManager;
    public ZoneManager ZoneManager => zoneManager;
    public BuildingManager BuildingManager => buildingManager;
    public Player Player => player;

    /// <summary>
    /// Fetches the y-coordinates, in world units, of the position that entities should be according to the current tile's heightmap that occupies this x position.
    /// </summary>
    /// <param name="xPos">The x position in world units.</param>
    /// <returns>The y position, 0 if no valid tilemap data was found at this position.</returns>
    public float GetYPosAt(float xPos) => worldGenerator.GetYPosAt(xPos);
}

using UnityEngine;

[RequireComponent(typeof(Building))]
public abstract class SubjectWorkspace : MonoBehaviour
{
    public Building Building => building;
    private Building building;
    
    public abstract Profession RequiredProfession { get; }
    public abstract RectInt WorkingBounds { get; }
    
    /// <summary>
    /// Allows workspaces to change state over time. Each FixedUpdate() call represents a Tick().
    /// </summary>
    public abstract void Tick();
    
    private void Awake()
    {
        building = GetComponent<Building>();
    }

    /// <summary>
    /// Is a worker working on this workspace?
    /// </summary>
    public bool IsCurrentlyWorked => Worker != null;

    /// <summary>
    /// The current worker who works this.
    /// </summary>
    public LegionSubject Worker { get; private set; }

    public void AssignWorker(LegionSubject subject)
    {
        Debug.Log($"Assigning worker to {gameObject.name}");
        
        if (IsCurrentlyWorked)
        {
            Debug.LogError("Can't assign a worker to a workspace that is already being worked.", this);
            return;
        }

        Worker = subject;
        OnWorkerAssigned();
    }

    protected abstract void OnWorkerAssigned();
    
    [ContextMenu("Unassign Worker")]
    public void UnassignWorker()
    {
        if (Worker == null)
        {
            Debug.LogError("Can't fire a worker if they don't work this workspace.", this);
        }

        Worker.MakeUnemployed();
    }
}
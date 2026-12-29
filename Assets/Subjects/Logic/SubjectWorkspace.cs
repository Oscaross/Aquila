using JetBrains.Annotations;
using UnityEngine;

[RequireComponent(typeof(Building))]
public abstract class SubjectWorkspace : EntityBehaviour<SubjectWorkspaceModel>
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
    public bool IsCurrentlyWorked => WorkerWhoWorksThis != null;

    /// <summary>
    /// The current worker who works this.
    /// </summary>
    [CanBeNull]
    public LegionSubject WorkerWhoWorksThis
    {
        get;
        private set;
    }

    public void AssignWorker(LegionSubject subject)
    {
        Debug.Log($"Assigning worker to {gameObject.name}");
        
        if (IsCurrentlyWorked)
        {
            Debug.LogError("Can't assign a worker to a workspace that is already being worked.", this);
            return;
        }
        
        WorkerWhoWorksThis = subject;
    }

    protected abstract void OnWorkerAssigned();
    
    [ContextMenu("Unassign Worker")]
    public void UnassignWorker()
    {
        if (WorkerWhoWorksThis == null)
        {
            Debug.LogError("Can't fire a worker if they don't work this workspace.", this);
            return;
        }
        
        WorkerWhoWorksThis = null;
    }
}

public class SubjectWorkspaceModel : EntityData
{
    public SubjectWorkspaceModel(int subjectWorkerId)
    {
        SubjectWorkerId = subjectWorkerId;
    }
    
    /// <summary>
    /// The ID of the LegionSubject that is assigned to work on this workspace, -1 if none is assigned.
    /// </summary>
    public int SubjectWorkerId;
}
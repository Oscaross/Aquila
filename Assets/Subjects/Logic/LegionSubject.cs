using JetBrains.Annotations;
using UnityEngine;

[RequireComponent(typeof(Pathfinder))]
public class LegionSubject : EntityBehaviour<LegionSubjectModel>
{
    [CanBeNull] public SubjectWorkspace Workspace { get; private set; }
    
    public bool IsEmployed => Workspace != null;

    public float Morale => Model.Morale;

    public Profession Profession =>
        IsEmployed ? Workspace!.RequiredProfession : Profession.Unemployed;

    public Pathfinder Pathfinder { get; private set; }
    
    [CanBeNull] public NpcTask CurrentTask { get; private set; }
    
    // the brain of the subject, depending on its role, that picks its next actions based on profession-specific logic
    private ProfessionBehaviour behaviour;
    // attributes about that profession, like their health, how fast they can walk/run, how long they idle, etc...
    public ProfessionDefinition ProfessionDefinition { get; private set; }
    
    protected override void OnBind(WorldContext context)
    {
        transform.position = new Vector3(Model.XPos, legion.GetYPosAt(Model.XPos), 0f);

        SubjectWorkspace saved = null;
        // Try resolve the instance of the workspace we were assigned to, if none exists then this gives us no workspace so it'll remain null
        if (context.Registry.TryGet(Model.CurrentWorkspaceID, out Building building))
            saved = building.GetComponent<SubjectWorkspace>();
        
        AssignToWorkspace(saved);
    }

    private void FixedUpdate()
    {
        Model.XPos = transform.position.x;
        
        if (CurrentTask is null or { IsDone: true }) SwitchTo(behaviour.ChooseNextTask());
        
        CurrentTask?.Tick();
    }

    private Legion legion;
    
    private void Awake()
    {
        legion = GetComponentInParent<Legion>();
        Pathfinder = GetComponent<Pathfinder>();
    }

    /// <summary>
    /// Assigns the worker to a new workspace and profession.
    /// </summary>
    /// <param name="newWorkspace">The reference to the workspace, which must derive from SubjectWorkspace. The argument is nullable, and if it is null then the profession is set to unemployed.</param>
    public void AssignToWorkspace(SubjectWorkspace newWorkspace)
    {
        SwitchTo(null); // cancel existing task
        
        if (Workspace) Workspace.UnassignWorker();
        Workspace = newWorkspace;
        if (Workspace) Workspace.AssignWorker(this);
        
        Model.CurrentWorkspaceID = newWorkspace ? newWorkspace.Building.Id : -1; // null workspace => unemployed => -1
        ProfessionDefinition = legion.SubjectManager.GetDefinitionFor(Profession);
        behaviour = Profession.CreateBehaviour(this);
        gameObject.name = Profession.ToString();
    }
    
    /// <summary>
    /// Assigns the worker to a new task, stopping its current one and starting the new one.
    /// </summary>
    /// <param name="newTask">The task for the worker to start.</param>
    public void SwitchTo(NpcTask newTask)
    {
        CurrentTask?.Stop();
        CurrentTask = newTask;
        CurrentTask?.Start(this);
    }
    
    /// <summary>
    /// Release a worker from their responsibilities and make them unemployed.
    /// </summary>
    public void MakeUnemployed()
    {
        AssignToWorkspace(null);
    }

    public void PlayAnimation(string animationKey)
    {
        Debug.Log($"Trying to play animation with key {animationKey}.");
    }
}

public class LegionSubjectModel : EntityData
{
    public LegionSubjectModel(float xPos, int currentWorkspaceID, float morale)
    {
        XPos = xPos;
        CurrentWorkspaceID = currentWorkspaceID;
        Morale = morale;
    }
    
    public float XPos;
    public int CurrentWorkspaceID;
    public float Morale;
}



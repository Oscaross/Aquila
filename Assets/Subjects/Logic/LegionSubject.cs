using JetBrains.Annotations;
using UnityEngine;

public class LegionSubject : EntityBehaviour<LegionSubjectModel>
{
    [SerializeField] [CanBeNull] private SubjectWorkspace currentWorkspace;
    
    protected override void OnBind(WorldContext context)
    {
        // Try resolve the instance of the workspace we were assigned to, if none exists then this gives us no workspace so it'll remain null
        if (context.Registry.TryGet(Model.CurrentWorkspaceID, out Building buildingWithWorkspace)) currentWorkspace = buildingWithWorkspace.GetComponent<SubjectWorkspace>();
        
        transform.position = new Vector3(Model.XPos, legion.GetYPosAt(Model.XPos), 0f);
    }
    
    

    public bool IsEmployed => currentWorkspace != null;

    private Legion legion;

    public float Morale => Model.Morale;

    public Profession Profession =>
        IsEmployed ? currentWorkspace!.RequiredProfession : Profession.Unemployed;

    private ProfessionBehaviour behaviour;

    private void FixedUpdate() =>
        Model.XPos = transform.position.x;

    private void Awake()
    {
        legion = GetComponentInParent<Legion>();
    }

    /// <summary>
    /// Assigns the worker to a new workspace and profession.
    /// </summary>
    /// <param name="newWorkspace">The reference to the workspace, which must derive from SubjectWorkspace. The argument is nullable, and if it is null then the profession is set to unemployed.</param>
    public void ChangeProfession(SubjectWorkspace newWorkspace)
    {
        // Deactivate all Profession related scripts from before
        var professionScripts = GetComponentsInChildren<ProfessionBehaviour>();

        foreach (var script in professionScripts)
        {
            script.OnChangedFromThisProfession();
            script.enabled = false;
            Destroy(script);
        }
    
        // TODO: new ID
        // Model.CurrentWorkspaceID = 0;
        currentWorkspace = newWorkspace;
        
        // Fetch the definition data object for this new profession and update dependent classes
        var def = legion.SubjectManager.GetDefinitionFor(Profession);
        behaviour.Definition = def;
        
        // Looks up the required class for the profession, checks it was found successfully then adds that behaviour as a component to this GameObject.
        // This means that our subject keeps all of its normal attributes but is effectively swapped, 
        
        behaviour = Profession.AddBehaviour(gameObject);
        
        behaviour.AssignToWorkspace(newWorkspace);
        gameObject.name = Profession.ToString();
    }
    
    /// <summary>
    /// Release a worker from their responsibilities and make them unemployed.
    /// </summary>
    public void MakeUnemployed()
    {
        ChangeProfession(null);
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



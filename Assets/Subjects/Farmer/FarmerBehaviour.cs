/// <summary>
/// Controls the logic and behaviour for the Farmer class.
/// Farmers are expected to idle between the bounds of their field, playing a harvest animation when the fields are ready for harvest.
/// </summary>

public class FarmerBehaviour : ProfessionBehaviour
{
    public FarmerBehaviour(LegionSubject subject) : base(subject) {}
    
    public override NpcTask ChooseNextTask()
    {
        return WanderWithin(-10f, 10f);
    }
}

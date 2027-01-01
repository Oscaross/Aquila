public class UnemployedBehaviour : ProfessionBehaviour
{
    public UnemployedBehaviour(LegionSubject subject) : base(subject) {}
    
    public override NpcTask ChooseNextTask()
    {
        return WanderWithin(-10f, 10f);
    }
}

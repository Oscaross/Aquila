/// <summary>
/// The complete, interrupt-safe sequence of operations to take a tree from standing to becoming crates of wood resources ready to be dragged back to the camp.
/// (1) Run to the tree's position
/// (2) If the tree is standing with health, chop it until it falls
/// (3) Process the tree on the ground until it is no longer there and is turned into resources
/// </summary>

public class FellTreeTask : NpcTaskSequence
{
    public FellableTree Tree { get; }

    public FellTreeTask(FellableTree target) : base(
        new MoveToTask(target.transform.position.x, true),
        new ChopTreeTask(target),
        new HarvestTreeTask(target))
    {
        Tree = target;
    }
}

using UnityEngine;

/// <summary>
/// Decides what an NPC of this profession should do next, based on the current state of the world.
/// It only chooses tasks. LegionSubject starts, ticks and stops them.
/// </summary>

public abstract class ProfessionBehaviour
{
    protected LegionSubject Subject { get; }
    protected ProfessionBehaviour(LegionSubject subject) => Subject = subject;
    
    /// <summary>
    /// Given the current state of this LegionSubject and the world, what should this NPC do next? Chooses its next task based on the situation.
    /// e.g. a lumberjack which has no threat and is otherwise idle will pick the "Wander Aimlessly" task until a nearby valid tree becomes marked, where it'll pick the "Chop Tree" task.
    /// </summary>
    /// <returns>The task instance of the task that we should start - does not start the task for you. NEVER return a null task!</returns>
    public abstract NpcTask ChooseNextTask();

    protected NpcTask WanderWithin(float xMin, float xMax) => new WanderTask(
        Random.Range(xMin, xMax), Subject.ProfessionDefinition.walkSpeed, Subject.ProfessionDefinition.idleSeconds);
}

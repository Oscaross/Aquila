using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Authored data for one profession: which behaviour it maps to, how it looks, and its tuning values.
/// Behaviours read from this; nothing profession-specific is serialised on the behaviour itself.
/// </summary>
[CreateAssetMenu(fileName = "ProfessionDefinition", menuName = "Scriptable Objects/Subjects/ProfessionDefinition")]
public class ProfessionDefinition : ScriptableObject
{
    [Tooltip("The profession this asset defines. Also used as the stable key in save files.")]
    public Profession typeFor;

    [Header("Animations")] 
    public RuntimeAnimatorController animations;

    public float GetAnimationSeconds(string forKey)
    {
        foreach (var clip in animations.animationClips)
            if (clip.name == forKey)
                return clip.length;
        
        Debug.LogError($"{name} has no animation called {forKey}!", this);
        return 1f;
    }

    [Header("Movement")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;

    [Header("Behaviour/Logic")]
    public float idleSeconds = 6f;
    /// <summary>
    /// Each tree takes 100 "work units" to advance to the next work phase. Every time this lumberjack performs work, it subtracts this amount from the total work required every second it is doing a task.
    /// </summary>
    public int workPerSecond = 4;
}
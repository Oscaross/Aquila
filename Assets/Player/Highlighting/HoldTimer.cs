using System;
using UnityEngine;

/// <summary>
/// Every Action has a HoldTimer when it is being performed.
/// It tracks how long the user has held down the action, whether it is in progress, cancellation support and exposes the progress for UI elements/sound effects to listen for.
/// </summary>

public class HoldTimer
{
    public bool IsHolding { get; private set; }
    public float Progress { get; private set; }

    private float duration;
    private float elapsed;
    private Action completed;

    /// <summary>
    /// The action has started, and the timer has begun ticking.
    /// </summary>
    /// <param name="seconds">The seconds to elapse before firing the action. Negative/zero times fire instantly.</param>
    /// <param name="onComplete">The action to fire upon completion.</param>
    public void Begin(float seconds, Action onComplete)
    {
        IsHolding = true;
        elapsed = 0f;
        duration = seconds;
        completed = onComplete;
        
        if (seconds <= 0f) Complete();
    }
    
    /// <summary>
    /// Called every Update() frame to keep timers in sync. Not related to the game's global ticking system.
    /// </summary>
    /// <param name="deltaTime">Seconds since last tick (Time.deltaTime)</param>
    public void Tick(float deltaTime)
    {
        if (!IsHolding) return;
        
        Debug.Log($"Ticking! Elapsed = {elapsed}s");
        
        elapsed += deltaTime;
        
        if (elapsed >= duration)
        {
            Complete();
            return;
        }

        Progress = elapsed / duration;
    }

    private void Complete()
    {
        IsHolding = false;
        Progress = 1f;
        completed?.Invoke();
    }

    /// <summary>
    /// Halt an action immediately and discard the results. Actions that haven't completed by the time this method fires will not fire their completion function.
    /// </summary>
    public void Cancel()
    {
        IsHolding = false;
        duration = 0f;
        elapsed = 0f;
        Progress = 0f;
    }
}

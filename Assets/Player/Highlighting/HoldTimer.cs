using System;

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

    public void Begin(float seconds, Action onComplete)
    {
        IsHolding = true;
        elapsed = 0f;
        duration = seconds;
        completed = onComplete;
    }

    public void Tick(float deltaTime)
    {
        if (!IsHolding) return;
        
        elapsed += deltaTime;
        
        if (elapsed >= duration)
        {
            IsHolding = false;
            completed?.Invoke();
            Progress = 1f;
            Cancel();
            return;
        }

        Progress = elapsed / duration;
    }

    public void Cancel()
    {
        IsHolding = false;
        duration = 0f;
        elapsed = 0f;
    }
}

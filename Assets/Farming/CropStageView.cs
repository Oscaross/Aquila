using System;
using UnityEngine;

/// <summary>
/// Shows one growth stage of a crop ground tile at a time, by swapping the sprites on its behind, path and front renderers.
/// This is purely visual: it holds no growth logic, so whatever owns the crop just calls SetStage.
/// </summary>

public class CropStageView : MonoBehaviour
{
    [Serializable]
    private struct Stage
    {
        public Sprite behind;
        public Sprite path;
        public Sprite front;
    }

    [Header("Renderers")]
    [Tooltip("Drawn behind the player. This must be on the root object, as WorldGenerator looks for it there.")]
    [SerializeField] private SpriteRenderer behindRenderer;
    [Tooltip("The strip the player walks on.")]
    [SerializeField] private SpriteRenderer pathRenderer;
    [Tooltip("Drawn in front of the player, so it must be on the Foreground sorting layer.")]
    [SerializeField] private SpriteRenderer frontRenderer;

    [Header("Growth")]
    [Tooltip("The sprites for each growth stage, in order from first to last.")]
    [SerializeField] private Stage[] stages;
    [Tooltip("The stage being shown. Changing this in the inspector updates the tile straight away.")]
    [SerializeField, Min(0)] private int currentStage;

    public int StageCount => stages.Length;
    public int CurrentStage => currentStage;

    /// <summary>
    /// Shows the given growth stage and hides the rest.
    /// </summary>
    /// <param name="stage">The index of the stage, from 0 to StageCount - 1. Anything outside this is clamped.</param>
    public void SetStage(int stage)
    {
        currentStage = stage;
        Refresh();
    }

    private void Awake() => Refresh();

    private void Refresh()
    {
        if (stages == null || stages.Length == 0) return;
        if (!behindRenderer || !pathRenderer || !frontRenderer) return;

        currentStage = Mathf.Clamp(currentStage, 0, stages.Length - 1);

        Stage shown = stages[currentStage];
        behindRenderer.sprite = shown.behind;
        pathRenderer.sprite = shown.path;
        frontRenderer.sprite = shown.front;
    }

    #if UNITY_EDITOR
    private void OnValidate() => Refresh();
    #endif
}

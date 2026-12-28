using System;
using UnityEngine;

/**
 * Generic component for anything that must move towards some point. 
*/

[RequireComponent(typeof(Rigidbody2D))]
public class Pathfinder : MonoBehaviour
{
    [Tooltip("Any asset that must flip when the sprite flips during pathfinding must be a child of this transform.")]
    [SerializeField] private Transform flipRoot;
    [Tooltip("How close this GameObject gets to its target vector in world units before pathfinding is complete.")]
    [SerializeField] private float arrivalThreshold = 0.1f;

    private Rigidbody2D rb;
    private Legion legion;
    private Vector2 destination;
    private Action onArrive;
    private bool isMoving;
    private Direction facing = Direction.Left;
    private float moveSpeed;

    public Direction Facing => facing;
    public bool IsMoving => isMoving;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        legion = GetComponentInParent<Legion>();
    }

    /// <summary>
    /// Moves the GameObject towards the desired location.
    /// </summary>
    /// <param name="target">The vector to move towards.</param>
    /// <param name="onArrived">The callback function that is called when the GameObject is within threshold distance of the target vector.</param>
    public void PathfindTo(Vector2 target, float speed, Action onArrived = null)
    {
        StopPathfinding();

        moveSpeed = speed;
        destination = target;
        onArrive = onArrived;
        isMoving = true;
    }

    /// <summary>
    /// Stops a GameObject from pathfinding.
    /// </summary>
    public void StopPathfinding()
    {
        isMoving = false;
        onArrive = null;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    /// <summary>
    /// Change the facing direction (rotation) of the GameObject.
    /// </summary>
    /// <param name="dir">The direction to face.</param>
    public void SetFacing(Direction dir)
    {
        if (dir == facing) return;

        facing = dir;
        flipRoot.localScale = new Vector3(-facing.Sign(), 1f, 1f);
    }

    private void FixedUpdate()
    {
        if (!isMoving) return;

        float dx = destination.x - rb.position.x;

        if (Mathf.Abs(dx) <= arrivalThreshold)
        {
            // We've arrived.
            var callback = onArrive;
            isMoving = false;
            onArrive = null; 
            callback?.Invoke();
            return;        
        }

        SetFacing(DirectionExtensions.FromDelta(dx));

        float x = rb.position.x + moveSpeed * Time.fixedDeltaTime * facing.Sign();
        rb.MovePosition(new Vector3(x, legion.GetYPosAt(x), 0f));
    }
}

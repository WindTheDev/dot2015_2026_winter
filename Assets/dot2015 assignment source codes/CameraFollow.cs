
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector2 offset = new Vector2(0f, 1f);
    [SerializeField] private float smoothTime = 0.15f;

    [Header("Level bounds (world units)")]
    [SerializeField] private float levelLeft = 0f;
    [SerializeField] private float levelRight = 100f;
    [SerializeField] private float levelBottom = 0f;
    [SerializeField] private float levelTop = 20f;

    private Camera cam;
    private Vector3 velocity;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    // Start on the player instead of sliding there.
    private void Start()
    {
        if (target != null) transform.position = GetGoalPosition();
    }

    // LateUpdate runs after the player has moved this frame.
    private void LateUpdate()
    {
        if (target == null) return;
        transform.position = Vector3.SmoothDamp(transform.position, GetGoalPosition(), ref velocity, smoothTime);
    }

    private Vector3 GetGoalPosition()
    {
        // 1. Where the camera wants to be: on the player, plus the offset.
        Vector3 goal = new Vector3(target.position.x + offset.x, target.position.y + offset.y, transform.position.z);

        // 2. Half the size of what the camera sees, in world units.
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        // 3. Keep the edges of the view inside the level.
        goal.x = ClampAxis(goal.x, levelLeft + halfWidth, levelRight - halfWidth);
        goal.y = ClampAxis(goal.y, levelBottom + halfHeight, levelTop - halfHeight);
        return goal;
    }

    // If the level is smaller than the view, center the camera on it.
    private float ClampAxis(float value, float min, float max)
    {
        if (min > max) return (min + max) / 2f;
        return Mathf.Clamp(value, min, max);
    }

    // Draws the level bounds as a yellow box in the Scene view.
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3((levelLeft + levelRight) / 2f, (levelBottom + levelTop) / 2f, 0f);
        Vector3 size = new Vector3(levelRight - levelLeft, levelTop - levelBottom, 0f);
        Gizmos.DrawWireCube(center, size);
    }
}

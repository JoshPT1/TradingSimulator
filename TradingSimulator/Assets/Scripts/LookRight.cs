using UnityEngine;

/// <summary>
/// Attach to any GameObject. Call clicked() from a UI button or input.
/// Smoothly rotates the camera to face the monitor, and back again.
/// </summary>
public class LookRight : MonoBehaviour
{
    public Camera playerCamera;

    [Tooltip("The position to move to when looking at the monitor")]
    public Vector3 monitorPosition = new Vector3(0f, 0f, 0f);

    [Tooltip("The rotation to snap to when looking at the monitor")]
    public Vector3 monitorRotation = new Vector3(0f, 90f, 0f);

    [Tooltip("How fast the camera moves and rotates")]
    public float turnSpeed = 8f;

    private Vector3    _defaultPosition;
    private Quaternion _defaultRotation;
    private Vector3    _targetPosition;
    private Quaternion _targetRotation;
    private bool       _isLookingRight = false;

    public bool IsLookingRight => _isLookingRight;

    void Start()
    {
        RecordDefault();
    }

    /// <summary>
    /// Call this after teleporting the camera to the desk so LookRight
    /// knows the new home position to return to.
    /// </summary>
    public void RecordDefault()
    {
        _defaultPosition = playerCamera.transform.position;
        _defaultRotation = playerCamera.transform.rotation;
        _targetPosition  = _defaultPosition;
        _targetRotation  = _defaultRotation;
        _isLookingRight  = false;
    }

    void Update()
    {
        playerCamera.transform.position = Vector3.Lerp(
            playerCamera.transform.position,
            _targetPosition,
            Time.deltaTime * turnSpeed
        );

        playerCamera.transform.rotation = Quaternion.Lerp(
            playerCamera.transform.rotation,
            _targetRotation,
            Time.deltaTime * turnSpeed
        );
    }

    public void clicked()
    {
        _isLookingRight = !_isLookingRight;

        _targetPosition = _isLookingRight ? monitorPosition : _defaultPosition;
        _targetRotation = _isLookingRight ? Quaternion.Euler(monitorRotation) : _defaultRotation;
    }
}

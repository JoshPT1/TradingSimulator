using UnityEngine;

/// <summary>
/// Moves a prop on the table to mirror the player's screen mouse position.
/// Attach to the mouse prop GameObject.
///
/// SETUP:
///   1. Create an empty GameObject on the table surface — this is the mousepad center
///   2. Assign it to mousePadCenter
///   3. Adjust mousePadWidth and mousePadHeight to match the size of your mousepad prop
/// </summary>
public class WorldMouse : MonoBehaviour
{
    [Header("Mousepad")]
    [Tooltip("Empty GameObject placed at the center of the mousepad on the table")]
    public Transform mousePadCenter;

    [Tooltip("World-space width of the mousepad (X axis)")]
    public float mousePadWidth  = 0.3f;

    [Tooltip("World-space height of the mousepad (Z axis — forward on table)")]
    public float mousePadHeight = 0.2f;

    [Header("Movement")]
    [Tooltip("How smoothly the mouse prop follows — higher is snappier")]
    public float smoothSpeed = 20f;

    void Update()
    {
        if (mousePadCenter == null) return;

        // Normalize mouse position to 0-1 range
        float normX = Mathf.Clamp01(Input.mousePosition.x / Screen.width);
        float normY = Mathf.Clamp01(Input.mousePosition.y / Screen.height);

        // Remap to mousepad dimensions, centered on mousePadCenter
        float localX = (normX - 0.5f) * mousePadWidth;
        float localZ = (normY - 0.5f) * mousePadHeight;

        // Build target position flat on the table using the pad's own axes
        Vector3 target = mousePadCenter.position
                       + mousePadCenter.right   * localX
                       + mousePadCenter.forward * localZ;

        // Keep the mouse prop at the same Y as the mousepad center (flat on table)
        target.y = mousePadCenter.position.y;

        // Smoothly move the prop
        transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * smoothSpeed);
    }
}

using UnityEngine;

public class CameraPixelSnap : MonoBehaviour
{
    public int pixelsPerUnit = 32; // Number of pixels that represent one unit in the world

    private void LateUpdate()
    {
        float unitsPerPixel = 1f / pixelsPerUnit; // Calculate how many world units correspond to one pixel

        Vector3 pos = transform.position; // Get the current position of the camera

        pos.x = Mathf.Round(pos.x / unitsPerPixel) * unitsPerPixel; // Snap the x position to the nearest pixel
        pos.y = Mathf.Round(pos.y / unitsPerPixel) * unitsPerPixel; // Snap the y position to the nearest pixel

        transform.position = new Vector3(pos.x, pos.y, transform.position.z); // Update the camera's position with the snapped values, keeping the original z position
    }
}

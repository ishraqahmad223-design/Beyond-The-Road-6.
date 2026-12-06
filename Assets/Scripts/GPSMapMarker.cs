
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class GPSMapMarker : MonoBehaviour
{
    public Camera miniMapCamera;
    public Transform target;
    public RectTransform mapRect;

    private RectTransform markerRect;

    private void Awake()
    {
        markerRect = GetComponent<RectTransform>();
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void LateUpdate()
    {
        if (miniMapCamera == null || target == null || mapRect == null)
            return;

        Vector3 viewportPosition =
            miniMapCamera.WorldToViewportPoint(target.position);

        // Hide only if the target is behind the mini-map camera.
        if (viewportPosition.z <= 0)
        {
            markerRect.gameObject.SetActive(false);
            return;
        }

        markerRect.gameObject.SetActive(true);

        Rect mapBounds = mapRect.rect;

        // Convert viewport coordinates into the map's local coordinates.
        float x = mapBounds.xMin +
                  viewportPosition.x * mapBounds.width;

        float y = mapBounds.yMin +
                  viewportPosition.y * mapBounds.height;

        // Keep the marker fully inside the mini-map.
        float halfWidth = markerRect.rect.width * 0.5f;
        float halfHeight = markerRect.rect.height * 0.5f;

        x = Mathf.Clamp(
            x,
            mapBounds.xMin + halfWidth,
            mapBounds.xMax - halfWidth
        );

        y = Mathf.Clamp(
            y,
            mapBounds.yMin + halfHeight,
            mapBounds.yMax - halfHeight
        );

        // Convert map-local position to world position.
        Vector3 worldPosition =
            mapRect.TransformPoint(new Vector3(x, y, 0));

        markerRect.position = worldPosition;
    }
}

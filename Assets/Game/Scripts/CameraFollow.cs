using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Camera Settings")]
    [SerializeField] private Vector3 offset =
        new Vector3(0f, 0f, -10f);

    [SerializeField] private float smoothSpeed = 5f;

    [Header("Batas Awal (opsional)")]
    [SerializeField] private BoxCollider2D batasAwal;

    private Camera cam;
    private bool useBounds;
    private Vector2 minBounds;
    private Vector2 maxBounds;

    private void Awake()
    {
        cam = GetComponent<Camera>();

        if (batasAwal != null)
            SetCameraBounds(batasAwal);
    }

    // Dipanggil MapTransition dengan BoxCollider2D.
    public void SetCameraBounds(Collider2D area)
    {
        if (area == null)
        {
            ClearCameraBounds();
            return;
        }

        SetCameraBounds(area.bounds.min, area.bounds.max);
    }

    public void SetCameraBounds(Vector2 min, Vector2 max)
    {
        minBounds = min;
        maxBounds = max;
        useBounds = true;
    }

    public void ClearCameraBounds()
    {
        useBounds = false;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 targetPosition = target.position + offset;

        if (useBounds && cam != null && cam.orthographic)
        {
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;

            targetPosition.x = ClampAxis(
                targetPosition.x, minBounds.x, maxBounds.x, halfWidth);

            targetPosition.y = ClampAxis(
                targetPosition.y, minBounds.y, maxBounds.y, halfHeight);
        }

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }

    private float ClampAxis(float value, float min, float max, float halfView)
    {
        // Kalau area lebih kecil dari layar, kamera dipusatkan.
        if (max - min <= halfView * 2f)
            return (min + max) * 0.5f;

        return Mathf.Clamp(value, min + halfView, max - halfView);
    }
}
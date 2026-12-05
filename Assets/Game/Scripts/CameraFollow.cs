
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [Header("Target Kamera")]
    [SerializeField] private Transform target;

    [Header("Pengaturan Kamera")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);
    [SerializeField] private float smoothSpeed = 5f;

    [Header("Batas Kamera")]
    [SerializeField] private BoxCollider2D cameraBounds;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (target == null || cameraBounds == null)
            return;

        Vector3 desiredPosition = target.position + offset;

        Vector3 clampedPosition = ClampCameraPosition(
            desiredPosition
        );

        transform.position = Vector3.Lerp(
            transform.position,
            clampedPosition,
            smoothSpeed * Time.deltaTime
        );
    }

    private Vector3 ClampCameraPosition(Vector3 position)
    {
        Bounds bounds = cameraBounds.bounds;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float minX = bounds.min.x + halfWidth;
        float maxX = bounds.max.x - halfWidth;

        float minY = bounds.min.y + halfHeight;
        float maxY = bounds.max.y - halfHeight;

        // Jika map lebih kecil daripada area pandang kamera,
        // kamera ditempatkan di tengah map pada sumbu tersebut.
        if (minX > maxX)
        {
            position.x = bounds.center.x;
        }
        else
        {
            position.x = Mathf.Clamp(position.x, minX, maxX);
        }

        if (minY > maxY)
        {
            position.y = bounds.center.y;
        }
        else
        {
            position.y = Mathf.Clamp(position.y, minY, maxY);
        }

        return position;
    }

    public void SetCameraBounds(BoxCollider2D newBounds)
    {
        if (newBounds == null)
        {
            Debug.LogError("Camera Bounds belum dihubungkan!");
            return;
        }

        cameraBounds = newBounds;

        // Langsung tempatkan kamera di posisi yang benar
        // setelah batas map berubah.
        if (target != null)
        {
            Vector3 desiredPosition = target.position + offset;
            transform.position = ClampCameraPosition(desiredPosition);
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}

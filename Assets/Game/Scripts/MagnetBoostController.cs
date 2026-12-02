
using System.Collections.Generic;
using UnityEngine;

public class MagnetBoostController : MonoBehaviour
{
    [Header("Magnet Settings")]
    [SerializeField] private float magnetRange = 3f;
    [SerializeField] private float magnetDuration = 7f;
    [SerializeField] private float magnetPullSpeed = 5f;

    [Header("References")]
    [SerializeField] private InventoryManager inventory;

    private float magnetTimer;
    private bool isMagnetActive;

    private readonly HashSet<Rigidbody2D> detectedTrash =
        new HashSet<Rigidbody2D>();

    public bool IsMagnetActive => isMagnetActive;
    public float RemainingDuration => magnetTimer;

    private void Awake()
    {
        if (inventory == null)
            inventory = GetComponent<InventoryManager>();
    }

    private void Update()
    {
        if (!isMagnetActive)
            return;

        magnetTimer -= Time.deltaTime;

        if (magnetTimer <= 0f)
        {
            StopMagnet();
        }
    }

    private void FixedUpdate()
    {
        if (!isMagnetActive)
            return;

        if (inventory == null || inventory.IsFull)
            return;

        PullNearbyTrash();
    }

    public void ActivateMagnet(float duration, float range)
    {
        if (duration <= 0f || range <= 0f)
            return;

        magnetDuration = duration;
        magnetRange = range;

        // Mengaktifkan atau memperbarui durasi magnet.
        magnetTimer = duration;
        isMagnetActive = true;

        Debug.Log(
            "Magnet Boost aktif selama " +
            magnetDuration + " detik. Jangkauan: " +
            magnetRange + " unit."
        );
    }

    private void PullNearbyTrash()
    {
        Collider2D[] colliders =
            Physics2D.OverlapCircleAll(
                transform.position,
                magnetRange
            );

        detectedTrash.Clear();

        foreach (Collider2D col in colliders)
        {
            if (col == null)
                continue;

            TrashItem trash = col.GetComponentInParent<TrashItem>();

            if (trash == null || !trash.gameObject.activeInHierarchy)
                continue;

            if (inventory.ContainsItem(trash))
                continue;

            Rigidbody2D trashRb =
                trash.GetComponent<Rigidbody2D>();

            if (trashRb == null)
                trashRb = trash.GetComponentInParent<Rigidbody2D>();

            if (trashRb == null || !detectedTrash.Add(trashRb))
                continue;

            Vector2 direction =
                (Vector2)transform.position - trashRb.position;

            if (direction.sqrMagnitude < 0.01f)
                continue;

            Vector2 targetPosition =
                trashRb.position +
                direction.normalized *
                magnetPullSpeed *
                Time.fixedDeltaTime;

            trashRb.MovePosition(targetPosition);
        }
    }

    private void StopMagnet()
    {
        magnetTimer = 0f;
        isMagnetActive = false;

        Debug.Log("Magnet Boost selesai.");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, magnetRange);
    }
}

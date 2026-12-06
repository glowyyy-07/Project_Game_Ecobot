using UnityEngine;

public class TrashPickupController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InventoryManager inventory;
    [SerializeField] private Animator animator;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip pickupClip;

    private static readonly int PickUp =
        Animator.StringToHash("PickUp");

    private void Awake()
    {
        if (inventory == null)
            inventory = GetComponent<InventoryManager>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TrashItem trash = other.GetComponent<TrashItem>();

        if (trash == null)
            return;

        if (inventory == null)
        {
            Debug.LogWarning("InventoryManager belum terhubung.");
            return;
        }

        if (inventory.IsFull)
        {
            Debug.Log("Inventaris penuh!");
            return;
        }

        bool success = inventory.TryAddTrash(trash);

        if (success)
        {
            if (animator != null)
                animator.SetTrigger(PickUp);

            if (sfxSource != null && pickupClip != null)
                sfxSource.PlayOneShot(pickupClip);

            Debug.Log("Animasi pickup dipanggil.");
        }
    }
}
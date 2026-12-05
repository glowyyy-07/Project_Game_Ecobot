using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class ExitDoor : MonoBehaviour
{
    [Header("Door Sprites")]
    [SerializeField] private Sprite lockedSprite;
    [SerializeField] private Sprite unlockedSprite;

    [Header("Game Reference")]
    [SerializeField] private EcoBotGameManager gameManager;

    private SpriteRenderer spriteRenderer;
    private bool isUnlocked;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        SetUnlocked(false);
    }

    public void SetUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.sprite = isUnlocked
            ? unlockedSprite
            : lockedSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isUnlocked)
            return;

        EcoBotController player =
            other.GetComponent<EcoBotController>();

        if (player == null)
            player = other.GetComponentInParent<EcoBotController>();

        if (player == null)
            return;

        if (gameManager != null)
            gameManager.WinGame();
        else
            Debug.LogWarning("EcoBotGameManager belum dihubungkan pada ExitDoor!");
    }
}
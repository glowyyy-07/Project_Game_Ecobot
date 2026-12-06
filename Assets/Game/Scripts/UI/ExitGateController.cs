using UnityEngine;

public class ExitGateController : MonoBehaviour
{
    [Header("Visual Pintu")]
    public SpriteRenderer spriteRenderer;
    public Sprite spriteLocked;     // Isi dengan Pintu lock
    public Sprite spriteUnlocked;   // Isi dengan Pintu_Unlocked

    [Header("Collider Pintu")]
    public Collider2D solidBlocker; // Collider fisik (Is Trigger = false) -> menahan player
    public Collider2D winTrigger;   // Collider sensor (Is Trigger = true) -> mendeteksi menang

    [Header("Aturan GDD")]
    public int skorMinimal = 500;
    private bool isUnlocked = false;

    void Start()
    {
        KunciPintu();
    }

    // Fungsi ini dipanggil dari GameManager setiap kali skor bertambah
    public void UpdateStatusPintu(int skorSaatIni)
    {
        if (!isUnlocked && skorSaatIni >= skorMinimal)
        {
            BukaPintu();
        }
    }

    public void KunciPintu()
    {
        isUnlocked = false;
        if (spriteRenderer != null && spriteLocked != null)
            spriteRenderer.sprite = spriteLocked;

        if (solidBlocker != null) solidBlocker.enabled = true;
        if (winTrigger != null) winTrigger.enabled = false;
    }

    public void BukaPintu()
    {
        isUnlocked = true;
        if (spriteRenderer != null && spriteUnlocked != null)
            spriteRenderer.sprite = spriteUnlocked;

        if (solidBlocker != null) solidBlocker.enabled = false;
        if (winTrigger != null) winTrigger.enabled = true;
        Debug.Log("Skor 500 tercapai! Pintu Exit sekarang TERBUKA.");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isUnlocked && other.CompareTag("Player"))
        {
            Debug.Log("Player masuk Exit! Memicu Win Screen.");
            // Nanti Nurhidayah tinggal sambungkan pemanggilan Win Screen di sini, misal:
            // GameManager.Instance.TriggerWin();
        }
    }
}
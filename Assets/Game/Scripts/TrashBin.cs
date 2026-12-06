using System.Collections;
using UnityEngine;

public class TrashBin : MonoBehaviour
{
    [Header("Bin Information")]
    [SerializeField] private TrashCategory acceptedCategory;

    [Header("References")]
    [SerializeField] private EcoBotGameManager gameManager;

    [Header("Deposit Settings")]
    [SerializeField] private float secondItemDelay = 2f;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip correctDepositClip;
    [SerializeField] private AudioClip wrongDepositClip;

    private Coroutine depositRoutine;
    private InventoryManager currentInventory;

    private void Awake()
    {
        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Hanya collider utama Eco-Bot yang boleh memulai penyetoran.
        InventoryManager inventory =
            other.GetComponent<InventoryManager>();

        if (inventory == null)
            return;

        // Cegah proses penyetoran ganda.
        if (depositRoutine != null)
            return;

        currentInventory = inventory;

        if (!inventory.HasItems())
        {
            Debug.Log("Inventaris kosong.");
            return;
        }

        depositRoutine = StartCoroutine(
            ProcessInventory(inventory)
        );
    }

    private IEnumerator ProcessInventory(
        InventoryManager inventory)
    {
        // Simpan urutan item saat memasuki DepositZone.
        TrashItem firstItem = inventory.GetItemAt(0);
        TrashItem secondItem = inventory.GetItemAt(1);

        // Proses inventaris pertama.
        ProcessSingleItem(inventory, firstItem);

        // Jika item kedua tersedia, tunggu sebelum memprosesnya.
        if (secondItem != null)
        {
            yield return new WaitForSeconds(secondItemDelay);

            // Pastikan pemain masih berada di area.
            if (currentInventory != inventory)
            {
                depositRoutine = null;
                yield break;
            }

            // Pastikan item kedua masih ada di inventaris.
            if (inventory.ContainsItem(secondItem))
            {
                ProcessSingleItem(inventory, secondItem);
            }
        }

        depositRoutine = null;
        currentInventory = null;
    }

    private void ProcessSingleItem(
        InventoryManager inventory,
        TrashItem item)
    {
        if (item == null || !inventory.ContainsItem(item))
            return;

        if (item.Category == acceptedCategory)
        {
            bool success = inventory.RemoveDepositedItem(item);

            if (!success)
                return;

            // Putar SFX setor benar
            if (sfxSource != null && correctDepositClip != null)
                sfxSource.PlayOneShot(correctDepositClip);

            Debug.Log(
                "Berhasil menyetorkan " + item.Category
            );

            if (gameManager != null)
            {
                gameManager.RegisterCorrectDeposit(
                    item.Category
                );

                gameManager.CheckWinCondition();
            }
            else
            {
                Debug.LogError(
                    "GameManager belum dihubungkan pada " +
                    gameObject.name
                );
            }
        }
        else
        {
            // Putar SFX salah pilah
            if (sfxSource != null && wrongDepositClip != null)
                sfxSource.PlayOneShot(wrongDepositClip);

            Debug.Log(
                "Sampah " + item.Category +
                " tidak sesuai dengan " + acceptedCategory
            );

            if (gameManager != null)
            {
                gameManager.RegisterWrongDeposit();
            }
            else
            {
                Debug.LogError(
                    "GameManager belum dihubungkan pada " +
                    gameObject.name
                );
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        InventoryManager inventory =
            other.GetComponentInParent<InventoryManager>();

        if (inventory == null || inventory != currentInventory)
            return;

        currentInventory = null;

        if (depositRoutine != null)
        {
            StopCoroutine(depositRoutine);
            depositRoutine = null;

            Debug.Log(
                "Pemain meninggalkan DepositZone. " +
                "Proses penyetoran berikutnya dibatalkan."
            );
        }
    }

    private void OnDisable()
    {
        if (depositRoutine != null)
        {
            StopCoroutine(depositRoutine);
            depositRoutine = null;
        }

        currentInventory = null;
    }
}
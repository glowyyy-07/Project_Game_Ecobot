
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    [Header("Inventory Settings")]
    [SerializeField] private int maxCapacity = 2;

    [Header("Inventory UI")]
    [SerializeField] private Image[] slotIcons;

    [Header("Category Indicator UI")]
    [SerializeField] private WasteIndicatorUI wasteIndicatorUI;

    private readonly List<TrashItem> items =
        new List<TrashItem>();

    public int CurrentCount => items.Count;
    public int MaxCapacity => maxCapacity;
    public bool IsFull => items.Count >= maxCapacity;

    public IReadOnlyList<TrashItem> Items => items;

    private void Start()
    {
        UpdateInventoryUI();
    }

    public bool TryAddTrash(TrashItem trash)
    {
        if (trash == null || IsFull || items.Contains(trash))
            return false;

        items.Add(trash);

        trash.gameObject.SetActive(false);

        UpdateInventoryUI();

        Debug.Log(
            "Sampah masuk inventaris " + items.Count +
            ": " + trash.Category
        );

        return true;
    }

    // Mengambil item berdasarkan urutan inventaris.
    public TrashItem GetItemAt(int index)
    {
        if (index < 0 || index >= items.Count)
            return null;

        return items[index];
    }

    // Memeriksa apakah item masih berada di inventaris.
    public bool ContainsItem(TrashItem trash)
    {
        return trash != null && items.Contains(trash);
    }

    // Menghapus dan menghancurkan item yang berhasil disetorkan.
    public bool RemoveDepositedItem(TrashItem trash)
    {
        if (trash == null || !items.Contains(trash))
            return false;

        items.Remove(trash);

        Destroy(trash.gameObject);

        UpdateInventoryUI();

        return true;
    }

    public bool HasItems()
    {
        return items.Count > 0;
    }

    private void UpdateInventoryUI()
    {
        if (slotIcons == null)
            return;

        for (int i = 0; i < slotIcons.Length; i++)
        {
            if (slotIcons[i] == null)
                continue;

            if (i < items.Count && items[i] != null)
            {
                SpriteRenderer itemRenderer =
                    items[i].GetComponent<SpriteRenderer>();

                if (itemRenderer != null)
                {
                    slotIcons[i].sprite = itemRenderer.sprite;
                    slotIcons[i].enabled = true;
                    slotIcons[i].preserveAspect = true;
                }
                else
                {
                    slotIcons[i].sprite = null;
                    slotIcons[i].enabled = false;
                }
            }
            else
            {
                slotIcons[i].sprite = null;
                slotIcons[i].enabled = false;
            }
        }
        if (wasteIndicatorUI != null)
            {
                wasteIndicatorUI.UpdateIndicators(items);
            }
    }
}


using System.Collections.Generic;
using UnityEngine;

public class WasteIndicatorUI : MonoBehaviour
{
    [System.Serializable]
    public class CategoryIndicator
    {
        public TrashCategory category;
        public GameObject statusObject;
    }

    [Header("Category Status Indicators")]
    [SerializeField]
    private CategoryIndicator[] indicators;

    public void UpdateIndicators(
        IReadOnlyList<TrashItem> items)
    {
        if (indicators == null)
            return;

        foreach (CategoryIndicator indicator in indicators)
        {
            if (indicator == null ||
                indicator.statusObject == null)
                continue;

            bool hasCategory = false;

            if (items != null)
            {
                foreach (TrashItem item in items)
                {
                    if (item != null &&
                        item.Category == indicator.category)
                    {
                        hasCategory = true;
                        break;
                    }
                }
            }

            indicator.statusObject.SetActive(hasCategory);
        }
    }
}

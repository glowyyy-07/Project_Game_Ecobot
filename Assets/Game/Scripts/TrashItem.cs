
using UnityEngine;

public enum TrashCategory
{
    Organic,
    NonOrganic,
    B3
}

public class TrashItem : MonoBehaviour
{
    [Header("Trash Information")]
    [SerializeField] private TrashCategory category;

    public TrashCategory Category => category;
}

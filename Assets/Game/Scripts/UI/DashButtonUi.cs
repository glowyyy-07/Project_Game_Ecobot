
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DashButtonUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EcoBotController player;

    [Header("Button Components")]
    [SerializeField] private Button dashButton;
    [SerializeField] private Image dashBackground;
    [SerializeField] private Image dashIcon;

    [Header("Button Colors")]
    [SerializeField] private Color readyBackgroundColor = Color.white;
    [SerializeField] private Color cooldownBackgroundColor =
        new Color(0.45f, 0.45f, 0.45f, 1f);

    [SerializeField] private Color readyIconColor = Color.white;
    [SerializeField] private Color cooldownIconColor =
        new Color(0.55f, 0.55f, 0.55f, 1f);

    [Header("Cooldown Text (Optional)")]
    [SerializeField] private TMP_Text cooldownText;

    private void Update()
    {
        if (player == null)
            return;

        UpdateButtonAppearance();
    }

    private void UpdateButtonAppearance()
    {
        bool canDash = player.CanDash;

        if (dashButton != null)
            dashButton.interactable = canDash;

        if (dashBackground != null)
        {
            dashBackground.color = canDash
                ? readyBackgroundColor
                : cooldownBackgroundColor;
        }

        if (dashIcon != null)
        {
            dashIcon.color = canDash
                ? readyIconColor
                : cooldownIconColor;
        }

        if (cooldownText != null)
        {
            if (player.DashCooldownRemaining > 0f)
            {
                cooldownText.gameObject.SetActive(true);

                cooldownText.text =
                    Mathf.CeilToInt(
                        player.DashCooldownRemaining
                    ).ToString();
            }
            else
            {
                cooldownText.gameObject.SetActive(false);
            }
        }
    }
}

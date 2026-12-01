
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour
{
    [Header("Score UI")]
    [SerializeField] private TMP_Text scoreText;

    [Header("Error UI")]
    [SerializeField] private Image[] errorIndicators;
    [SerializeField] private Sprite emptySprite;
    [SerializeField] private Sprite crossSprite;

    public void UpdateScore(int score)
    {
        if (scoreText == null)
            return;

        scoreText.text = score.ToString("000");
    }

    public void UpdateErrors(int errors)
    {
        if (errorIndicators == null)
            return;

        for (int i = 0; i < errorIndicators.Length; i++)
        {
            if (errorIndicators[i] == null)
                continue;

            errorIndicators[i].sprite =
                i < errors ? crossSprite : emptySprite;
        }
    }
}

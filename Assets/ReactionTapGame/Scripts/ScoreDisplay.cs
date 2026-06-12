using TMPro;
using UnityEngine;

/// <summary>
/// Updates UI when the player collects tiles.
/// Connect to Collector → On Value Collected in the Inspector.
/// </summary>
public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    private int score;

    private void Start()
    {
        UpdateText();
    }

    public void AddScore(int value)
    {
        score += value;
        UpdateText();
    }

    private void UpdateText()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";
    }
}

using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text scoreText;
    public Text crystalText;

    private int score = 0;
    private int total = 0;

    void Start()
    {
        LevelManager lm = FindObjectOfType<LevelManager>();
        if (lm) total = lm.totalCrystals;
        UpdateUI();
    }

    public void SetScore(int s)
    {
        score = s;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = $"Score: {score}";
        if (crystalText) crystalText.text = $"Crystals: {score}/{total}";
    }
}

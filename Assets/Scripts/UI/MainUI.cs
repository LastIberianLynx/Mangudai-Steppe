using TMPro;
using UnityEngine;

public class MainUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI livesText; // drag your AmmoText here
    [SerializeField] private TextMeshProUGUI ammoText; 
    [SerializeField] private TextMeshProUGUI scoreText; 
    [SerializeField] private SnakeManager snakeManager; // reference to your SnakeManager

    private float lastAmmo = -1;

    // 2 ways of doing it, by tick, update the ammo,
    // or by event (more performant), livestext

    private void Update()
    {
        if (snakeManager != null && ammoText != null)
        {
            if (snakeManager.Ammo != lastAmmo) // a little optimization
            {
                ammoText.text = $"Ammo: {snakeManager.Ammo}";
                lastAmmo = snakeManager.Ammo;
            }
            ammoText.text = $"Ammo: {snakeManager.Ammo}";
        }
    }

    private void OnEnable()
    {
        if (snakeManager != null)
        {

            snakeManager.OnLivesChanged += UpdateLivesText; //this is how you bind in unity ?
            snakeManager.OnScoreChanged += UpdateScoreText;
        }
    }

    private void OnDisable()
    {
        if (snakeManager != null)
            snakeManager.OnLivesChanged -= UpdateLivesText;
            snakeManager.OnScoreChanged -= UpdateScoreText;
    }

    private void UpdateLivesText(int currentLives)
    {
        livesText.text = $"Lives: {currentLives}";
    }

    private void UpdateScoreText(float currentScore)
    {
        scoreText.text = $"Score: {currentScore}";
    }
}

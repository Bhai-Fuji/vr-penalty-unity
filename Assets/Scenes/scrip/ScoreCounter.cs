using UnityEngine;
using TMPro;

public class GoalCounter : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public Spawner ballSpawner;

    private int goals = 0;
    private int totalBalls = 0;

    void Start()
    {
        UpdateScoreText();
    }

    public void OnBallSpawned()
    {
        totalBalls++;
        UpdateScoreText();
        Debug.Log("ћ€ч создан. ¬сего м€чей: " + totalBalls);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Gball"))
        {
            goals++;
            UpdateScoreText();

            // «вук гола
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayGoalSound();

            Debug.Log("√ќЋ! —чЄт: " + goals + "/" + totalBalls);
            Destroy(other.gameObject);
        }
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + goals + "/" + totalBalls;
    }
}
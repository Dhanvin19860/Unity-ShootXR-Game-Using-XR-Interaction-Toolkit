using UnityEngine;
using TMPro;

public class EndPanel : MonoBehaviour
{
    public GameObject endPanel;
    public GameObject gamePanel;
    public GameObject startPanel;
    public TextMeshProUGUI finalScoreText;

    public void ShowEnd()
    {
        Time.timeScale = 0f;

        if (finalScoreText != null)
        {
            finalScoreText.text = "Score: " + Target.score;
        }

        if (endPanel != null)
            endPanel.SetActive(true);

        if (gamePanel != null)
            gamePanel.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        Target.score = 0;

        if (endPanel != null)
            endPanel.SetActive(false);

        if (gamePanel != null)
            gamePanel.SetActive(false);

        if (startPanel != null)
            startPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
using UnityEngine;
using TMPro;

public class GamePanel : MonoBehaviour
{
    public float totalTime = 30f;
    public TextMeshProUGUI timerText;
    public GameObject endPanel;
    public GameObject gamePanel;

    private float timeLeft;

    void Start()
    {
        timeLeft = totalTime;
        if (timerText != null)
            timerText.text = totalTime.ToString("0");
    }

    void Update()
    {
        if (timeLeft > 0f)
        {
            timeLeft -= Time.deltaTime;
            if (timerText != null)
                timerText.text = Mathf.Ceil(timeLeft).ToString();

            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                if (timerText != null)
                    timerText.text = "0";

                if (endPanel != null)
                    endPanel.SetActive(true);

                if (gamePanel != null)
                    gamePanel.SetActive(false);

                Time.timeScale = 0f;
                enabled = false;
            }
        }
    }
}
using UnityEngine;

public class StartPanel : MonoBehaviour
{
    public GameObject startPanel;
    public GameObject gamePanel;
    public GameObject endPanel;

    void Start()
    {
        Time.timeScale = 0f;

        startPanel.SetActive(true);
        gamePanel.SetActive(false);
        endPanel.SetActive(false);
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        startPanel.SetActive(false);
        gamePanel.SetActive(true);
        endPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private GameObject PausePanel;
    private bool isPaused;   


    // Start is called before the first frame update
    void Start()
    {
        losePanel.SetActive(false);
        PausePanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (player.playerDies())
        {
            Time.timeScale = 0f;
            AudioManager.Instance.musicSource.Stop();
            losePanel.SetActive(true);
        }

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPaused)
            {
                pauseGame();
            }
            else
            {
                resumeGame();
            }
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("UICanvas");
    }

    public void pauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        audioManager.PauseMusic();
        PausePanel.SetActive(true);

    }

    public void resumeGame()
    {
        isPaused = false;
        Time.timeScale = 0f;
        audioManager.ResumeMusic();
        PausePanel.SetActive(false);

    }
}

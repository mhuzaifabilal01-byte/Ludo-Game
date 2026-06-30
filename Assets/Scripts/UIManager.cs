using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject pauseMenuPanel;
    public AudioSource buttonClickSound;
    public GameObject gamePanel;
    public GameObject mainMenuPanel;
    public GameObject pauseButton;
    public GameObject ludoIcon;
    public void PauseButton()
    {
        buttonClickSound.Play();
        Time.timeScale = 0.0f;
        pauseMenuPanel.SetActive(true);
    }
    public void ResumeButton()
    {
        buttonClickSound.Play();
        Time.timeScale = 1.0f;
        pauseMenuPanel.SetActive(false);
    }
    public void LoadMainMenu()
    {
        pauseButton.SetActive(false);
        buttonClickSound.Play();
        Time.timeScale = 1.0f;
        mainMenuPanel.SetActive(true);
        ludoIcon.SetActive(true);
        pauseMenuPanel.SetActive(false);
        gamePanel.SetActive(false);
    }
    public void RestartButton()
    {
        if (buttonClickSound != null)
        {
            buttonClickSound.Play();
        }
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
            ludoIcon?.SetActive(false);
        }
        if (gamePanel != null)
        {
            gamePanel.SetActive(true);
        }   
    }
    public void Game1()
    {
        pauseButton.SetActive(true);
        GameManager.instance.totalPlayersCanPlay = 2;
        mainMenuPanel.SetActive(false);
        ludoIcon.SetActive(false);
        gamePanel.SetActive(true);
        Game1Setting();

    }
    public void Game2()
    {
        pauseButton.SetActive(true);
        GameManager.instance.totalPlayersCanPlay = 3;
        mainMenuPanel.SetActive(false);
        ludoIcon.SetActive(false);
        gamePanel.SetActive(true);
        Game2Setting();
    }
    public void Game3()
    {
        pauseButton.SetActive(true);
        GameManager.instance.totalPlayersCanPlay = 4;
        mainMenuPanel.SetActive(false);
        ludoIcon.SetActive(false);
        gamePanel.SetActive(true);
        Game3Setting();
    }
    public void Game4()
    {
        pauseButton.SetActive(true);
        GameManager.instance.totalPlayersCanPlay = 1;
        mainMenuPanel.SetActive(false);
        ludoIcon.SetActive(false);
        gamePanel.SetActive(true);
        Game1Setting();
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    private void Game1Setting()
    {
        HidePlayer(GameManager.instance.redPlayerPieces);
        HidePlayer(GameManager.instance.yellowPlayerPieces);
        ShowPlayer(GameManager.instance.bluePlayerPieces);
        ShowPlayer(GameManager.instance.greenPlayerPieces);
    }
    private void Game2Setting()
    {
        HidePlayer(GameManager.instance.yellowPlayerPieces);
        ShowPlayer(GameManager.instance.redPlayerPieces);
        ShowPlayer(GameManager.instance.bluePlayerPieces);
        ShowPlayer(GameManager.instance.greenPlayerPieces);
    }
    private void Game3Setting()
    {
        ShowPlayer(GameManager.instance.redPlayerPieces);
        ShowPlayer(GameManager.instance.bluePlayerPieces);
        ShowPlayer(GameManager.instance.greenPlayerPieces);
        ShowPlayer(GameManager.instance.yellowPlayerPieces);
    }
    private void HidePlayer(PlayerPieces[] playerPieces)
    {
        for(int i = 0; i < playerPieces.Length; i++)
        {
            playerPieces[i].gameObject.SetActive(false);
        }
    }
    private void ShowPlayer(PlayerPieces[] playerPieces)
    {
        for (int i = 0; i < playerPieces.Length; i++)
        {
            playerPieces[i].gameObject.SetActive(true);
        }
    }
}

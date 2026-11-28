using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour {
    
    [Header("HUD panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject controlPanel;
    [SerializeField] private GameObject volumePanel;
    [SerializeField] private GameObject endGamePanel;

    [Header("End Game elements")]
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private Image background;

    private bool isPaused = false;

    void Start(){
        if (pausePanel != null){ pausePanel.SetActive(false); }
        if (controlPanel != null){ controlPanel.SetActive(false); }
        if (volumePanel != null){ volumePanel.SetActive(false); }
        if (endGamePanel != null){ endGamePanel.SetActive(false); }

        Time.timeScale = 1f;
    }

    // Esc for pause
    void Update(){
        // Allow to pause if endGame is not active
        if (endGamePanel.activeSelf) return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame){
            
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause(){
        pausePanel.SetActive(true);

        Time.timeScale = 0f;

        isPaused = true;
    }

    public void Resume(){
        pausePanel.SetActive(false);
        controlPanel.SetActive(false);
        volumePanel.SetActive(false);

        Time.timeScale = 1f;

        isPaused = false;
    }

    public void SeeControls(){
        pausePanel.SetActive(false);
        controlPanel.SetActive(true); 
    }

    public void OpenVolume(){
        pausePanel.SetActive(false);
        volumePanel.SetActive(true);
    }

    public void Back(){
        pausePanel.SetActive(true);
        controlPanel.SetActive(false);
        volumePanel.SetActive(false);
    }

    /// <summary>
    /// Is opened when the player die or reach the objective
    /// </summary>
    public void SeeEndGamePanel(bool victory){
        endGamePanel.SetActive(true);

        if (victory){
            resultText.SetText("DELIVERY SUCCESSFUL!");
            background.color = new Color(0f, 1f, 0f, 0.5f);
        }else{
            resultText.SetText("DELIVERY FAILED!");
            background.color = new Color(1f, 0f, 0f, 0.5f);
        }
    }

    public void RetryLevel(){
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu(){
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}

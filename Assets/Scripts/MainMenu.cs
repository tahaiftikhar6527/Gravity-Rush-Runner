using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        Time.timeScale = 1; 
        int hs = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score: " + hs;
    }

    void Update()
    {

    }

    public void PlayGame() {
        SceneManager.LoadScene("Game"); 
    }

    public void QuitGame()
    {
        Debug.Log("Quit!");
        Application.Quit();
    }
}

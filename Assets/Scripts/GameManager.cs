using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Transform player;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI messageText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;

    public AudioSource audioSource;
    public AudioClip flipSound;
    public AudioClip coinSound;
    public AudioClip gemSound;
    public AudioClip deathSound;

    public int difficulty = 1; 

    int coins=0;
    int Gems = 0;
    int score;
    float t = 0;
    float timer2 = 0f; 
    float startX;
    float msgTime=0f;
    bool gameOver = false;
    bool paused = false; 

    void Start()
    {
        Time.timeScale = 1;
        startX = player.position.x;
        gameOverPanel.SetActive(false);
        messageText.text = "Press SPACE, click or tap to flip gravity!";
        msgTime = 3f;
        
    }

    void Update()
    {
        if (gameOver == true) {
            return;
        }

        t = t + Time.deltaTime;
        timer2 += Time.deltaTime;

      
        if (timer2 >= 30)
        {
            timer2 = 0;
            if (difficulty < 5 && t < 150)
            {
                difficulty = difficulty + 1;
            }
            else
            {
                difficulty = Random.Range(1, 6); 
            }
        }

        score = (int)(player.position.x - startX) + coins * 10 + Gems * 50;

        int minutes = (int)(t / 60);
        int seconds = (int)(t % 60);
        string secs = seconds.ToString();
        if (seconds < 10)
        {
            secs = "0" + seconds; 
        }

        scoreText.text = "Score: " + score;
        coinText.text = "Coins: " + coins + "   Gems: " + Gems;
        timeText.text = "Time: " + minutes + ":" + secs;

        if (msgTime > 0)
        {
            msgTime -= Time.deltaTime;
            if (msgTime <= 0) {
                messageText.text = "";
            }
        }
    }

    void ShowMessage(string message, float time)
    {
        messageText.text = message;
        msgTime = time;
    }

    public void AddCoin()
    {
        coins = coins + 1;
        if (coinSound != null)
            audioSource.PlayOneShot(coinSound);
    }

    public void AddGem() {
        Gems++;
        if (gemSound != null)
        {
            audioSource.PlayOneShot(gemSound);
        }
    }

    public void PlayFlipSound()
    {
        if(flipSound != null) audioSource.PlayOneShot(flipSound);
    }

    public void GameOver()
    {
        
        if (gameOver == true)
            return;

        gameOver = true;
        if (deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
            finalScoreText.text = "New High Score: " + score;
            highScoreText.text = "Best: " + score;
        }
        else
        {
            finalScoreText.text = "Score: " + score;
            highScoreText.text = "Best: " + highScore;
        }

        messageText.text = "";
        gameOverPanel.SetActive(true);
        Time.timeScale = 0; //pause
    }

    public void Retry()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("Game");
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}

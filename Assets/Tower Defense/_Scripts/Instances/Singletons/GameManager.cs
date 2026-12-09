using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private AudioClip pauseSFX, unpauseSFX,baseHurtSFX,hpWarningSFX, gameOverSFX, victorySFX;
    [SerializeField] private TMP_Text healthText, moneyText;
    [SerializeField] private GameObject gameOverScreen, victoryScreen, pauseButton;

    public bool IsGameOver { get; private set; } = false;
    public bool IsGamePaused { get; private set; }

    private int currentLevel = 1;
    public int playerHealth { get; private set; } = 10;
    public int playerMoney { get; private set; } = 50;
    public int playerLevel { get; private set; } = 1;
    public int numberOfWaves { get; private set; } = 10;

    private void OnDisable()
    {
        IsGamePaused = false;
        IsGameOver = false;
    }

    private void OnEnable()
    {
        IsGamePaused = false;
    }


    private void Start()
    {
        playerHealth = 10;
        pauseButton.SetActive(true);
        gameOverScreen.SetActive(false);
        StartEnemyWaves();
        healthText.text = playerHealth.ToString();
        moneyText.text = playerMoney.ToString();
    }

    /// <summary>
    /// Used to modify the player's stats without directly accessing the variables. This method takes a string to determine which stat to modify and an integer amount to add or subtract from that stat.
    /// </summary>
    /// <param name="valueType">The type of value to change ("Health", "Money", or "Level").</param>
    /// <param name="amount">The amount to add or subtract from the specified value.</param>
    public void ChangeValue(string valueType, int amount)
    {
        switch (valueType)
        {
            case "Health":
                int healthBeforeChange = playerHealth;
                playerHealth += amount;
                if (playerHealth < healthBeforeChange)
                {
                    if (playerHealth <= 0)
                    {
                        IsGameOver = true;
                        Debug.Log("Game Over!");
                        GameOver();
                    }
                    else if (playerHealth <= 2)
                    {
                        AudioManager.Instance.PlayEffect(hpWarningSFX);
                    }
                    else AudioManager.Instance.PlayEffect(baseHurtSFX,0.6f,0.9f,1.1f);
                }
                break;
            case "Money":
                playerMoney += amount;
                break;
            case "Level":
                playerLevel += amount;
                break;
            default:
                Debug.LogWarning($"Unknown value type: {valueType}");
                break;
        }
        healthText.text = playerHealth.ToString();
        moneyText.text = playerMoney.ToString();

    }

    private void StartEnemyWaves() 
    {
        StartCoroutine(EnemyManager.Instance.GenerateWave());
    }

    public void EndLevel()
    {
        Debug.Log("Level Complete!");
        currentLevel++;
        playerMoney = 75 * currentLevel;
        AudioManager.Instance.ToggleSoundPause("All", true);
        AudioManager.Instance.PlayEffect(victorySFX);
        IsGamePaused = true;
        IsGameOver = true;
        Time.timeScale = 0f;
        pauseButton.SetActive(false);
        victoryScreen.SetActive(true);
    }

    private void GameOver()
    {
        AudioManager.Instance.ToggleSoundPause("All", true);
        AudioManager.Instance.PlayEffect(gameOverSFX);
        IsGamePaused = true;
        Time.timeScale = 0f;
        pauseButton.SetActive(false);
        gameOverScreen.SetActive(true);
    }

    public void PauseGame()
    {
        AudioManager.Instance.ToggleSoundPause("All", true);
        AudioManager.Instance.PlayEffect(pauseSFX);
        IsGamePaused = true;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        AudioManager.Instance.ToggleSoundPause("All", false);
        AudioManager.Instance.PlayEffect(unpauseSFX);
        IsGamePaused = false;
        Time.timeScale = 1f;
    }

    
}

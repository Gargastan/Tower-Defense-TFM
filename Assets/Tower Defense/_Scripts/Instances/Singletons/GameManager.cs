using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private AudioClip pauseSFX, unpauseSFX;
    [SerializeField] private TMP_Text healthText, moneyText;
    public bool IsGamePaused { get; private set; }
    public int playerHealth { get; private set; } = 10;
    public int playerMoney { get; private set; } = 100;
    public int playerLevel { get; private set; } = 1;

    private void Start()
    {
        StartCoroutine(EnemyWaves());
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
                playerHealth += amount;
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

        if (playerHealth <= 0)
        {
            Debug.Log("Game Over!");
            // Implement game over logic here
        }
    }

    private IEnumerator EnemyWaves()
    {
        while (true)
        {
            if (!IsGamePaused)
            {
                StartCoroutine(EnemyManager.Instance.GenerateWave());
            }

            yield return new WaitForSeconds(playerLevel*20 +8); 
        }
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

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;


public class EnemyManager : Singleton<EnemyManager>
{
    [SerializeField] private Enemy[] enemyPrefabs;
    private List<Enemy> spawnedEnemies = new List<Enemy>();
    public List<Enemy> SpawnedEnemies => spawnedEnemies;

    [SerializeField] private TextMeshProUGUI waveDisplay, eventDisplay;
    public int currentWave { get; private set; } = 0;

    private Transform enemySpawn;

    private int waveBudget = 5;

    [SerializeField] private AudioClip waveStartSFX, waveEndSFX;

    private void Start()
    {
        enemySpawn = GameObject.FindGameObjectWithTag("EnemySpawn").transform;
        waveDisplay.text = $"Wave: 0 / {GameManager.Instance.numberOfWaves}";
    }

    /// <summary>
    /// An arbitrary number that increases with the player's level, used to determine how many enemies can be spawned in a wave.
    /// </summary>
    /// <returns></returns>
    private int maxBudget() { return waveBudget + 5 * GameManager.Instance.playerLevel; }
    /// <summary>
    /// This method calculates the cost of an enemy based on its health, speed, and damage. The cost is calculated as the sum of the enemy's health multiplied by its speed (divided by 10), plus its damage, minus 2.
    /// The result is rounded to the nearest integer and clamped to a minimum value of 1.
    /// </summary>
    /// <param name="enemy">The enemy to calculate the cost for.</param>
    /// <returns>The calculated cost of the enemy.</returns>
    private int enemyCost(Enemy enemy) { return Mathf.RoundToInt(Mathf.Max(1,Mathf.RoundToInt(Mathf.Max(1,enemy.MyEnemyData.EnemyHealth/2) * Mathf.Max(1,enemy.MyEnemyData.EnemySpeed/4)) + Mathf.RoundToInt(enemy.MyEnemyData.EnemyDamage) - 2)); }

    /// <summary>
    /// A method that generates a wave of enemies based on the current budget.
    /// It randomly selects enemies from the enemyPrefabs array and instantiates them at the enemySpawn position, while ensuring that the total cost of the spawned enemies does not exceed the current budget.
    /// </summary>
    public IEnumerator GenerateWave()
    {
        AudioManager.Instance.PlayEffect(waveStartSFX);
        yield return new WaitForSeconds(1.5f);

        waveDisplay.text = $"Wave: {++currentWave} / {GameManager.Instance.numberOfWaves}";

        int currentBudget = maxBudget();
        int[] enemyCosts = new int[enemyPrefabs.Length];
        for (int i = 0; i < enemyPrefabs.Length; i++) enemyCosts[i] = enemyCost(enemyPrefabs[i]);

        var affordableUnits = new List<int>();

        while (true)
        {
            affordableUnits.Clear();
            for (int i = 0; i < enemyCosts.Length; i++)
                if (enemyCosts[i] <= currentBudget && i <= currentWave-1) affordableUnits.Add(i);

            if (affordableUnits.Count == 0) break;

            int randomIndex = affordableUnits[Random.Range(0, affordableUnits.Count)];
            if (enemyCosts[randomIndex] <= currentBudget)
            {
                ObjectPool<Enemy> pool = PoolManager.Instance.GetEnemyPool(enemyPrefabs[randomIndex]);
                Enemy enemy = pool.Get();
                enemy.GetPool(pool);
                enemy.transform.position = enemySpawn.position;
                enemy.transform.rotation = enemySpawn.rotation;
                spawnedEnemies.Add(enemy);
                enemy.Initialize(LevelPathing.Instance.GetPath(Random.Range(0, LevelPathing.Instance.PathCount)));
                currentBudget -= enemyCosts[randomIndex];
                Debug.Log($"Spawned {enemy.name} with cost {enemyCosts[randomIndex]}. Remaining budget: {currentBudget}");
            }
            yield return new WaitForSeconds(Mathf.Max(0.1f, 2 - currentWave * 0.2f));
        }
        GameManager.Instance.ChangeValue("Level", 1);
     
        StartCoroutine(CheckForEnd());
    }

   

    /// <summary>
    /// Checks if all enemies have been defeated and determines whether to end the level or start a new wave. 
    /// If all enemies are defeated and the game is not over, it displays a message indicating that the current wave has been completed, waits for a few seconds, and then starts the next wave if there are more waves remaining.
    /// If all waves have been completed, it ends the level.
    /// </summary>
    /// <returns></returns>
    private IEnumerator CheckForEnd()
    {
        while (spawnedEnemies.Count > 0)
            yield return null;

        if (GameManager.Instance.IsGameOver)
            yield break;

        else if(currentWave >= GameManager.Instance.numberOfWaves) 
            GameManager.Instance.EndLevel();

        else
        {
            eventDisplay.text = "Wave " + currentWave + " completed!";

            yield return new WaitForSeconds(1f);

           StartCoroutine(Fade(eventDisplay.GetComponent<CanvasGroup>(), 0f, 1f, 1f));

            AudioManager.Instance.PlayEffect(waveEndSFX);

            yield return new WaitForSeconds(3f);

            StartCoroutine(Fade(eventDisplay.GetComponent<CanvasGroup>(), 1f, 0f, 1f));

            yield return new WaitForSeconds(4f);

            GameManager.Instance.ChangeValue("Money", 10 * currentWave);
            StartCoroutine(GenerateWave());
        }
        
    }
    private IEnumerator Fade(CanvasGroup group, float start, float end, float duration)
    {
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            group.alpha = Mathf.Lerp(start, end, elapsedTime / duration);
            yield return null;
        }
        group.alpha = end;
    }

    /// <summary>
    /// Starts a visual effect on the given SpriteRenderer to indicate that it has taken damage. The effect consists of flashing the sprite red for a brief moment before returning to its original color.
    /// </summary>
    /// <param name="spriteRenderer">The SpriteRenderer to apply the damage visual effect to.</param>
    public void DamageVisual(SpriteRenderer spriteRenderer)
    {
        StartCoroutine(FlashRed(spriteRenderer));
    }

    /// <summary>
    /// Coroutine called by DamageVisual.
    /// </summary>
    /// <param name="spriteRenderer">The SpriteRenderer to apply the damage visual effect to.</param>
    /// <returns></returns>
    private IEnumerator FlashRed(SpriteRenderer spriteRenderer)
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        if (spriteRenderer != null)
            spriteRenderer.color = Color.white;
    }
}
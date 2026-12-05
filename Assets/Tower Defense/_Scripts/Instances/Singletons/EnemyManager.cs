using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyManager : Singleton<EnemyManager>
{
    [SerializeField] private Enemy[] enemyPrefabs;
    private List<Enemy> spawnedEnemies = new List<Enemy>();
    public List<Enemy> SpawnedEnemies => spawnedEnemies;

    [SerializeField] private TextMeshProUGUI waveDisplay;
    public int currentWave { get; private set; } = 0;

    private Transform enemySpawn;

    private int waveBudget = 0;

    private void Start()
    {
        enemySpawn = GameObject.FindGameObjectWithTag("EnemySpawn").transform;
        waveDisplay.text = $"Wave: 0 / {GameManager.Instance.numberOfWaves}";
    }

    /// <summary>
    /// An arbitrary number that increases with the player's level, used to determine how many enemies can be spawned in a wave.
    /// </summary>
    /// <returns></returns>
    private int maxBudget() { return waveBudget + 3 * GameManager.Instance.playerLevel; }
    /// <summary>
    /// The cost of an enemy is calculated by 1/10th of its health + its damage + its speed - 2.
    /// </summary>
    /// <param name="enemy">The enemy to calculate the cost for.</param>
    /// <returns>The calculated cost of the enemy.</returns>
    private int enemyCost(Enemy enemy) { return Mathf.RoundToInt(enemy.MyEnemyData.EnemyHealth/10)+Mathf.RoundToInt(enemy.MyEnemyData.EnemyDamage)+Mathf.RoundToInt(enemy.MyEnemyData.EnemySpeed/2) - 2; }

    /// <summary>
    /// A method that generates a wave of enemies based on the current budget.
    /// It randomly selects enemies from the enemyPrefabs array and instantiates them at the enemySpawn position, while ensuring that the total cost of the spawned enemies does not exceed the current budget.
    /// </summary>
    public IEnumerator GenerateWave()
    {
        yield return new WaitForSeconds(2f);

        int currentBudget = maxBudget();
        int[] enemyCosts = new int[enemyPrefabs.Length];
        for (int i = 0; i < enemyPrefabs.Length; i++) enemyCosts[i] = enemyCost(enemyPrefabs[i]);

        var affordableUnits = new List<int>();

        while (true)
        {
            affordableUnits.Clear();
            for (int i = 0; i < enemyCosts.Length; i++)
                if (enemyCosts[i] <= currentBudget) affordableUnits.Add(i);

            if (affordableUnits.Count == 0) break;

            int randomIndex = Random.Range(0, enemyPrefabs.Length);
            if (enemyCosts[randomIndex] <= currentBudget)
            {

                Enemy enemy = Instantiate(enemyPrefabs[randomIndex], enemySpawn.position, enemySpawn.rotation);
                spawnedEnemies.Add(enemy);
                enemy.Initialize(LevelPathing.Instance.GetPath(Random.Range(0, LevelPathing.Instance.PathCount)));
                currentBudget -= enemyCosts[randomIndex];
                Debug.Log($"Spawned {enemy.name} with cost {enemyCosts[randomIndex]}. Remaining budget: {currentBudget}");
            }
            yield return new WaitForSeconds(2f);
        }
        GameManager.Instance.ChangeValue("Level", 1);
        if(currentWave >= GameManager.Instance.numberOfWaves)
        {
            StartCoroutine(CheckForEnd());
            StopCoroutine(GenerateWave());
            yield break;
        }
        StopCoroutine(GenerateWave());
        StartCoroutine(WaveCooldown());
    }

    /// <summary>
    /// Checks if there are any spawned enemies left. If there are no spawned enemies, it calls the EndLevel method from the GameManager and stops. This is used to determine when a level has been completed.
    /// </summary>
    /// <returns></returns>
    private IEnumerator CheckForEnd()
    {
        while (spawnedEnemies.Count > 0)
            yield return null;

        GameManager.Instance.EndLevel();
    }

    /// <summary>
    /// Waits for 8 seconds before starting the next wave of enemies. This allows for a brief pause between waves, giving the player time to prepare their defenses.
    /// </summary>
    /// <returns></returns>
    private IEnumerator WaveCooldown()
    {
        yield return new WaitForSeconds(8f);
        waveDisplay.text = $"Wave: {++currentWave} / {GameManager.Instance.numberOfWaves}";

        StartCoroutine(GenerateWave());
    }
}
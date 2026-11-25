using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : Singleton<EnemyManager>
{
    [SerializeField] private Enemy[] enemyPrefabs;
    //public List<Enemy> Enemies = new List<Enemy>();

    private Transform enemySpawn;

    private int waveBudget = 0;

    private void OnEnable()
    {
        enemySpawn = GameObject.FindGameObjectWithTag("EnemySpawn").transform;
    }

    /// <summary>
    /// An arbitrary number that increases with the player's level, used to determine how many enemies can be spawned in a wave.
    /// </summary>
    /// <returns></returns>
    private int maxBudget() { return waveBudget + 10 * GameManager.Instance.playerLevel; }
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
                enemy.Initialize(LevelPathing.Instance.GetPath(Random.Range(0, LevelPathing.Instance.PathCount)));
                currentBudget -= enemyCosts[randomIndex];
                Debug.Log($"Spawned {enemy.name} with cost {enemyCosts[randomIndex]}. Remaining budget: {currentBudget}");
            }

            yield return new WaitForSeconds(2f);
        }
        StopCoroutine(GenerateWave());
    }
}
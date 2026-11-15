using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "TowerDefense/EnemyData", order = 1)]
public class EnemyData : ScriptableObject
{
    [Header("Enemy Stats")]
    [SerializeField] private string enemyName;
    public string EnemyName => enemyName;

    [Space(10)]
    [Header("Enemy Attributes")]
    [SerializeField] private float maxHealth;
    public float EnemyHealth => maxHealth;

    [SerializeField] private float speed;
    public float EnemySpeed => speed;
    [SerializeField] private float damage;
    public float EnemyDamage => damage;

    [Space(10)]
    [Header("Enemy Rewards")]
    [SerializeField] private int coinDrop;
    public int EnemyCoinDrop => coinDrop;

}

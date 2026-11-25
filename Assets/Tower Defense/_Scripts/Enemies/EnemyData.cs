using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "TowerDefense/EnemyData", order = 1)]
public class EnemyData : ScriptableObject
{
    [Header("Enemy Resources")]
    [SerializeField] private string enemyName;
    public string EnemyName => enemyName;

    [SerializeField] private Sprite enemySprite;
    public Sprite EnemySprite => enemySprite;

    [Space(2)]
    [SerializeField] private AudioClip enemySpawnSFX;
    public AudioClip EnemySpawnSFX => enemySpawnSFX;

    [SerializeField] private AudioClip enemyDeathSFX;
    public AudioClip EnemyDeathSFX => enemyDeathSFX;

    //[SerializeField] private AudioClip enemyHitSFX;
    //public AudioClip EnemyHitSFX => enemyHitSFX;


    [Space(10)]
    [Header("Enemy Attributes")]
    [SerializeField] private float maxHealth;
    public float EnemyHealth => maxHealth;

    [SerializeField] private float speed;
    public float EnemySpeed => speed;
    [SerializeField] private int damage;
    public int EnemyDamage => damage;

    [Space(10)]
    [Header("Enemy Rewards")]
    [SerializeField] private int coinDrop;
    public int EnemyCoinDrop => coinDrop;

}

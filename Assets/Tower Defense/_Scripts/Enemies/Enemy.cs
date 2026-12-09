using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(BoxCollider2D))]
[RequireComponent(typeof(ParticleSystem))]
public abstract class Enemy : MonoBehaviour
{
    [SerializeField] private protected EnemyData _enemyData;
    public EnemyData MyEnemyData => _enemyData;

    public float CurrentHealth { get; private set; }

    public float CurrentSpeed { get; protected set; }

    private protected Path currentPath;
    protected int currentWaypointIndex;

    private ObjectPool<Enemy> myPool;

    private void OnDisable()
    {
        if (EnemyManager.Instance != null && EnemyManager.Instance.SpawnedEnemies.Contains(this))
            EnemyManager.Instance.SpawnedEnemies.Remove(this);
    }

    public void Initialize(Path path)
    {
        CurrentHealth = _enemyData.EnemyHealth;
        transform.position = path.waypoints[0].position;
        currentPath = path;

        CurrentSpeed = _enemyData.EnemySpeed;

        AudioManager.Instance.PlayEffect(MyEnemyData.EnemySpawnSFX, 1, 0.9f, 1.1f, false);



        OnSpawn();

        StartCoroutine(PathWalking());
    }

    public void TakeDamage(float damage)
    {
        if(CurrentHealth <= 0) return;
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) EnemyManager.Instance.DamageVisual(spriteRenderer);

        CurrentHealth -= damage;

        OnDamage(damage);
        if (CurrentHealth<=0)
        {
            Die();
        }
    }

    private void Die()
    {
        AudioManager.Instance.PlayEffect(MyEnemyData.EnemyDeathSFX, 1, 0.9f, 1.1f, false);

        OnDeath();
        myPool.Release(this);
    }

    private IEnumerator PathWalking()
    {
        var waypoints = currentPath.waypoints;
        
        for (int i = 1; i < waypoints.Length; i++)
        {
            Vector3 targetPos = waypoints[i].position;
            currentWaypointIndex = i;

            while (transform.position != targetPos)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPos, CurrentSpeed/2 * Time.deltaTime);
                yield return null;
            }
        }

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("PlayerBase"))
        {
            SpriteRenderer spriteRenderer = other.gameObject.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null) EnemyManager.Instance.DamageVisual(spriteRenderer);

            GameManager.Instance.ChangeValue("Health", -_enemyData.EnemyDamage);
            if(CurrentHealth>0) myPool.Release(this);
        }
    }

    public void GetPool(ObjectPool<Enemy> pool)
    {
        myPool = pool;
    }

    //Enemy-Specific hooks.

    protected abstract void OnSpawn();

    protected virtual void OnDeath()
    {
        GameManager.Instance.ChangeValue("Money", _enemyData.EnemyCoinDrop);
    }

    protected abstract void OnDamage(float damage);

}
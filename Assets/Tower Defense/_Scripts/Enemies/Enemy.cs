using System.Collections;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyData _enemyData;
    public EnemyData EnemyData => _enemyData;

    private EnemyType _enemyType;

    public float CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }
    public bool ReachedBase { get; private set; }

    private Coroutine _pathWalkingCoroutine;

    public void Initialize(Path path)
    {
        CurrentHealth = _enemyData.EnemyHealth;
        IsDead = false;
        ReachedBase = false;
        transform.position = path.waypoints[0].position;

        OnSpawn();

        _pathWalkingCoroutine = StartCoroutine(PathWalking());
    }

    public void TakeDamage(float damage)
    {
        CurrentHealth -= damage;
        OnDamage(damage);
        if (IsDead)
        {
            Die();
        }
    }
    private void Die()
    {
          OnDeath();
    }

    private IEnumerator PathWalking()
    {
        var waypoints = LevelPathing.Instance.GetPath(0).waypoints;
        
        for (int i = 1; i < waypoints.Length; i++)
        {
            Vector3 targetPos = waypoints[i].position;

            while (transform.position != targetPos)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPos, _enemyData.EnemySpeed * Time.deltaTime);
                yield return null;
            }
        }

        ReachBase();
    }

    private void ReachBase()
    {
        ReachedBase = true;
        Die();
    }

    //Enemy-Specific hooks.

    protected abstract void OnSpawn();

    protected virtual void OnDeath()
    {
        //if( ReachedBase) _enemyData.EnemyCoinDrop = 0;
    }

    protected abstract void OnDamage(float damage);

}

public enum EnemyType
{
    Basic,
    Strong,
    Enhanced,
    Boss
}

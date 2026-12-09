using UnityEngine;
using UnityEngine.Pool;

public class PoolManager : Singleton<PoolManager>
{
    [SerializeField] private Projectile arrowPrefab, coinPrefab, heartPrefab;
    [SerializeField] private Enemy basicEnemyPrefab, scarabEnemyPrefab, ghostEnemyPrefab;

    public ObjectPool<Enemy> GetEnemyPool(Enemy prefab)
    {
        if(prefab == basicEnemyPrefab) return basicEnemyPool;
        else if(prefab == scarabEnemyPrefab) return scarabEnemyPool;
        else if (prefab == ghostEnemyPrefab) return ghostEnemyPool;
        else return null;
    }

    public ObjectPool<Projectile> arrowPool, coinPool, heartPool;
    public ObjectPool<Enemy> basicEnemyPool, scarabEnemyPool, ghostEnemyPool;

    protected override void Awake()
    {
        base.Awake();

        arrowPool = CreatePool<Projectile>(arrowPrefab);
        coinPool = CreatePool<Projectile>(coinPrefab);
        heartPool = CreatePool<Projectile>(heartPrefab);
        basicEnemyPool = CreatePool<Enemy>(basicEnemyPrefab);
        scarabEnemyPool = CreatePool<Enemy>(scarabEnemyPrefab);
        ghostEnemyPool = CreatePool<Enemy>(ghostEnemyPrefab);
    }

    private ObjectPool<T> CreatePool<T>(T prefab) where T : Component
    {
        return new ObjectPool<T>(
        createFunc: () => Instantiate(prefab),
        actionOnGet: p => p.gameObject.SetActive(true),
        actionOnRelease: p => p.gameObject.SetActive(false),
        actionOnDestroy: p => Destroy(p.gameObject),
        defaultCapacity: 10, maxSize: 25
        );
    }

}
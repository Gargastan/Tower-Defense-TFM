using System.Collections;
using UnityEngine;

public class CoinBehaviour : Projectile 
{
    protected override IEnumerator SelfDestruct()
    {
        yield return new WaitForSeconds(MyProjectileData.ProjectileLifetime);
        Cleanup(PoolManager.Instance.coinPool);
    }
}
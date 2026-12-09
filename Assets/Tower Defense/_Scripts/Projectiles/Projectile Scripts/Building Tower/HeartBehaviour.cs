using System.Collections;
using UnityEngine;

public class HeartBehaviour : Projectile
{
    protected override IEnumerator SelfDestruct()
    {
        yield return new WaitForSeconds(MyProjectileData.ProjectileLifetime);
        Cleanup(PoolManager.Instance.heartPool);
    }
}
using System.Collections;
using UnityEngine;

public class ArrowBehaviour : Projectile
{
    override protected void OnHit(Enemy enemy)
    {
        enemy.TakeDamage(MyProjectileData.ProjectileDamage+TowerDamage);
        Cleanup(PoolManager.Instance.arrowPool);
    }

    protected override IEnumerator SelfDestruct()
    {
        yield return new WaitForSeconds(MyProjectileData.ProjectileLifetime);
        Cleanup(PoolManager.Instance.arrowPool);

    }
}

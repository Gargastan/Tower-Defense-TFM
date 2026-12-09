using UnityEngine;

public class ArcherTowerBehaviour : Tower
{
    protected override void AttackPattern(Enemy target)
    {
        Projectile arrow = PoolManager.Instance.arrowPool.Get();
        arrow.transform.position = new Vector3(transform.position.x, transform.position.y + 0.5f, transform.position.z);
        arrow.transform.rotation = Quaternion.identity;
        arrow.transform.up = target.transform.position - transform.position;
        arrow.TowerDamage = _currentData.TowerDamage;
    }
}

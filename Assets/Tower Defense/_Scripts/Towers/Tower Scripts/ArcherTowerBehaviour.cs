using UnityEngine;

public class ArcherTowerBehaviour : Tower
{
    protected override void AttackPattern(Enemy target)
    {
        Projectile arrow = Instantiate(_currentData.TowerProjectile, transform.position, Quaternion.identity);
        arrow.transform.up = target.transform.position - transform.position;
        arrow.TowerDamage = _currentData.TowerDamage;

        AudioManager.Instance.PlayEffect(_currentData.TowerAttackSFX, 1, 0.9f, 1.1f);

    }
}

using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ScatterTowerBehaviour : Tower
{
    protected override void AttackPattern(Enemy target)
    {
        
        StartCoroutine(ScatterShot(target));
    }

    private IEnumerator ScatterShot(Enemy target)
    {
        Vector3 dir = target.transform.position - transform.position;

        for (int i = 0; i < _currentData.ExtraAttribute1; i++)
        {
            Projectile arrow = Instantiate(_currentData.TowerProjectile, transform.position, Quaternion.identity);
            arrow.transform.up = dir;
            arrow.TowerDamage = _currentData.TowerDamage;

            AudioManager.Instance.PlayEffect(_currentData.TowerAttackSFX, 1, 0.9f, 1.1f);

            yield return new WaitForSeconds(0.2f);
        }
    }
}

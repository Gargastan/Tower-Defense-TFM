using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class ScatterTowerBehaviour : Tower
{
    private float spreadAngle = 15f;
    protected override void AttackPattern(Enemy target)
    {
        
        StartCoroutine(ScatterShot(target));
    }

    private IEnumerator ScatterShot(Enemy target)
    {
        Vector3 spawnPos = transform.position + Vector3.up * 0.5f;
        Vector3 dir = target.transform.position - spawnPos;
        int count = (int)_currentData.ExtraAttribute1;

        for (int i = 0; i < count; i++)
        {
            float angle = count > 1 ? Mathf.Lerp(-spreadAngle / 2f, spreadAngle / 2f, i / (count - 1f)) : 0f;

            Projectile arrow = PoolManager.Instance.arrowPool.Get();
            arrow.transform.position = spawnPos;
            arrow.transform.up = Quaternion.AngleAxis(angle, Vector3.forward) * dir;
            arrow.TowerDamage = _currentData.TowerDamage;

            AudioManager.Instance.PlayEffect(_currentData.TowerAttackSFX, 1, 0.9f, 1.1f);

            yield return new WaitForSeconds(0.2f);
        }
    }
}

using UnityEngine;

public class ChurchTowerBehaviour : Tower
{
    protected override void AttackPattern(Enemy target)
    {
        GameManager.Instance.ChangeValue("Health", (int)MyTowerData.ExtraAttribute1);
        Projectile heart = PoolManager.Instance.heartPool.Get();
        heart.transform.position = transform.position;
        heart.transform.rotation = Quaternion.identity;
    }
}
using System.Collections;
using UnityEngine;

public class BuildingTowerBehaviour : Tower
{
    protected override void AttackPattern(Enemy target)
    {
        GameManager.Instance.ChangeValue("Money", (int)_currentData.ExtraAttribute1);
        Projectile coin = PoolManager.Instance.coinPool.Get();
        coin.transform.position = transform.position;
        coin.transform.rotation = Quaternion.identity;
    }
                                                                                    
}                                    
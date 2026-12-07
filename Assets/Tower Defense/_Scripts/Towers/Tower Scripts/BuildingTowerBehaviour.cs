using System.Collections;
using UnityEngine;

public class BuildingTowerBehaviour : Tower
{
    protected override void AttackPattern(Enemy target)
    {
        GameManager.Instance.ChangeValue("Money", (int)_currentData.ExtraAttribute1);
        Projectile coin = Instantiate(_currentData.TowerProjectile, transform.position, Quaternion.identity);

    }
                                                                                    
}                                    
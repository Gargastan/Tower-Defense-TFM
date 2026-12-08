using UnityEngine;

public class ChurchTowerBehaviour : Tower
{
    protected override void AttackPattern(Enemy target)
    {
        GameManager.Instance.ChangeValue("Health", (int)MyTowerData.ExtraAttribute1);
    }

}

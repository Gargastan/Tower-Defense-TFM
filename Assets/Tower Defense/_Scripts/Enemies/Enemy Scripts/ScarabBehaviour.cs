using System.Collections;
using UnityEngine;

public class ScarabBehaviour : Enemy
{
    protected override void OnDamage(float damage)
    {
        
    }

    protected override void OnSpawn()
    {
        StartCoroutine(ScarabBoost());
    }

    private IEnumerator ScarabBoost()
    {
        CurrentSpeed *= 8f;
        yield return new WaitForSeconds(1.5f);
        while (CurrentSpeed > MyEnemyData.EnemySpeed)
        {
            CurrentSpeed -= 0.2f;
            yield return new WaitForSeconds(0.02f);
        }
    }
}

using UnityEngine;

public class ArrowBehaviour : Projectile
{
   
    override protected void OnHit(Enemy enemy)
    {
        enemy.TakeDamage(MyProjectileData.ProjectileDamage+TowerDamage);
        Destroy(gameObject);
        Debug.Log("Arrow hit!");
    }
}

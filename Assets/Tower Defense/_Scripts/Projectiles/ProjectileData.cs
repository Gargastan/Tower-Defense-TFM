using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileData", menuName = "TowerDefense/ProjectileData", order = 1)]
public class ProjectileData : ScriptableObject
{
    [Header("Projectile Stats")]
    [SerializeField] private string projectileName;
    public string ProjectileName => projectileName;

    [SerializeField] private Sprite projectileSprite;
    public Sprite ProjectileSprite => projectileSprite;

    [Space(2)]
    [SerializeField] private AudioClip projectileHitSFX;
    public AudioClip ProjectileHitSFX => projectileHitSFX;

    [SerializeField] private AudioClip projectileFlySFX;
    public AudioClip ProjectileFlySFX => projectileFlySFX;

    [Space(10)]
    [Header("Projectile Attributes")]
    [SerializeField] private float damage;
    public float ProjectileDamage => damage;

    [SerializeField] private float speed;
    public float ProjectileSpeed => speed;

    [SerializeField] private float size;
    public float ProjectileSize => size;

    [SerializeField] private int pierceCount;
    public int ProjectilePierceCount => pierceCount;

    [SerializeField] private float lifetime;
    public float ProjectileLifetime => lifetime;
}

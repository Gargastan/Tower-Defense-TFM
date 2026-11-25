using UnityEngine;

[CreateAssetMenu(fileName = "TowerData", menuName = "TowerDefense/TowerData", order = 1)]
public class TowerData : ScriptableObject
{
    [Header("Tower Resources")]
    [SerializeField] private string towerName;
    public string TowerName => towerName;

    [SerializeField] private Sprite towerSprite;    
    public Sprite TowerSprite => towerSprite;

    [Space(2)]
    [SerializeField] private AudioClip towerPlaceSFX;
    public AudioClip TowerPlaceSFX => towerPlaceSFX;

    [SerializeField] private AudioClip towerAttackSFX;
    public AudioClip TowerAttackSFX => towerAttackSFX;

    [Space(10)]
    [Header("Tower Attributes")]
    [SerializeField] private float damage;
    public float TowerDamage => damage;

    [SerializeField] private float range;
    public float TowerRange => range;

    [SerializeField] private float fireRate;
    public float TowerFireRate => fireRate;

    [SerializeField] private Projectile projectile;
    public Projectile TowerProjectile => projectile;

    [Space(10)]
    [Header("Tower Costs")]

    [SerializeField] private int cost;
    public int TowerCost => cost;

}


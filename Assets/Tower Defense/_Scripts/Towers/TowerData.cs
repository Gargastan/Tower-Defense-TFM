using System;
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

    [SerializeField] private float extraAttribute1;
    public float ExtraAttribute1 => extraAttribute1;

    [SerializeField] private float extraAttribute2;
    public float ExtraAttribute2 => extraAttribute2;

    [SerializeField] private float extraAttribute3;
    public float ExtraAttribute3 => extraAttribute3;


    [Space(10)]
    [Header("Tower Costs")]

    [SerializeField] private int cost;
    public int TowerCost => cost;

    public static implicit operator string(TowerData v)
    {
        throw new NotImplementedException();
    }
}


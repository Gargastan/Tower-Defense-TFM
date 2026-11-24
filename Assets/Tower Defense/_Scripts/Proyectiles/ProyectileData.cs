using UnityEngine;

[CreateAssetMenu(fileName = "ProyectileData", menuName = "TowerDefense/ProyectileData", order = 1)]
public class ProyectileData : ScriptableObject
{
    [Header("Proyectile Stats")]
    [SerializeField] private string proyectileName;
    public string ProyectileName => proyectileName;

    [SerializeField] private Sprite proyectileSprite;
    public Sprite ProyectileSprite => proyectileSprite;

    [Space(2)]
    [SerializeField] private AudioClip proyectileHitSFX;
    public AudioClip ProyectileHitSFX => proyectileHitSFX;

    [SerializeField] private AudioClip proyectileFlySFX;
    public AudioClip ProyectileFlySFX => proyectileFlySFX;

    [Space(10)]
    [Header("Proyectile Attributes")]
    [SerializeField] private float damage;
    public float ProyectileDamage => damage;

    [SerializeField] private float speed;
    public float ProyectileSpeed => speed;

    [SerializeField] private float size;
    public float ProyectileSize => size;

    [SerializeField] private int pierceCount;
    public int ProyectilePierceCount => pierceCount;
}

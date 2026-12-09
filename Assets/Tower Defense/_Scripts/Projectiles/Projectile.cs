using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(BoxCollider2D))]
[RequireComponent(typeof(TrailRenderer), typeof(ParticleSystem))]
public abstract class Projectile : MonoBehaviour
{
    [SerializeField] private ProjectileData _projectileData;
    public ProjectileData MyProjectileData => _projectileData;

    public float TowerDamage;

    private bool hasHit = false;

    private void OnEnable()
    {
        hasHit = false;

        StartCoroutine(SelfDestruct());
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = MyProjectileData.ProjectileSprite;
        gameObject.transform.localScale = new Vector3(MyProjectileData.ProjectileSize, MyProjectileData.ProjectileSize, 1f);
    }

    protected void Cleanup(ObjectPool<Projectile> pool)
    {
        TrailRenderer trailRenderer = GetComponent<TrailRenderer>();
        trailRenderer.Clear();
        pool.Release(this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy") && !hasHit)
        {
            hasHit = true;
            AudioManager.Instance.PlayEffect(MyProjectileData.ProjectileHitSFX,0.5f,0.9f,1.1f,false);
            OnHit(other.gameObject.GetComponent<Enemy>());
        }
    }

    private void Update()
    {
        transform.Translate(Vector2.up * Time.deltaTime * MyProjectileData.ProjectileSpeed);
    }

    protected virtual void OnHit(Enemy enemy)
    {

    }

    protected abstract IEnumerator SelfDestruct();

}
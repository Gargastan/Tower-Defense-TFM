using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(BoxCollider2D))]
[RequireComponent(typeof(TrailRenderer), typeof(ParticleSystem))]
public abstract class Projectile : MonoBehaviour
{
    [SerializeField] private ProjectileData _projectileData;
    public ProjectileData MyProjectileData => _projectileData;

    private void OnEnable()
    {
        StartCoroutine(SelfDestruct());
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = MyProjectileData.ProjectileSprite;
    }

    private IEnumerator SelfDestruct()
    {
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            AudioManager.Instance.PlayEffect(MyProjectileData.ProjectileHitSFX,0.5f,0.9f,1.1f,false);
            OnHit(other.gameObject.GetComponent<Enemy>());
        }
    }

    private void Update()
    {
        transform.Translate(Vector2.up * Time.deltaTime * MyProjectileData.ProjectileSpeed);
    }

    protected abstract void OnHit(Enemy enemy);
}
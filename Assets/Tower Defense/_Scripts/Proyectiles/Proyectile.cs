using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(BoxCollider2D))]
[RequireComponent(typeof(TrailRenderer), typeof(ParticleSystem))]
public abstract class Proyectile : MonoBehaviour
{
    [SerializeField] private ProyectileData _proyectileData;
    public ProyectileData ProyectileData => _proyectileData;


    //private Coroutine _flyingBehaviourCoroutine;

    private void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * 10f);
    }

    protected abstract void OnHit();
}
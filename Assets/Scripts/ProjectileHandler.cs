using UnityEngine;

public class ProjectileHandler : MonoBehaviour
{
    [Header("Status")]
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private bool hasHit = false;
    [SerializeField] private ParticleSystem projectileHitEffect;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hasHit = false;
        
        Destroy(gameObject, lifeTime);
    }

    public void Launch(Vector2 direction, float force)
    {
        rb.AddForce(direction * force);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) 
        {
            return;
        }

        Debug.Log("Projectile Collision with " + other.gameObject);

        if (other.gameObject.CompareTag("Enemy"))
        {
            if (other.gameObject.TryGetComponent<EnemyController>(out var enemy))
            {
                enemy.Fix();
            }

            DestroyProjectile();
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (hasHit) 
        {
            return;
        }
        
        Debug.Log("Projectile Collision with " + other.gameObject);

        if (other.gameObject.CompareTag("Enemy"))
        {
            if (other.gameObject.TryGetComponent<EnemyController>(out var enemy))
            {
                enemy.Fix();
            }
        }

        DestroyProjectile();
    }

    void DestroyProjectile()
    {
        Instantiate(projectileHitEffect, rb.position, Quaternion.identity);
        hasHit = true;
        Destroy(gameObject);
    }
}

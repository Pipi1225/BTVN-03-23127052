using UnityEngine;

public class ProjectileHandler : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private float lifeTime = 5f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifeTime);
    }

    public void Launch(Vector2 direction, float force)
    {
        rb.AddForce(direction * force);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Projectile Collision with " + other.gameObject);

        if (other.gameObject.CompareTag("Enemy"))
        {
            var enemy = other.gameObject.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.Fix();
            }

            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class RubyHandler : MonoBehaviour
{
    [Header("Movement & Force")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private Vector2 moveForce;
    [SerializeField] private Vector2 lookDirection = new Vector2(0, -1);
    private float x;
    private float y;

    [Header("Health")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private int currentHealth;

    [Header("Ammo")]
    [SerializeField] private int cogAmmo;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float launchForce = 300f;

    [Header("Invincible Time")]
    [SerializeField] private float invincibleTime = 2f;
    [SerializeField] private float invincibleTimer;
    [SerializeField] private bool isInvincible;
    [SerializeField] [Range(0f, 1f)] private float invincibleAlpha = 0.45f;
    [SerializeField] private ParticleSystem onHitEffect;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        currentHealth = maxHealth;
        cogAmmo = 0;
        isInvincible = false;
    }

    void Update()
    {
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");
        moveForce = new Vector2(x, y);

        if (!Mathf.Approximately(moveForce.x, 0f) || !Mathf.Approximately(moveForce.y, 0f))
        {
            lookDirection.Set(moveForce.x, moveForce.y);
            lookDirection.Normalize();
        }

        anim.SetFloat("Look X", lookDirection.x);
        anim.SetFloat("Look Y", lookDirection.y);
        anim.SetFloat("Speed", moveForce.magnitude);

        if (Input.GetKeyDown(KeyCode.Space) && cogAmmo > 0)
        {
            Launch();
            cogAmmo--;
        }

        if (isInvincible)
        {
            if (invincibleTimer > 0)
            {
                invincibleTimer -= Time.deltaTime;
            }
            else
            {
                isInvincible = false;
                SetAlpha(1f);
            }
        }
    }

    void FixedUpdate()
    {
        Vector2 position = rb.position + moveForce.normalized * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(position);
        // transform.Translate(new Vector3(x, y, 0) * moveSpeed * Time.fixedDeltaTime);
    }

    void Launch()
    {
        GameObject projectileObject = Instantiate(projectilePrefab, rb.position + Vector2.up * 0.5f
                                                    ,Quaternion.identity);

        if (projectileObject.TryGetComponent<ProjectileHandler>(out var projectile))
        {
            projectile.Launch(lookDirection, launchForce);
            anim.SetTrigger("Launch");
        }
    }

    public void ChangeHealth(int amount)
    {
        if (amount < 0)
        {
            if (isInvincible)
            {
                return;
            }

            anim.SetTrigger("Hit");

            isInvincible = true;
            invincibleTimer = invincibleTime;
            SetAlpha(invincibleAlpha);
            Instantiate(onHitEffect, rb.position, Quaternion.identity);
        }

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        Debug.Log(currentHealth + "/" + maxHealth);
    }

    private void SetAlpha(float alpha)
    {
        if (spriteRenderer == null) return;
        Color color = spriteRenderer.color;
        color.a = alpha;
        spriteRenderer.color = color;
    }

    public void ChangeAmmo(int amount)
    {
        cogAmmo = Mathf.Clamp(cogAmmo + amount, 0, int.MaxValue);
        Debug.Log("Ammo: " + cogAmmo);
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle
        {
            fontSize = 30
        };
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(10, 10, 300, 60), "Health: " + currentHealth + "/" + maxHealth, style);
        GUI.Label(new Rect(10, 45, 300, 40), "Ammo: " + cogAmmo, style);
    }
}

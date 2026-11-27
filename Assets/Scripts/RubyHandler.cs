using UnityEngine;

public class RubyHandler : MonoBehaviour
{
    [Header("Movement & Force")]
    [SerializeField] private float moveSpeed = 3f;
    private float x;
    private float y;

    [Header("Health")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private int currentHealth;

    [Header("Ammo")]
    [SerializeField] private int cogAmmo;

    [Header("Invincible Time")]
    [SerializeField] private float invincibleTime = 2f;
    [SerializeField] private float invincibleTimer;
    [SerializeField] private bool isInvincible;
    [SerializeField] [Range(0f, 1f)] private float invincibleAlpha = 0.45f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;
        cogAmmo = 0;
        isInvincible = false;
    }

    void Update()
    {
        x = Input.GetAxis("Horizontal");
        y = Input.GetAxis("Vertical");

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
        Vector2 position = rb.position + new Vector2(x, y) * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(position);
        // transform.Translate(new Vector3(x, y, 0) * moveSpeed * Time.fixedDeltaTime);
    }

    public void ChangeHealth(int amount)
    {
        if (amount < 0)
        {
            if (isInvincible)
            {
                return;
            }

            isInvincible = true;
            invincibleTimer = invincibleTime;
            SetAlpha(invincibleAlpha);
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

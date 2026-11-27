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

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        currentHealth = 1;
        cogAmmo = 0;
    }

    void Update()
    {
        x = Input.GetAxis("Horizontal");
        y = Input.GetAxis("Vertical");
    }

    void FixedUpdate()
    {
        Vector2 position = rb.position + new Vector2(x, y) * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(position);
        // transform.Translate(new Vector3(x, y, 0) * moveSpeed * Time.fixedDeltaTime);
    }

    public void ChangeHealth(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        Debug.Log(currentHealth + "/" + maxHealth);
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

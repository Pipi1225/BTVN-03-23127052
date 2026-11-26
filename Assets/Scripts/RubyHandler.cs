using UnityEngine;

public class RubyHandler : MonoBehaviour
{
    [Header("Movement & Force")]
    [SerializeField] private float moveSpeed = 3f;
    private float x;
    private float y;

    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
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
}

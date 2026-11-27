using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    private enum Axis { X, Y }
    [SerializeField] private Axis axis = Axis.X;
    [SerializeField] private int direction = 1;

    [Header("Timer")]
    [SerializeField] private float changeTime = 3f;
    [SerializeField] private float timer;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        timer = changeTime;
    }

    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            direction *= -1;
            timer = changeTime;
        }
    }

    void FixedUpdate()
    {
        Vector2 movement = axis == Axis.X ? new Vector2(1, 0) : new Vector2(0, 1);
        Vector2 position = rb.position + moveSpeed * Time.fixedDeltaTime * movement * direction;

        rb.MovePosition(position);
        // transform.Translate(new Vector3(x, y, 0) * moveSpeed * Time.fixedDeltaTime);
    }
}

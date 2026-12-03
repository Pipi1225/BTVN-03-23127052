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

    [Header("Fixing")]
    [SerializeField] private bool isFixed = false;
    [SerializeField] private ParticleSystem smokeEffect;

    private Rigidbody2D rb;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        timer = changeTime;
    }

    void Update()
    {
        if (isFixed)
        {
            return;
        }

        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            direction *= -1;
            timer = changeTime;
        }

        if (axis == Axis.Y)
        {
            anim.SetFloat("Look X", 0);
            anim.SetFloat("Look Y", direction);
        }
        else
        {
            anim.SetFloat("Look X", direction);
            anim.SetFloat("Look Y", 0);
        }
    }

    void FixedUpdate()
    {
        if (isFixed)
        {
            return;
        }

        Vector2 movement = axis == Axis.X ? new Vector2(1, 0) : new Vector2(0, 1);
        Vector2 position = rb.position + moveSpeed * Time.fixedDeltaTime * movement * direction;

        anim.SetFloat("Speed", movement.magnitude);
        rb.MovePosition(position);
        // transform.Translate(new Vector3(x, y, 0) * moveSpeed * Time.fixedDeltaTime);
    }

    public void Fix()
    {
        if (isFixed)
        {
            return;
        }

        Debug.Log("Enemy has been fixed.");
        anim.SetTrigger("Fixed");
        
        isFixed = true;
        rb.simulated = false;
        smokeEffect.Stop();
    }
}

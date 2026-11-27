using UnityEngine;

public class HealthCollectibleHandler : MonoBehaviour
{
    [SerializeField] private int healthValue = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Debug.Log("Object that entered the trigger : " + other);

        if (other.CompareTag("Player"))
        {
            var player = other.GetComponent<RubyHandler>();
            if (player != null)
            {
                player.ChangeHealth(healthValue);
                Destroy(gameObject);
            }
        }
    }
}

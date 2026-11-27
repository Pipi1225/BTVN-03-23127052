using UnityEngine;

public class AmmoCollectibleHandler : MonoBehaviour
{
    [SerializeField] private int ammoValue = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var player = other.GetComponent<RubyHandler>();
            if (player != null)
            {
                player.ChangeAmmo(ammoValue);
                Destroy(gameObject);
            }
        }
    }
}

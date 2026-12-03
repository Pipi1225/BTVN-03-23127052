using UnityEngine;

public class AmmoCollectibleHandler : MonoBehaviour
{
    [SerializeField] private int ammoValue = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if(other.TryGetComponent<RubyHandler>(out var player))
            {
                player.ChangeAmmo(ammoValue);
                Destroy(gameObject);
            }
        }
    }
}

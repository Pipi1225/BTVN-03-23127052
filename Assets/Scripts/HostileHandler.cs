using UnityEngine;

public class HostileHandler : MonoBehaviour
{
    [SerializeField] private int damageValue = 1;

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent<RubyHandler>(out var player))
            {
                player.ChangeHealth(-damageValue);
            }
        }
    }
}

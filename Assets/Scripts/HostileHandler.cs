using UnityEngine;

public class HostileHandler : MonoBehaviour
{
    [SerializeField] private int damageValue = 1;

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var player = other.GetComponent<RubyHandler>();
            if (player != null)
            {
                player.ChangeHealth(-damageValue);
            }
        }
    }
}

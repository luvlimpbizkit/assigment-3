using UnityEngine;

public class WeaponDamage : MonoBehaviour
{
    [SerializeField] private float damage = 25f;
    [SerializeField] private string enemyTag = "Enemy";

    // Optional: set this to false when the player isn't actively swinging
    public bool canDealDamage = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!canDealDamage) return;

        // Check if the object hit is an NPC with NPCHealth
        if (other.CompareTag(enemyTag))
        {
            NPCHealth npcHealth = other.GetComponent<NPCHealth>();
            if (npcHealth != null)
            {
                npcHealth.TakeDamage(damage);
            }
        }
    }
}

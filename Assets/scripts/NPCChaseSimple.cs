using UnityEngine;

public class NPCChaseSimple : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float chaseRange = 10f;
    [SerializeField] private float stopDistance = 1.5f;

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= chaseRange && distance > stopDistance)
        {
            // Rotate to face the player (optional)
            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));

            // Move toward the player
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.position,
                moveSpeed * Time.deltaTime
            );
        }
    }
}

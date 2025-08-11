using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float speed = 3f;
    public float chaseRange = 10f;
    public float stopDistance = 1.2f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= chaseRange && dist > stopDistance)
        {
            Vector3 dir = (player.position - transform.position).normalized;
            Vector3 vel = dir * speed;
            vel.y = rb.velocity.y;
            rb.velocity = vel;
        }
        else if (dist <= stopDistance)
        {
            rb.velocity = Vector3.zero;
            // Aquí podrías infligir daño al jugador
        }
        else
        {
            rb.velocity = Vector3.zero;
        }
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.collider.CompareTag("Player"))
        {
            GameManager.Instance.PlayerDied();
        }
    }
}

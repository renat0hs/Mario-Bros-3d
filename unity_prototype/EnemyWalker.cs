using UnityEngine;

public class EnemyWalker : MonoBehaviour
{
    public Transform[] patrolPoints;
    public float speed = 2f;
    private int current = 0;

    void Update()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        Transform t = patrolPoints[current];
        transform.position = Vector3.MoveTowards(transform.position, t.position, speed * Time.deltaTime);
        if (Vector3.Distance(transform.position, t.position) < 0.1f)
        {
            current = (current + 1) % patrolPoints.Length;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // basic damage handling - bounce player
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb)
            {
                rb.AddForce(Vector3.up * 6f, ForceMode.VelocityChange);
            }
            // TODO: connect to player health system
        }
    }
}

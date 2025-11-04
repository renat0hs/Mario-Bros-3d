using UnityEngine;

public class EnemyJumper : MonoBehaviour
{
    public float jumpForce = 6f;
    public float period = 2f;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= period)
        {
            timer = 0f;
            Jump();
        }
    }

    void Jump()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            if (rb)
            {
                rb.AddForce(Vector3.up * 6f, ForceMode.VelocityChange);
            }
        }
    }
}

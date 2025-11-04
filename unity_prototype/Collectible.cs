using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Properties")]
    public int value = 1;
    public string type = "Coin"; // Coin, Crystal, PowerUp, etc.
    public AudioClip collectSound;
    public GameObject collectEffect;

    [Header("Animation")]
    public float rotateSpeed = 90f;
    public float bobSpeed = 1f;
    public float bobHeight = 0.5f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Rotar y flotar
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Notificar al GameManager
        GameManager.Instance?.AddScore(value);

        // Efectos
        if (collectSound)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }
        if (collectEffect)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }

        // Destruir el coleccionable
        Destroy(gameObject);
    }
}
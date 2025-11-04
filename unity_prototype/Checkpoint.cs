using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Transform respawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LevelManager lm = FindObjectOfType<LevelManager>();
            if (lm && respawnPoint) lm.respawnPoint = respawnPoint;
            // visual feedback
            Debug.Log("Checkpoint reached");
        }
    }
}

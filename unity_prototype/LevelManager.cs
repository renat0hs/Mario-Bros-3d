using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public Transform player;
    public Transform respawnPoint;
    public int totalCrystals = 0;
    private int score = 0;

    void Start()
    {
        // count collectibles in scene if not set
        if (totalCrystals == 0)
        {
            Collectible[] c = FindObjectsOfType<Collectible>();
            totalCrystals = c.Length;
        }
    }

    public void AddScore(int v)
    {
        score += v;
        Debug.Log($"Score: {score}/{totalCrystals}");
        if (score >= totalCrystals)
        {
            OnLevelComplete();
        }
    }

    public void RespawnPlayer()
    {
        if (player && respawnPoint)
        {
            player.position = respawnPoint.position;
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb) rb.linearVelocity = Vector3.zero;
        }
    }

    void OnLevelComplete()
    {
        Debug.Log("Level Complete!");
        // TODO: show UI and transition
    }
}

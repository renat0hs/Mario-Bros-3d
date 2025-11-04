using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    public int score = 0;
    public int coins = 0;
    public int lives = 3;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddScore(int value)
    {
        score += value;
        coins++;
        
        // Cada 100 monedas = 1 vida extra
        if (coins >= 100)
        {
            coins -= 100;
            lives++;
            Debug.Log("¡Vida Extra! Vidas totales: " + lives);
        }
    }
}
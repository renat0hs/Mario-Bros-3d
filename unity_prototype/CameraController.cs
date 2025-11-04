using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target; // Asigna el Player en el inspector o se busca por nombre/tag
    public float startY = 3.5f;
    public float followSpeed = 6f; // Igual que la velocidad del jugador
    public float fieldOfView = 85f;
    public float fixedZ = -10f; // Valor fijo para el eje Z

    private float currentY;
    private float currentX;

    void Start()
    {
        // Asignar target automáticamente si no está
        if (target == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj == null) playerObj = GameObject.Find("Player");
            if (playerObj != null) target = playerObj.transform;
        }

        // Setear posición inicial en Y y X
        currentY = startY;
        currentX = transform.position.x;

        // Setear FOV
        Camera cam = GetComponent<Camera>();
        if (cam != null) cam.fieldOfView = fieldOfView;
    }

    void LateUpdate()
    {
        if (!target) return;

        // Seguir X e Y del jugador, mantener Z fijo
        float targetY = target.position.y + (startY - 1.5f);
        float targetX = target.position.x;
        currentY = Mathf.Lerp(currentY, targetY, followSpeed * Time.deltaTime);
        currentX = Mathf.Lerp(currentX, targetX, followSpeed * Time.deltaTime);
        transform.position = new Vector3(currentX, currentY, fixedZ);
    }
}

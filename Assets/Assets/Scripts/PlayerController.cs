using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float amplitude = 5f;    // Amplitud del movimiento
    [SerializeField] private float frequency = 1f;    // Frecuencia de la oscilación
    [SerializeField, Range(0f, 2f)] private float speed = 0.5f; // Factor de velocidad (menor = más lento)
    
    private Vector3 startPosition;                    // Posición inicial
    private float timeCounter = 0f;                   // Contador de tiempo

    void Start()
    {
        startPosition = transform.position;           // Guardamos la posición inicial
    }

    void Update()
    {
        timeCounter += Time.deltaTime * speed;        // Incrementamos el contador de tiempo escalado
        
        // Calculamos la nueva posición en X usando una función senoidal
        float newX = startPosition.x + amplitude * Mathf.Sin(2f * Mathf.PI * frequency * timeCounter);
        
        // Actualizamos la posición manteniendo Y y Z originales
        transform.position = new Vector3(newX, startPosition.y, startPosition.z);
    }
}
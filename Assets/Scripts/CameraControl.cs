using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform player; // Obiekt gracza, za którym pod¹¿a kamera
    
    [Header("Camera Settings")]
    public Vector3 offset = new Vector3(5, 10, -5); // Offset kamery wzglêdem gracza
    public Quaternion rotation = Quaternion.Euler(45, 315, 0); // Rotacja kamery
    public float followSpeed = 5f; // Prêdkoœæ, z jak¹ kamera pod¹¿a za graczem

    void LateUpdate()
    {
        if (player != null)
        {
            // Ustawianie pozycji kamery na podstawie offsetu i pozycji gracza
            Vector3 targetPosition = player.position + offset;
            transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);

            // Ustawianie statycznej rotacji kamery
            transform.rotation = rotation;
        }
    }
}
using UnityEngine;

public class SamuraiController : MonoBehaviour
{
    public Transform samuraiTransform; // Transform del samurái
    public float smoothing = 0.1f;     // Suavizado de la rotación

    void Start()
    {
        // Cogemos el Transform del objeto
        samuraiTransform = GetComponent<Transform>();
    }

    void Update()
    {
        // Obtener datos de la brújula y rotar el samurái hacia el norte
        float heading = Input.compass.trueHeading;
        RotateSamuraiToNorth(heading);

        // Obtener datos del acelerómetro y mover el samurái
        Vector3 acceleration = Input.acceleration;
        MoveSamurai(acceleration);
    }

    void RotateSamuraiToNorth(float heading)
    {
        Quaternion targetRotation = Quaternion.Euler(0f, heading, 0f);
        samuraiTransform.rotation = Quaternion.Slerp(samuraiTransform.rotation, targetRotation, smoothing);
    }

    void MoveSamurai(Vector3 acceleration)
    {
        Vector3 movement = new Vector3(0, 0, -acceleration.z); // Invertir Z para orientación
        movement = samuraiTransform.TransformDirection(movement); // Aplicar orientación del objeto
        samuraiTransform.position += movement * Time.deltaTime;
    }
}

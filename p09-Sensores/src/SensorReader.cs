using UnityEngine;
using TMPro;

public class SensorReader : MonoBehaviour
{
    public TextMeshProUGUI sensorText;

    private bool gpsEnabled = false;

    void Start()
    {
        // Activar brújula y giroscopio
        Input.compass.enabled = true;
        Input.gyro.enabled = true;

        // Activar GPS
        Input.location.Start(10f, 10f);

        // Comprobar GPS
        StartCoroutine(CheckGPS());
    }

    System.Collections.IEnumerator CheckGPS()
    {
        int maxWait = 20;

        while (Input.location.status == LocationServiceStatus.Initializing && maxWait > 0)
        {
            yield return new WaitForSeconds(1);
            maxWait--;
        }

        if (Input.location.status == LocationServiceStatus.Running)
        {
            gpsEnabled = true;
        }
        else
        {
            gpsEnabled = false;
            Debug.LogWarning("GPS no disponible.");
        }
    }

    void Update()
    {
        // --- Brújula ---
        float heading = Input.compass.trueHeading;

        // --- Acelerómetro ---
        Vector3 accel = Input.acceleration;

        // --- Giroscopio ---
        Vector3 gyro = Input.gyro.rotationRate;

        // --- GPS ---
        string gpsInfo = "GPS no disponible";
        if (gpsEnabled)
        {
            var data = Input.location.lastData;
            gpsInfo = $"Lat={data.latitude:F6}, Lon={data.longitude:F6}, Alt={data.altitude:F2}";
        }

        // --- Proximidad ---
        float proximity = Input.deviceOrientation == DeviceOrientation.FaceDown ? 0 : 1;
        // *Unity Remote no envía proximidad, esto es un placeholder.*

        // --- Texto final ---
        sensorText.text =
            "SENSORES DEL MÓVIL\n\n" +
            $"Brújula: {heading:F2}°\n" +
            $"Acelerómetro: X={accel.x:F2}, Y={accel.y:F2}, Z={accel.z:F2}\n" +
            $"Giroscopio: X={gyro.x:F2}, Y={gyro.y:F2}, Z={gyro.z:F2}\n" +
            $"GPS: {gpsInfo}\n" +
            $"Proximidad: {proximity}\n";

    }

    void OnDestroy()
    {
        Input.location.Stop();
    }
}

using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Gyroscope = UnityEngine.InputSystem.Gyroscope;   // evita la ambigüedad con UnityEngine.Gyroscope
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

// Ejercicio 1. Script para un TEXTO de TextMeshPro en un Canvas.
// Activa los sensores del móvil con el nuevo Input System y muestra sus valores.
// También muestra el GPS y la brújula (para las medidas del laboratorio y el jardín).
public class SensoresUI : MonoBehaviour
{
    public TextMeshProUGUI texto;

    void Start()
    {
#if UNITY_ANDROID
        // Permisos: ubicación (GPS y brújula) y actividad física (contador de pasos)
        Permission.RequestUserPermissions(new string[]
        {
            Permission.FineLocation,
            "android.permission.ACTIVITY_RECOGNITION"
        });
#endif
        Input.compass.enabled = true;

        // Lista de los dispositivos conectados
        foreach (InputDevice d in InputSystem.devices)
            Debug.Log("Dispositivo: " + d.name);
    }

    void Update()
    {
        // Los sensores están deshabilitados por defecto: se habilitan si existen
        Activar(Accelerometer.current);
        Activar(Gyroscope.current);
        Activar(GravitySensor.current);
        Activar(AttitudeSensor.current);
        Activar(LinearAccelerationSensor.current);
        Activar(MagneticFieldSensor.current);
        Activar(LightSensor.current);
        Activar(PressureSensor.current);
        Activar(ProximitySensor.current);
        Activar(HumiditySensor.current);
        Activar(AmbientTemperatureSensor.current);
        Activar(StepCounter.current);

        // El GPS se arranca cuando el usuario ha dado el permiso
        if (Input.location.isEnabledByUser && Input.location.status == LocationServiceStatus.Stopped)
            Input.location.Start();

        MostrarValores();
    }

    void OnDisable()
    {
        Desactivar(Accelerometer.current);
        Desactivar(Gyroscope.current);
        Desactivar(GravitySensor.current);
        Desactivar(AttitudeSensor.current);
        Desactivar(LinearAccelerationSensor.current);
        Desactivar(MagneticFieldSensor.current);
        Desactivar(LightSensor.current);
        Desactivar(PressureSensor.current);
        Desactivar(ProximitySensor.current);
        Desactivar(HumiditySensor.current);
        Desactivar(AmbientTemperatureSensor.current);
        Desactivar(StepCounter.current);
        Input.location.Stop();
        Input.compass.enabled = false;
    }

    void Activar(InputDevice d)
    {
        if (d != null && !d.enabled) InputSystem.EnableDevice(d);
    }

    void Desactivar(InputDevice d)
    {
        if (d != null && d.enabled) InputSystem.DisableDevice(d);
    }

    void MostrarValores()
    {
        const string NO = "no disponible";
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("Acelerómetro: " + (Accelerometer.current != null ? Accelerometer.current.acceleration.ReadValue().ToString("F2") : NO));
        sb.AppendLine("Giroscopio: " + (Gyroscope.current != null ? Gyroscope.current.angularVelocity.ReadValue().ToString("F2") : NO));
        sb.AppendLine("Gravedad: " + (GravitySensor.current != null ? GravitySensor.current.gravity.ReadValue().ToString("F2") : NO));
        sb.AppendLine("Actitud: " + (AttitudeSensor.current != null ? AttitudeSensor.current.attitude.ReadValue().eulerAngles.ToString("F0") : NO));
        sb.AppendLine("Acel. lineal: " + (LinearAccelerationSensor.current != null ? LinearAccelerationSensor.current.acceleration.ReadValue().ToString("F2") : NO));
        sb.AppendLine("Campo magnético (µT): " + (MagneticFieldSensor.current != null ? MagneticFieldSensor.current.magneticField.ReadValue().ToString("F1") : NO));
        sb.AppendLine("Luz (lux): " + (LightSensor.current != null ? LightSensor.current.lightLevel.ReadValue().ToString("F1") : NO));
        sb.AppendLine("Presión (hPa): " + (PressureSensor.current != null ? PressureSensor.current.atmosphericPressure.ReadValue().ToString("F1") : NO));
        sb.AppendLine("Proximidad (cm): " + (ProximitySensor.current != null ? ProximitySensor.current.distance.ReadValue().ToString("F1") : NO));
        sb.AppendLine("Humedad (%): " + (HumiditySensor.current != null ? HumiditySensor.current.relativeHumidity.ReadValue().ToString("F1") : NO));
        sb.AppendLine("Temperatura (ºC): " + (AmbientTemperatureSensor.current != null ? AmbientTemperatureSensor.current.ambientTemperature.ReadValue().ToString("F1") : NO));
        sb.AppendLine("Pasos: " + (StepCounter.current != null ? StepCounter.current.stepCounter.ReadValue().ToString() : NO));

        sb.AppendLine();
        sb.AppendLine("Brújula (norte verdadero): " + Input.compass.trueHeading.ToString("F0") + "º");
        if (Input.location.status == LocationServiceStatus.Running)
        {
            LocationInfo gps = Input.location.lastData;
            sb.AppendLine("GPS: lat " + gps.latitude.ToString("F6") + "  lon " + gps.longitude.ToString("F6"));
            sb.AppendLine("Altitud: " + gps.altitude.ToString("F1") + " m   Precisión: " + gps.horizontalAccuracy.ToString("F0") + " m");
        }
        else
        {
            sb.AppendLine("GPS: " + Input.location.status);
        }

        texto.text = sb.ToString();
    }
}

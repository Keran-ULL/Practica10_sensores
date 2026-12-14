using UnityEngine;
using UnityEngine.InputSystem;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif


[RequireComponent(typeof(Animator))]
public class PersonajeSensores : MonoBehaviour
{
    [Header("Brújula")]
    public float suavizadoGiro = 3f;
    [Tooltip("Corrección de la brújula para el móvil en horizontal izquierda. Si no mira al norte, prueba con -90 o 0.")]
    public float correccionOrientacion = 90f;

    [Header("Acelerómetro")]
    public float velocidadMax = 3f;
    public float zonaMuerta = 0.1f;

    [Header("GPS")]
    public bool comprobarGPS = true;
    public float latitudMin = 28.4828f;
    public float latitudMax = 28.4834f;
    public float longitudMin = -16.32181f;
    public float longitudMax = -16.32121f;
    public float segundosHastaMuerte = 5f;
    [Tooltip("Centra el rango en la primera posición que da el GPS al abrir la app")]
    public bool rangoAutomatico = true;
    public float margen = 0.0003f;            // ≈ 30 m hacia cada lado

    [Header("Salto")]
    public float umbralSalto = 0.7f;          // en g
    public float tiempoEntreSaltos = 1f;

    private Animator anim;
    private Vector3 gravedad;                 // aceleración filtrada (lo que es gravedad)
    private float tiempoFuera = 0f;
    private bool fuera = false;
    private bool muerto = false;
    private float ultimoSalto = -10f;
    private bool rangoCalculado = false;

    void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        anim = GetComponent<Animator>();

#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
            Permission.RequestUserPermission(Permission.FineLocation);
#endif
        // La brújula necesita el servicio de localización activo
        Input.compass.enabled = true;
        Input.location.Start();

        if (Accelerometer.current != null)
            InputSystem.EnableDevice(Accelerometer.current);
    }

    void OnDisable()
    {
        if (Accelerometer.current != null)
            InputSystem.DisableDevice(Accelerometer.current);
        Input.location.Stop();
        Input.compass.enabled = false;
    }

    void Update()
    {
        // Si el permiso se concedió después del Start, se vuelve a arrancar el GPS
        if (Input.location.isEnabledByUser && Input.location.status == LocationServiceStatus.Stopped)
            Input.location.Start();

        MirarAlNorte();

        Vector3 acc = LeerAcelerometro();

        if (!DentroDelRango())
        {
            fuera = true;
            tiempoFuera += Time.deltaTime;
            anim.SetFloat("X", 0f);            // se ignora el acelerómetro: Idle
            anim.SetFloat("Z", 0f);

            if (tiempoFuera > segundosHastaMuerte && !muerto)
            {
                muerto = true;
                anim.SetBool("Dead", true);
            }
            return;
        }

        if (fuera)
        {
            // Vuelve al rango: se reinicia en Idle
            fuera = false;
            tiempoFuera = 0f;
            muerto = false;
            anim.SetBool("Dead", false);
        }

        Moverse(acc);
        ComprobarSalto(acc);
        ComprobarAtaque();
    }

    // a) Mirar siempre al norte
    void MirarAlNorte()
    {
        float rumbo = Input.compass.trueHeading;                
        float giroY = -(rumbo + correccionOrientacion);         // el norte, visto desde donde mira el usuario
        Quaternion objetivo = Quaternion.Euler(0f, giroY, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, objetivo, suavizadoGiro * Time.deltaTime);
    }

    Vector3 LeerAcelerometro()
    {
        if (Accelerometer.current != null)
            return Accelerometer.current.acceleration.ReadValue();

#if UNITY_EDITOR
        // En el ordenador no hay acelerómetro: se simula con WASD
        if (Keyboard.current != null)
        {
            float x = (Keyboard.current.dKey.isPressed ? 0.5f : 0f) - (Keyboard.current.aKey.isPressed ? 0.5f : 0f);
            float z = (Keyboard.current.sKey.isPressed ? 0.5f : 0f) - (Keyboard.current.wKey.isPressed ? 0.5f : 0f);
            return new Vector3(x, -1f, z);
        }
#endif
        return Vector3.zero;
    }

    void Moverse(Vector3 acc)
    {
        float x = acc.x;      // izquierda / derecha
        float z = -acc.z;     // adelante / atrás (invertido: el sensor mira desde el móvil)

        // Zona muerta: las vibraciones pequeñas no mueven al personaje
        if (Mathf.Abs(x) < zonaMuerta) x = 0f;
        if (Mathf.Abs(z) < zonaMuerta) z = 0f;

        x = Mathf.Clamp(x, -1f, 1f);
        z = Mathf.Clamp(z, -1f, 1f);

        // Se mueve respecto a su orientación (sigue mirando al norte)
        Vector3 movimiento = (transform.forward * z + transform.right * x) * velocidadMax;
        transform.position += movimiento * Time.deltaTime;

        // El Blend Tree elige la animación según X y Z
        anim.SetFloat("X", x);
        anim.SetFloat("Z", z);
    }

    void ComprobarSalto(Vector3 acc)
    {
        if (gravedad == Vector3.zero) gravedad = acc;
        gravedad = Vector3.Lerp(gravedad, acc, 5f * Time.deltaTime);

        Vector3 lineal = acc - gravedad;
        float vertical = Vector3.Dot(lineal, gravedad.normalized);

        bool salto = Mathf.Abs(vertical) > umbralSalto;
#if UNITY_EDITOR
        salto |= Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#endif
        if (salto && Time.time - ultimoSalto > tiempoEntreSaltos)
        {
            ultimoSalto = Time.time;
            anim.SetTrigger("Jump");
        }
    }

    void ComprobarAtaque()
    {
        bool toque = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
#if UNITY_EDITOR
        toque |= Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#endif
        if (toque)
            anim.SetTrigger("Attack");
    }

    bool DentroDelRango()
    {
        if (!comprobarGPS || Input.location.status != LocationServiceStatus.Running)
            return true;

        LocationInfo gps = Input.location.lastData;

        // Rango automático: se centra en la primera posición del GPS
        if (rangoAutomatico && !rangoCalculado)
        {
            latitudMin = gps.latitude - margen;
            latitudMax = gps.latitude + margen;
            longitudMin = gps.longitude - margen;
            longitudMax = gps.longitude + margen;
            rangoCalculado = true;
            Debug.Log("Rango GPS centrado en " + gps.latitude + ", " + gps.longitude);
        }

        return gps.latitude >= latitudMin && gps.latitude <= latitudMax &&
               gps.longitude >= longitudMin && gps.longitude <= longitudMax;
    }
}

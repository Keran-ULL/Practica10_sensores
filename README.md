# Práctica de Unity: Sensores del móvil

En esta práctica se usan los sensores de un móvil Android en Unity con el nuevo **Input System**. Primero se crea una aplicación que muestra en pantalla los valores de todos los sensores disponibles. Después se controla un personaje animado con la **brújula**, el **acelerómetro**, el **GPS** y la pantalla táctil.

📦 APKs: [sensores1.apk](APK/sensores1.apk) · [sensores_ej2.apk](APK/sensores_ej2.apk)

![Prueba de ejecución](Gifs/Sensoresej2_Gif.gif)

---

## Configuración del proyecto

- **Plataforma:** Android, con IL2CPP, ARM64 y *Target API Level* 35.
- **Orientación:** *Landscape Left*.
- **Active Input Handling: Both.** Los sensores se leen con el Input System nuevo (`Accelerometer.current`, `LightSensor.current`…), y la brújula y el GPS con la clase antigua (`Input.compass`, `Input.location`), así que hacen falta los dos sistemas.
- **Permisos:** la aplicación pide el permiso de **ubicación**, que usan el GPS y la brújula, y el de **actividad física**, que usa el contador de pasos.

---

## Ejercicio 1: Valores de los sensores en la UI

Los sensores son *InputDevices* que están deshabilitados por defecto. El script comprueba cuáles existen en el móvil, los habilita con `InputSystem.EnableDevice()` y, cada fotograma, muestra sus valores en un texto de TextMeshPro. Los que el móvil no tiene aparecen como *no disponible*. Al cerrar la aplicación se deshabilitan con `InputSystem.DisableDevice()`.

| Sensor | Control | Unidad |
| --- | --- | --- |
| Accelerometer | acceleration | g |
| Gyroscope | angularVelocity | rad/s |
| GravitySensor | gravity | g |
| AttitudeSensor | attitude | ángulos (º) |
| LinearAccelerationSensor | acceleration | g |
| MagneticFieldSensor | magneticField | µT |
| LightSensor | lightLevel | lux |
| PressureSensor | atmosphericPressure | hPa |
| ProximitySensor | distance | cm |
| HumiditySensor | relativeHumidity | % |
| AmbientTemperatureSensor | ambientTemperature | ºC |
| StepCounter | stepCounter | pasos |

Además se muestran el rumbo de la **brújula** (`Input.compass.trueHeading`) y la posición del **GPS** (`Input.location.lastData`): latitud, longitud, altitud y precisión.

| Laboratorio | Aula | Jardín de la ESIT |
| --- | --- | --- |
| ![Sensores en el laboratorio](Imagenes/Captura_ej1.jpg) | ![Sensores en el aula](Imagenes/Captura2_ej1.jpg) | ![Sensores en el jardín](Imagenes/Captura3_ej1.jpg) |

### Medidas en interior y exterior

Se han tomado dos medidas en interior, una en el laboratorio y otra en un aula de clase, y una en el exterior, en el jardín de la ESIT.

| Sensor | Laboratorio | Aula | Jardín de la ESIT |
| --- | --- | --- | --- |
| Acelerómetro (g) | (0.04, −0.71, −0.70) | (0.04, −0.55, −0.83) | (−0.01, −0.47, −0.90) |
| Giroscopio (rad/s) | (−0.02, −0.05, −0.03) | (0.01, 0.02, 0.00) | (0.11, 0.09, −0.03) |
| Gravedad (g) | (0.04, −0.72, −0.70) | (0.04, −0.56, −0.83) | (0.00, −0.44, −0.90) |
| Actitud (º) | (44, 15, 18) | (34, 358, 352) | (20, 343, 318) |
| Aceleración lineal (g) | (0.00, 0.01, −0.01) | (0.00, 0.00, 0.00) | (−0.02, −0.03, 0.01) |
| Campo magnético (µT) | (−12.7, 35.2, 6.3) | (−95.3, 14.4, −32.0) | (−1.2, 40.9, −23.5) |
| Luz (lux) | 245,0 | 38,0 | **6111,0** |
| Presión (hPa) | 959,5 | 960,0 | 959,6 |
| Proximidad (cm) | 5,0 | 5,0 | 5,0 |
| Humedad (%) | no disponible | no disponible | no disponible |
| Temperatura (ºC) | no disponible | no disponible | no disponible |
| Pasos | 0 | 0 | 0 |
| Brújula (º) | 107 | 161 | 73 |
| GPS (latitud, longitud) | 28,483100, −16,321510 | 28,483010, −16,322190 | 28,484760, −16,321240 |
| Altitud (m) | 603,7 | 607,9 | 610,0 |
| Precisión del GPS (m) | 100 | 14 | **3** |

**Análisis de las medidas:**

- **Luz:** es la diferencia más clara entre interior y exterior. En el jardín se midieron **6111 lux**, unas 25 veces más que en el laboratorio (245 lux) y más de 150 veces más que en el aula (38 lux). Los valores de interior dependen de la iluminación de la sala y de hacia dónde apunte la pantalla, porque el sensor está junto a la cámara frontal.
- **GPS:** en el exterior, a cielo abierto, la precisión mejora hasta **3 m**. Dentro del edificio la señal llega debilitada por los muros y el techo: 14 m en el aula y 100 m en el laboratorio. El jardín está a unos 185 m del laboratorio.
- **Campo magnético:** el módulo del campo es de unos 38 µT en el laboratorio y unos 47 µT en el jardín, valores del orden del campo magnético terrestre en Canarias (unos 40 µT). En el aula llega a unos 100 µT: ahí hay una interferencia clara, probablemente de estructuras metálicas o equipos eléctricos cercanos. Por eso la brújula es menos fiable en interiores.
- **Brújula:** marca 107°, 161° y 73° porque el móvil apuntaba en una dirección distinta en cada medida.
- **Presión y altitud:** la presión es prácticamente igual en los tres sitios (959,5 a 960,0 hPa). Es menor que la del nivel del mar (unos 1013 hPa) porque La Laguna está a unos 600 m de altitud, como confirma el GPS (604 a 610 m). Las diferencias de unos metros de altitud están dentro del error del GPS.
- **Acelerómetro, gravedad y aceleración lineal:** en las tres medidas el móvil estaba casi quieto, así que el acelerómetro coincide prácticamente con la gravedad y la aceleración lineal es casi cero. La gravedad se reparte entre los ejes Y y Z según la inclinación del móvil: unos 45° en el laboratorio y más tumbado en el aula y en el jardín. Lo mismo indica la actitud.
- **Giroscopio:** casi cero en interior. En el jardín marca un poco más (0,11 rad/s) porque el móvil se movía ligeramente al sujetarlo en la mano.
- **Proximidad:** 5 cm en los tres casos, que es el valor máximo de este sensor y significa que no había nada delante de la pantalla.
- **Sensores no disponibles:** el móvil no tiene sensores de humedad ni de temperatura ambiente, que solo traen algunos modelos. El contador de pasos marca 0 porque no se caminó con la aplicación abierta.

📄 Script: [SensoresUI.cs](Scripts/SensoresUI.cs)

📦 APK: [sensores1.apk](APK/sensores1.apk)

---

## Ejercicio 2: Personaje controlado con los sensores

El personaje es la *Female Warrior Assassin* de la Asset Store. Se le han quitado sus scripts de control y se usa un Animator Controller propio con estos parámetros: **X** y **Z** (Float), **Attack** y **Jump** (Trigger) y **Dead** (Bool).

- **Movimiento:** un *Blend Tree 2D Freeform Directional* con Idle en el centro y las animaciones de correr en cada dirección, según X y Z.
- **Attack y Jump:** se activan con su trigger y vuelven a Movimiento al terminar.
- **Death:** se activa desde *Any State* con `Dead = true` y vuelve a Movimiento con `Dead = false`.

| Inclinación del dispositivo | Animación |
| --- | --- |
| Plano, dentro de la zona muerta | Idle |
| Hacia delante | RunForward |
| Hacia atrás | RunBackward |
| Hacia la izquierda | RunLeft |
| Hacia la derecha | RunRight |
| Adelante + izquierda | RunForwardLeft |
| Adelante + derecha | RunForwardRight |

### a) Mirar siempre al norte
Se activan `Input.location.Start()` e `Input.compass.enabled = true`. Con `Input.compass.trueHeading` se calcula el giro que hace que el personaje mire al norte real aunque el usuario gire sobre sí mismo. El giro incluye una corrección de 90° por llevar el móvil en horizontal izquierda (`Screen.orientation = ScreenOrientation.LandscapeLeft`). La rotación se aplica con `Quaternion.Slerp`, para que sea suave y no a saltos. Mientras solo se reorienta, X y Z valen 0 y el personaje sigue en Idle.

### b) Movimiento con el acelerómetro
La velocidad es proporcional a la inclinación que mide el acelerómetro:
- **Eje z (adelante/atrás):** se usa `-acc.z`, invertido porque el sensor mide desde el punto de vista del móvil y no del personaje.
- **Eje x (izquierda/derecha):** el personaje se desplaza de lado sin dejar de mirar al norte.
- **Zona muerta de 0,1:** las vibraciones pequeñas no mueven al personaje.

El personaje se mueve respecto a su propia orientación (`transform.forward * z + transform.right * x`), y los valores de X y Z se pasan al Animator para elegir la animación.

### c) Detenerse fuera de un rango de latitud y longitud
La posición se lee con `Input.location.lastData`. Si sale del rango definido (latitud y longitud mínima y máxima), se ignora el acelerómetro y el personaje pasa a Idle. Si sigue fuera más de 5 segundos, se reproduce Death. Al volver al rango, el personaje se reinicia en Idle. El rango puede ser fijo, por ejemplo el del jardín de la ESIT, o calcularse automáticamente alrededor de la primera posición del GPS con un margen de unos 30 m.

### d) Attack y Jump
- **Attack:** se activa al tocar la pantalla (`Touchscreen.current.primaryTouch`).
- **Jump:** se activa al detectar un golpe brusco del móvil hacia arriba. La gravedad se separa del movimiento con un filtro paso bajo. Si la parte vertical de lo que queda supera un umbral configurable, se activa el salto, con un tiempo mínimo entre saltos.

Las dos acciones son *Triggers* del Animator y, al terminar, vuelven al estado de movimiento.

Para probarlo en el editor, donde no hay sensores, el script simula la inclinación con **WASD**, el toque con el **clic** y el golpe hacia arriba con **Espacio**.

📄 Script: [PersonajeSensores.cs](Scripts/PersonajeSensores.cs)

📦 APK: [sensores_ej2.apk](APK/sensores_ej2.apk)

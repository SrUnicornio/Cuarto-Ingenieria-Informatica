# Práctica 09 — Sensores del Móvil en Unity
**Autor:** Álvaro Pérez Ramos  
**Email:** alu0101574042@ull.edu.es  

## Descripción
Esta práctica consiste en utilizar los diferentes sensores disponibles en un dispositivo móvil mediante Unity, incluyendo:

- **Acelerómetro**
- **Giroscopio**
- **Brújula (Compass)**
- **GPS (LocationService)**
- **Proximidad u otros sensores disponibles**

Además, se integra esta información sensorial en un personaje 3D (un guerrero del asset *Mini Legion Footman*) para:

1. Orientarlo siempre hacia el norte mediante la brújula.  
2. Moverlo hacia adelante usando la inclinación del dispositivo (eje Z del acelerómetro).  
3. Detenerlo automáticamente si el GPS detecta que está fuera de un rango de latitud/longitud.  
4. Interpolar suavemente la rotación utilizando `Quaternion.Slerp()`.

---

## Estructura del proyecto
```
p09-Sensores/
├── img/
│   └── capturas_y_mediciones.png
├── src/
│   ├── SensorReader.cs
│   └── WarriorController.cs
└── README.md
```

---

# Parte 1 — Lectura de Sensores

## Configuración
1. Crear un Canvas y añadir un `TextMeshPro - Text` llamado **SensorText**.  
2. Crear un GameObject vacío llamado **SensorManager**.  
3. Asignar el script [SensorReader.cs](./src/SensorReader.cs).  
4. Arrastrar `SensorText` al campo público del script.

Este script muestra la información en tiempo real de:
- Acelerómetro  
- Giroscopio  
- Brújula  
- GPS  
- Otros sensores si existen en el dispositivo  

---

# Parte 2 — Control del Guerrero

Asset utilizado:

**Mini Legion Footman — PBR HP Polyart**  
https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/mini-legion-footman-pbr-hp-polyart-86576

## Configuración del personaje
1. Importar el asset.  
2. Arrastrar el prefab del guerrero a la escena.  
3. Añadir el script [WarriorController.cs](./src/WarriorController.cs).  
4. Configurar:
   - `Move Speed`
   - `Rotation Speed`
   - `minLatLon` y `maxLatLon`
5. Añadir animaciones opcionales (Idle/Walk).

---

## Funcionamiento del movimiento

### Brújula
```csharp
heading = Input.compass.magneticHeading;
transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, heading, 0), t);
```

### Acelerómetro
```csharp
float accelZ = -Input.acceleration.z;
transform.position += transform.forward * accelZ * speed * Time.deltaTime;
```

### GPS
```csharp
if(lat < minLatLon.x || lat > maxLatLon.x) return;
```

---

# Ejecución del proyecto

### Unity Remote 5  
Funciona para:
- Acelerómetro  
- Giroscopio  
- Brújula  

NO funciona para:
- GPS  
- Proximidad  
- Luz / Humedad / Presión  

### APK real  
Para probar todos los sensores:

`Build Settings → Android → Build`

---

# Capturas y vídeo  
![Sensores.gif](./img/Sensores.gif)

---

# Enlaces útiles
- Acelerómetro → https://docs.unity3d.com/ScriptReference/Input-acceleration.html  
- Brújula → https://docs.unity3d.com/ScriptReference/Compass.html  
- GPS → https://docs.unity3d.com/ScriptReference/LocationService.Start.html  
- Slerp → https://docs.unity3d.com/ScriptReference/Quaternion.Slerp.html  

---

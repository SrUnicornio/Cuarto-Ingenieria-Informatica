# Práctica 11 — Text Commands con LLM

**Autor:** Álvaro Pérez Ramos  
**Email:** alu0101574042@ull.edu.es  

---

## Descripción

Esta práctica implementa un sistema básico de **comandos de texto** en Unity que envía mensajes a un **modelo de lenguaje (LLM)** alojado en un servidor externo y recibe su respuesta.

El objetivo es aprender a:
- Capturar entrada de teclado usando el **New Input System** de Unity.
- Enviar peticiones HTTP POST desde Unity.
- Comunicarse con un servidor compatible con la API de OpenAI.
- Procesar respuestas JSON devueltas por un modelo de lenguaje.

En esta implementación, al pulsar una tecla concreta, se envía un texto predefinido a un modelo **LLaMA 3.1 (8B)** desplegado en un servidor con **Ollama**.

---

## Funcionamiento general

- El script detecta la pulsación de la tecla **X**.
- Al pulsarla, se envía un mensaje de texto al servidor del LLM.
- El servidor procesa el mensaje y devuelve una respuesta.
- La respuesta se muestra en la consola de Unity.

---

## Estructura del proyecto

```
p11-Texto/
├── img/
│   ├── pregunta.png
│   ├── Prompt.png
│   └── respuesta.png
├── src/
│   └── textocomand.cs
└── README.md
```

---

## Script principal

### `textocomand.cs`

Este script se encarga de:
- Leer la entrada del teclado.
- Enviar texto a un modelo de lenguaje.
- Mostrar la respuesta recibida.

### Variables importantes

```csharp
[SerializeField] private string texto = "Bienvenido a Interfaces Inteligentes";
private string littleLlmUrl = "http://gpu1.esit.ull.es:4000/v1/chat/completions";
```

- **texto**: mensaje que se envía al LLM.
- **littleLlmUrl**: URL del servidor que expone la API compatible con OpenAI.

---

## Entrada de teclado

Se utiliza el **New Input System** de Unity:

```csharp
keyboard = Keyboard.current;
```

La petición al LLM se lanza al detectar:

```csharp
if (keyboard.xKey.wasPressedThisFrame)
{
    StartCoroutine(SendMessageToChatbot(texto));
}
```

---

## Comunicación con el LLM

La comunicación se realiza mediante una **corrutina** que envía una petición HTTP POST.

### Construcción del JSON

```csharp
string jsonPayload = "{"
    + "\"model\": \"ollama/llama3.1:8b\","
    + "\"messages\": [{\"role\": \"user\", \"content\": \"" + message + "\"}]"
    + "}";
```

### Envío de la petición

```csharp
UnityWebRequest request = new UnityWebRequest(littleLlmUrl, "POST");
request.uploadHandler = new UploadHandlerRaw(bodyRaw);
request.downloadHandler = new DownloadHandlerBuffer();
request.SetRequestHeader("Content-Type", "application/json");
request.SetRequestHeader("Authorization", "Bearer sk-1234");
```

### Recepción de la respuesta

- Si ocurre un error, se muestra en consola.
- Si la petición es correcta, se imprime la respuesta completa en formato JSON.

---

## Requisitos

- **Unity 2022 o superior**
- **Input System** activado
- Conexión a red
- Servidor LLM activo (Ollama + API compatible con OpenAI)

---

## Ejecución

1. Abrir el proyecto en Unity.
2. Añadir el script `textocomand.cs` a un GameObject vacío.
3. Ejecutar la escena.
4. Pulsar la tecla **X**.
5. Observar la respuesta del modelo en la consola.

---

## Capturas

![Pregunta](./img/pregunta.png)  
![Prompt](./img/Prompt.png)  
![Respuesta](./img/respuesta.png)

---

## Conclusiones

Esta práctica demuestra cómo integrar **modelos de lenguaje** en Unity mediante peticiones HTTP, sentando la base para sistemas más complejos como:
- NPCs conversacionales
- Interfaces inteligentes
- Asistentes virtuales dentro de videojuegos o simulaciones

---

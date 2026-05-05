# Aspire Knowledge Base (RAG Local con .NET 9 y Ollama)

Este proyecto es una solución moderna de **.NET 9 + Aspire** que implementa un sistema RAG (Retrieval-Augmented Generation) 100% local. Utiliza **Semantic Kernel**, **OllamaSharp** y el modelo **deepseek-r1** para permitirte interactuar con tus documentos PDF y TXT locales a través de una API REST.

## 📁 Estructura del Proyecto

* **`AppHost`**: El orquestador de .NET Aspire. Levanta el contenedor de Ollama (con el modelo *deepseek-r1*) y el servicio de la API simultáneamente.
* **`ApiService`**: La API principal de .NET 9. Expone el endpoint para consultar los documentos usando un plugin custom de Semantic Kernel que extrae el texto mediante **PdfPig**.
* **`ServiceDefaults`**: Proyecto base para configuraciones estándar de Aspire (OpenTelemetry, HealthChecks, etc.).
* **`netAspire_Data`**: La carpeta de conocimiento. **Coloca aquí todos los PDFs y TXTs** que quieres que el modelo lea.
* **`docs`**: Contiene los diagramas arquitectónicos de Eraser.

## 🚀 Cómo ejecutarlo

### Requisitos Previos
- .NET SDK (8.0/9.0/10.0 con la Workload de Aspire si aplica).
- Docker Desktop (requerido por Aspire para levantar Ollama).

### Pasos
1. Coloca los archivos `.pdf` o `.txt` que desees consultar dentro de la carpeta `netAspire_Data`.
2. Ejecuta el proyecto orquestador desde Visual Studio (F5) o desde la terminal:
   ```bash
   dotnet run --project AppHost\AspireKnowledgeBase.AppHost.csproj
   ```
3. Se abrirá el **Aspire Dashboard**.

## 🧪 Cómo probarlo (Swagger)
Puedes interactuar con tu base de conocimientos fácilmente gracias a la integración con **Swagger**:

1. En el **Aspire Dashboard**, busca el recurso llamado `apiservice` y haz clic en su URL.
2. Añade `/swagger` al final de la URL en tu navegador (ej: `http://localhost:5000/swagger`).
3. Verás el endpoint `POST /ask-my-docs`.
4. Haz clic en **Try it out**, escribe tu pregunta en el campo `question` y presiona **Execute**.

El sistema procesará internamente todo el texto de tus PDFs, le pasará ese contexto a `deepseek-r1` y te devolverá la respuesta.

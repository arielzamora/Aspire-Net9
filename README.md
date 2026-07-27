# Aspire Knowledge Base (RAG Local con .NET 9 y Ollama)

Este proyecto es una solución moderna de **.NET 9 + Aspire** que implementa un sistema RAG (Retrieval-Augmented Generation) 100% local. Utiliza **Semantic Kernel**, **OllamaSharp** y el modelo **deepseek-r1** para permitirte interactuar con tus documentos PDF y TXT locales a través de una interfaz de chat interactiva en Angular 19 o mediante su API REST.

## 📁 Estructura del Proyecto

* **`AppHost`**: El orquestador de .NET Aspire. Levanta el contenedor de Ollama (con el modelo *deepseek-r1*), el servicio de la API y la aplicación web de Angular simultáneamente.
* **`ApiService`**: La API principal de .NET 9. Expone el endpoint para consultar los documentos usando un plugin custom de Semantic Kernel que extrae el texto mediante **PdfPig**.
* **`web`**: Aplicación frontend SPA construida en **Angular 19** que provee una interfaz de chat oscura cibernética con renderizado de razonamiento para DeepSeek-R1.
* **`AspireKnowledgeBase.Tests`**: Proyecto de pruebas unitarias xUnit para verificar la lógica de extracción de documentos RAG.
* **`ServiceDefaults`**: Proyecto base para configuraciones estándar de Aspire (OpenTelemetry, HealthChecks, etc.).
* **`netAspire_Data`**: La carpeta de conocimiento. **Coloca aquí todos los PDFs y TXTs** que quieres que el modelo lea.
* **`docs`**: Contiene los diagramas arquitectónicos y registros de decisiones técnicas.

---

## 🚀 Cómo ejecutarlo

### Requisitos Previos
- .NET SDK (8.0/9.0/10.0 con la Workload de Aspire si aplica).
- Node.js (versión 22 o superior).
- Docker Desktop (requerido para levantar la imagen de Ollama).

---

### Opción 1: Ejecución Orquestada (.NET Aspire)

1. Abre **Docker Desktop** en tu PC.
2. Coloca los archivos `.pdf` o `.txt` que desees consultar dentro de la carpeta `netAspire_Data`.
3. Ejecuta el proyecto orquestador desde Visual Studio (F5) o desde la terminal:
   ```bash
   dotnet run --project AppHost\AspireKnowledgeBase.AppHost.csproj
   ```
4. Se abrirá el **Aspire Dashboard** en `http://localhost:15000`. 
5. Haz clic en el enlace del recurso **web** para entrar al chat interactivo, o navega directamente a `http://localhost:4200`.

---

### Opción 2: Ejecución Manual (Recomendado para entornos con SDK de .NET 10)

Si experimentas problemas con la interfaz del Aspire Dashboard debido a incompatibilidad con el SDK de .NET 10, puedes levantar las piezas manualmente de manera sencilla:

1. **Levantar Ollama en Docker**:
   ```bash
   docker run -d -v ollama:/root/.ollama -p 11434:11434 --name ollama-local ollama/ollama:0.4.1
   docker exec -it ollama-local ollama run deepseek-r1
   ```
   *(Una vez se abra la consola interactiva de Ollama y el modelo empiece a responder, puedes cerrarla con `Ctrl+D` o `/exit`. El contenedor seguirá corriendo de fondo en el puerto 11434).*

2. **Ejecutar el Backend (API)** en una terminal:
   ```bash
   dotnet run --project ApiService\AspireKnowledgeBase.ApiService.csproj
   ```
   *(La API quedará expuesta en `http://localhost:5212` y contará con Swagger en `http://localhost:5212/swagger`).*

3. **Ejecutar el Frontend (Angular)** en otra terminal:
   ```bash
   cd web
   npm run start
   ```
   *(La aplicación cargará en `http://localhost:4200`).*

4. Abre tu navegador en **[http://localhost:4200](http://localhost:4200)** para usar el chat interactivo.

---

## 🧪 Ejecución de Tests

Para correr las pruebas unitarias del RAG local:
```bash
dotnet test
```

---

## 📝 Registro de Decisiones de Arquitectura (ADR)

Las decisiones de diseño técnico clave para este proyecto se documentan en los siguientes registros:

* [ADR 1: Registro de Decisiones de Arquitectura (ADR)](file:///c:/Repos/AspireKnowledgeBase/docs/adr/0001-record-architecture-decisions.md)
* [ADR 2: Orquestación Local de LLM con Ollama y .NET Aspire](file:///c:/Repos/AspireKnowledgeBase/docs/adr/0002-local-llm-orchestration-with-ollama.md)
* [ADR 3: Integración de Frontend de Angular en .NET Aspire](file:///c:/Repos/AspireKnowledgeBase/docs/adr/0003-angular-frontend-integration.md)
* [ADR 4: Compatibilidad de Entorno con RollForward en SDKs de .NET](file:///c:/Repos/AspireKnowledgeBase/docs/adr/0004-rollforward-for-cross-sdk-compatibility.md)

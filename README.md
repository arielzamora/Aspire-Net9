# Aspire Knowledge Base: chat sobre documentos locales con .NET 9, Aspire y Ollama

Aplicación de ejemplo que permite hacer preguntas en lenguaje natural sobre documentos PDF y TXT locales, usando un LLM que corre 100% en la máquina (**deepseek-r1** sobre **Ollama**). El backend es una Minimal API en **.NET 9**, el frontend un chat en **Angular 19**, y todo se orquesta con **.NET Aspire 9.0**.

> **Qué hace hoy y qué no.** En cada pregunta, la API lee *todos* los `.pdf` y `.txt` de la carpeta `netAspire_Data`, concatena su texto y lo envía completo al modelo junto con la pregunta (*context stuffing*). **No es RAG todavía**: no hay chunking, embeddings, base vectorial ni recuperación de fragmentos relevantes. Eso está en el [roadmap](#roadmap).

---

## Arquitectura

```mermaid
flowchart LR
    user([Usuario]) --> web["web<br/>Angular 19 (ng serve :4200)"]
    web -- "POST /api/ask-my-docs<br/>{ question }" --> api
    subgraph AppHost [".NET Aspire AppHost"]
        web
        api["apiservice<br/>.NET 9 Minimal API"]
        ollama[("ollama<br/>contenedor Docker<br/>modelo deepseek-r1")]
    end
    api -- "lee .pdf / .txt (PdfPig)" --> data[/"netAspire_Data/"/]
    api -- "chat con num_ctx<br/>(OllamaSharp)" --> ollama
```

Flujo de una pregunta:

1. El chat de Angular envía `POST /api/ask-my-docs` con `{ "question": "..." }`. El proxy de `ng serve` reescribe `/api` hacia la API.
2. La API valida que la pregunta no esté vacía (si lo está, responde 400).
3. `FileContextPlugin` extrae el texto de todos los PDF/TXT de `netAspire_Data` (incluidas subcarpetas; excluye el `readme.txt` de la raíz).
4. `PromptBuilder` arma el prompt: el texto de los documentos va entre `<documentos>…</documentos>`, con la instrucción de tratarlo como datos y no como instrucciones.
5. Si el tamaño estimado del prompt (~4 caracteres por token) supera la ventana de contexto configurada (`num_ctx`), se registra un **warning** en el log. Ollama truncaría el contexto.
6. `OllamaLlmClient` envía el prompt a Ollama con `num_ctx` explícito y junta la respuesta completa (no se hace streaming al cliente).
7. El front separa el bloque `<think>…</think>` de deepseek-r1 y lo muestra como "proceso de razonamiento".

> `docs/.Net 9 Aspire - Local RAG.png` es el diagrama del **diseño inicial**. Muestra Semantic Kernel y un endpoint `/ask` que ya no existen. El diagrama de arriba refleja el código actual.

---

## Estructura

| Carpeta | Contenido |
|---|---|
| `AppHost` | Orquestador Aspire 9.0. Levanta Ollama como contenedor (CommunityToolkit.Aspire.Hosting.Ollama) con el modelo `deepseek-r1`, la API y el front (`AddNpmApp`). Le pasa a la API la connection string `ollama`. |
| `ApiService` | Minimal API .NET 9: endpoint `/ask-my-docs`, extracción de texto con **PdfPig** y cliente de Ollama con **OllamaSharp**. Swagger habilitado. |
| `ServiceDefaults` | Configuración estándar de Aspire: OpenTelemetry (logs, métricas, trazas vía OTLP), health checks, service discovery y resiliencia para `HttpClient`. |
| `web` | Chat en Angular 19 (standalone components). |
| `AspireKnowledgeBase.Tests` | Tests xUnit: extracción de documentos, armado del prompt, endpoint (con `WebApplicationFactory`) y cliente de Ollama (con un handler HTTP simulado). |
| `netAspire_Data` | Carpeta de conocimiento con documentos de ejemplo. Ver su [readme.txt](netAspire_Data/readme.txt). |
| `docs/adr` | Registros de decisiones de arquitectura. |

---

## API

### `POST /ask-my-docs`

```http
POST /ask-my-docs
Content-Type: application/json

{ "question": "¿De qué tratan los documentos?" }
```

| Respuesta | Cuándo |
|---|---|
| `200` `{ "answer": "<think>…</think>Respuesta…" }` | Pregunta válida. `answer` incluye el razonamiento de deepseek-r1 entre `<think>` tags. |
| `400` *ValidationProblem* | `question` vacía o en blanco, body ausente o JSON inválido. |
| `500` *ProblemDetails* | Error no controlado (por ejemplo, Ollama no disponible). |

Otros endpoints:

- Swagger UI en `/swagger`.
- `/health` y `/alive` (**solo en Development**, como en el template de Aspire).

En [ApiService/AspireKnowledgeBase.ApiService.http](ApiService/AspireKnowledgeBase.ApiService.http) hay un ejemplo listo para usar.

### Configuración

| Clave | Default | Descripción |
|---|---|---|
| `ConnectionStrings:ollama` | `http://localhost:11434` | Acepta una URL o el formato que inyecta Aspire (`Endpoint=…;Model=…`). |
| `Ollama:Model` | `deepseek-r1` | Modelo a usar si la connection string no trae uno. |
| `Ollama:NumCtx` | `8192` | Ventana de contexto enviada en cada request (`num_ctx`). Si no se configura, Ollama usa un default chico y trunca sin avisar. |

---

## Cómo ejecutarlo

### Requisitos

- .NET SDK 9 o superior. Los proyectos usan `RollForward=LatestMajor` y también corren con el runtime de .NET 10 (ver [ADR 4](docs/adr/0004-rollforward-for-cross-sdk-compatibility.md)).
- Node.js 22+.
- Docker Desktop (para el contenedor de Ollama).
- Varios GB libres: la primera ejecución descarga el modelo `deepseek-r1`.

### Opción 1: con Aspire

```bash
dotnet run --project AppHost/AspireKnowledgeBase.AppHost.csproj
```

- El dashboard de Aspire queda en `http://localhost:15000`. Ahí se ven los recursos, los logs, las trazas y el progreso de descarga del modelo.
- Desde el dashboard, abrí el endpoint del recurso **web** para usar el chat.

### Opción 2: manual (sin el AppHost)

```bash
docker run -d -v ollama:/root/.ollama -p 11434:11434 --name ollama-local ollama/ollama
docker exec ollama-local ollama pull deepseek-r1
dotnet run --project ApiService/AspireKnowledgeBase.ApiService.csproj
```

La API queda en `http://localhost:5212` (Swagger en `/swagger`). En otra terminal, levantá el front:

```bash
cd web && npm install && npm start
```

El chat queda en `http://localhost:4200`, y el proxy envía `/api` a `http://localhost:5212`.

### Usar tus propios documentos

Copiá tus `.pdf` / `.txt` a `netAspire_Data`. El `.gitignore` de esa carpeta evita que se suban al repositorio. Tené en cuenta que todo el texto va en cada prompt: con muchos documentos se supera `num_ctx` (vas a ver el warning en el log).

---

## Tests y CI

```bash
dotnet test AspireKnowledgeBase.slnx
```

Qué cubren los tests:

- **`FileContextPlugin`**: lectura de TXT, extensiones ignoradas, separación entre archivos y exclusión del `readme.txt`.
- **`PromptBuilder`**: delimitación con `<documentos>`, instrucción de "datos, no instrucciones", neutralización de un `</documentos>` dentro de un documento y estimación de tokens.
- **Endpoint** (`WebApplicationFactory`, LLM simulado): 400 por pregunta vacía, body ausente o JSON inválido; 200 con el prompt esperado; warning cuando se supera `num_ctx`.
- **`OllamaLlmClient`**: verifica que el request a Ollama lleve `num_ctx` y que la respuesta en streaming se concatene. Además, el parseo de la connection string.

El workflow [`.github/workflows/ci.yml`](.github/workflows/ci.yml) corre build y tests de .NET y el build de Angular en cada push a `main` y en cada pull request.

---

## Despliegue en Azure (desactivado)

Existen [`azure.yaml`](azure.yaml) y [`.github/workflows/azure-deploy.yml`](.github/workflows/azure-deploy.yml) (azd + Azure Container Apps), pero **el deploy no funciona tal como está**. Por eso el workflow quedó solo con disparo manual (`workflow_dispatch`):

- La API lee los documentos de `../netAspire_Data`, una ruta relativa al proyecto que no existe dentro del contenedor publicado.
- Ollama + deepseek-r1 necesita GPU/memoria que Container Apps no provisiona con esta configuración. El recurso de Ollama ni siquiera aparece en el manifiesto de publicación de Aspire.
- El recurso `web` usa `PublishAsDockerFile()`, pero no existe `web/Dockerfile`.
- La última ejecución automática falló en el login a Azure (OIDC sin credenciales configuradas).

---

## Limitaciones conocidas

- **Sin recuperación**: todos los documentos se leen y se envían en cada pregunta. Escala mal en tiempo y en tamaño de contexto.
- La estimación de tokens es una heurística (~4 caracteres por token), no el tokenizer real del modelo.
- La delimitación del prompt **mitiga** la inyección de instrucciones desde los documentos, pero no la elimina.
- No se extrae texto de PDFs escaneados (no hay OCR).
- La respuesta llega completa al final (sin streaming al navegador).
- Sin autenticación: pensado para uso local.

## Roadmap

- **RAG real**: chunking, embeddings (por ejemplo con un modelo de embeddings en Ollama), base vectorial, recuperación top-k y citas a la fuente.
- Migración a **.NET 10** y **Aspire 13**.
- Streaming de la respuesta hacia el front.
- Deploy funcional: documentos en almacenamiento persistente (Blob/volumen) y un LLM accesible desde Azure.

---

## Registro de Decisiones de Arquitectura (ADR)

* [ADR 1: Registro de Decisiones de Arquitectura (ADR)](docs/adr/0001-record-architecture-decisions.md)
* [ADR 2: Orquestación Local de LLM con Ollama y .NET Aspire](docs/adr/0002-local-llm-orchestration-with-ollama.md)
* [ADR 3: Integración de Frontend de Angular en .NET Aspire](docs/adr/0003-angular-frontend-integration.md)
* [ADR 4: Compatibilidad de Entorno con RollForward en SDKs de .NET](docs/adr/0004-rollforward-for-cross-sdk-compatibility.md)

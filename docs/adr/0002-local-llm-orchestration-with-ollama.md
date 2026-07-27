# ADR 2: Orquestación Local de LLM con Ollama y .NET Aspire

## Estado
Aceptado

## Contexto
El sistema RAG (Retrieval-Augmented Generation) requiere un modelo de lenguaje (LLM) capaz de realizar razonamiento lógico para responder preguntas basadas en documentos. Para garantizar la privacidad de los datos y evitar costes en la nube, el sistema debe ejecutarse de forma 100% local.

## Decisión
Seleccionamos **Ollama** con el modelo **deepseek-r1** (orquestado a través de **.NET Aspire** en un contenedor Docker) como el motor de inferencia local.
* Usamos `CommunityToolkit.Aspire.Hosting.Ollama` para integrar el ciclo de vida del contenedor de Ollama en el `AppHost` del proyecto.
* Usamos `OllamaSharp` en el `ApiService` para consumir el endpoint de inferencia local de forma estructurada.

## Consecuencias
* **Positivo**: Privacidad total de los datos procesados, ya que ningún documento PDF/TXT sale de la máquina local.
* **Positivo**: Integración fluida en desarrollo gracias al motor de orquestación de contenedores de .NET Aspire.
* **Negativo**: Dependencia de Docker Desktop instalado y corriendo en la máquina del desarrollador.
* **Negativo**: Consumo elevado de recursos locales (VRAM/RAM) durante la inferencia del modelo.

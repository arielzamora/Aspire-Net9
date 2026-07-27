# ADR 1: Registro de Decisiones de Arquitectura (ADR)

## Estado
Aceptado

## Contexto
Necesitamos un método sistemático para documentar las decisiones técnicas y de diseño tomadas durante el desarrollo de la base de conocimiento con .NET Aspire y Ollama. Esto ayuda a mantener la alineación técnica entre los desarrolladores y agentes de IA.

## Decisión
Adoptamos el formato de Registro de Decisiones de Arquitectura (ADR) usando archivos Markdown dentro de la carpeta `docs/adr/`. Cada registro seguirá una estructura clara:
- Título y Número del ADR
- Estado (Propuesto/Aceptado/Reemplazado)
- Contexto (Problema y alternativas)
- Decisión (La alternativa seleccionada)
- Consecuencias (Impacto positivo y negativo)

## Consecuencias
* **Positivo**: Mayor claridad en el porqué de la estructura y tecnologías del proyecto.
* **Positivo**: Historial histórico de la evolución arquitectónica.
* **Negativo**: Requiere un pequeño esfuerzo de mantenimiento para mantener los registros al día.

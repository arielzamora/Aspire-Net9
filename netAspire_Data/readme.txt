netAspire_Data - Carpeta de conocimiento
========================================

Esta carpeta contiene los documentos sobre los que responde el chat.

- En cada pregunta, ApiService lee todos los archivos .pdf y .txt de esta
  carpeta (incluidas subcarpetas), extrae su texto y lo envía completo como
  contexto al modelo deepseek-r1 en Ollama. No hay indexado ni embeddings.
- Este readme.txt se excluye explícitamente y no se envía al modelo.
- Para consultar tus propios documentos, copialos acá. El .gitignore de esta
  carpeta evita que se suban al repositorio: solo se versionan los
  documentos de ejemplo.
- Cuanto más texto haya, más grande es el prompt. Si supera la ventana de
  contexto configurada (Ollama:NumCtx), la API registra un warning y Ollama
  trunca el contexto.

# Architecture C4 Model
This document provides context for the architecture.

## System Context
The AspireKnowledgeBase system is designed to allow local RAG processing.
Users upload PDF and TXT files, which are parsed and indexed.
Ollama with deepseek-r1 provides the LLM capabilities to answer questions based on the local files.

## Containers
- AppHost: Orchestrates the Aspire solution, mapping Ollama.
- ApiService: Connects to the LLM and the local file directory (netAspire_Data) to parse documents.
- ServiceDefaults: Provides default Aspire telemetry and configurations.

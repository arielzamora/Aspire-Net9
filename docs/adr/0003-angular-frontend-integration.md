# ADR 3: Integración de Frontend de Angular en .NET Aspire

## Estado
Aceptado

## Contexto
Originalmente, el proyecto solo contaba con endpoints REST expuestos mediante Swagger. Para mejorar la experiencia de usuario y facilitar la interacción con la base de conocimientos, se requiere una interfaz gráfica de chat interactiva.

## Decisión
Añadimos una aplicación SPA basada en **Angular 19 (Standalone)** alojada en la carpeta `/web` e integrada en el orquestador de **.NET Aspire** utilizando `builder.AddNpmApp("web", "../web")`.
* El frontend se ejecuta en el puerto `4200` y está registrado en el dashboard de Aspire.
* Se configuró un proxy de desarrollo (`proxy.conf.js`) que enruta dinámicamente las llamadas de `/api` hacia el puerto dinámico generado para `apiservice`.
* Se implementó un parser de razonamiento que aísla las etiquetas `<think>` de DeepSeek-R1 en un bloque expandible independiente en la interfaz de chat.

## Consecuencias
* **Positivo**: Interfaz de usuario interactiva y moderna con temática oscura cibernética.
* **Positivo**: Orquestación y service discovery automáticos de frontend y backend gracias a .NET Aspire.
* **Negativo**: Mayor tiempo de compilación y necesidad de tener instalado Node.js en la máquina de desarrollo.

# ADR 4: Compatibilidad de Entorno con RollForward en SDKs de .NET

## Estado
Aceptado

## Contexto
El proyecto está diseñado y configurado en base a .NET 9. Sin embargo, los entornos de desarrollo locales pueden contar con versiones superiores del SDK o Runtime (por ejemplo, .NET 10). Por defecto, la ejecución de pruebas unitarias o ejecutables net9.0 en un sistema que solo posee el runtime de net10.0 falla con errores de lanzamiento de aplicación.

## Decisión
Añadimos la configuración `<RollForward>LatestMajor</RollForward>` dentro del grupo de propiedades de todos los archivos de proyecto (`.csproj`) en la solución:
* `AspireKnowledgeBase.AppHost.csproj`
* `AspireKnowledgeBase.ApiService.csproj`
* `AspireKnowledgeBase.Tests.csproj`

Esto le instruye al Host de .NET que, en caso de no encontrar la versión del runtime `net9.0`, intente rodar la aplicación utilizando la versión más alta disponible instalada en el sistema (por ejemplo, `net10.0`).

## Consecuencias
* **Positivo**: Permite la ejecución transparente del proyecto en máquinas con SDKs de .NET 10/11 sin forzar la migración total de frameworks en los proyectos.
* **Positivo**: Evita errores durante la ejecución de pruebas unitarias en servidores de integración o PCs de desarrollo.
* **Negativo**: Al ejecutarse en una versión de runtime diferente a la compilada, es necesario garantizar que no existan comportamientos disruptivos introducidos por la nueva versión de .NET.

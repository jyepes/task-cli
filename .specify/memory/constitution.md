<!--
INFORME DE SINCRONIZACIÓN
==========================
Cambio de versión: 1.0.1 → 1.1.0
Tipo de cambio: MENOR (nuevo principio IX — Idioma de Documentación)

Principios modificados:
  - IX. Idioma de Documentación (NUEVO)

Plantillas revisadas:
  ✅ .specify/templates/plan-template.md — agregar gate IX en Constitution Check
  ✅ .specify/templates/tasks-template.md — sin cambios requeridos
  ✅ .specify/templates/spec-template.md — sin cambios requeridos

TODOs diferidos:
  - Ninguno.
-->

# Constitución de task-cli

## Principios Fundamentales

### I. Lenguaje y Runtime

Este proyecto DEBE usar exclusivamente .NET 10 y C#. No se permiten runtimes
ni lenguajes alternativos. Todo el código apunta al TFM `net10.0`.

**Justificación**: Fija la cadena de herramientas a una versión LTS única y
bien soportada, evitando la proliferación de runtimes en un proyecto que se
distribuye como un binario CLI.

### II. Estructura de Proyecto Plana

La estructura del repositorio DEBE ser simple y plana. La Clean Architecture,
arquitectura por capas o cualquier patrón que introduzca indirección innecesaria
está PROHIBIDO para un CLI de este tamaño.

Organizar el código fuente por funcionalidad:

```
commands/   ← un archivo por comando CLI
db/         ← acceso a base de datos (esquema, consultas, migraciones)
utils/      ← helpers compartidos (formateo, validación, etc.)
tests/      ← pruebas unitarias que reflejan la estructura del código fuente
```

No se pueden agregar carpetas adicionales en el primer nivel sin una justificación
documentada en la tabla de Seguimiento de Complejidad del plan.

**Justificación**: Un CLI de uso personal no justifica el peso del patrón
repositorio, capas de servicio o contenedores de inyección de dependencias.
La estructura plana mantiene la navegación trivial y el tiempo de incorporación
cercano a cero.

### III. Estilo de Código Microsoft

Todo el código C# DEBE seguir las convenciones oficiales de nomenclatura y
formateo de Microsoft:

- `PascalCase` para tipos, métodos, propiedades y miembros públicos.
- `camelCase` para variables locales y campos privados (el prefijo `_` para
  campos de instancia está permitido pero no es obligatorio; elegir uno y ser
  consistente dentro del archivo).
- Los nombres de archivo coinciden con el tipo principal que contienen
  (`AddCommand.cs` para `AddCommand`).
- La herramienta estándar `dotnet format` es el mecanismo de cumplimiento.

**Justificación**: Seguir el estilo canónico reduce la carga cognitiva para
cualquier desarrollador .NET que lea el código y evita debates innecesarios.

### IV. Manejo de Errores y Códigos de Salida

Los stack traces NUNCA DEBEN mostrarse al usuario. Todas las excepciones DEBEN
capturarse en el manejador de comandos de nivel superior y convertirse en un
mensaje claro y accionable escrito en `stderr`.

Códigos de salida:
- `0` — éxito
- `1` — cualquier error (entrada inválida, falla de BD, comando desconocido, etc.)

**Justificación**: Un CLI es un producto orientado al usuario. Filtrar detalles
internos daña la confianza y la usabilidad. Los códigos de salida consistentes
habilitan el uso en scripts e integración con CI.

### V. Pruebas Unitarias

Toda la lógica de negocio DEBE tener pruebas unitarias. No hay porcentaje mínimo
de cobertura, pero cualquier ruta de código que tome una decisión (ramificación,
validación, transformación) DEBE ser ejercida por al menos una prueba.

- El proyecto de pruebas vive en `tests/` en la raíz del repositorio.
- Usar `xUnit` como framework de pruebas.
- Las pruebas DEBEN ejecutarse con `dotnet test` sin configuración adicional.
- Las pruebas que dependen de base de datos DEBEN usar un archivo SQLite en
  memoria o temporal; no depender del archivo real del usuario `~/.task-cli/tasks.db`.

**Justificación**: Las pruebas de lógica de negocio detectan regresiones
temprano sin requerir ejecuciones de extremo a extremo. Mantener las pruebas
ejecutables con un solo comando garantiza una integración CI sin fricciones.

### VI. Sin Dependencias Innecesarias

Los paquetes NuGet de terceros NO DEBEN agregarse cuando el mismo resultado
puede lograrse con pocas líneas de código .NET 10 estándar.

Antes de agregar cualquier dependencia, documentar en el PR o plan:
1. Qué hace.
2. Por qué la BCL / biblioteca estándar es insuficiente.
3. El estado de mantenimiento y la licencia del paquete.

Permitidos sin justificación: `Microsoft.Data.Sqlite`, `System.CommandLine`
(o equivalente de primer nivel para parsing CLI), `xUnit`.

**Justificación**: Cada dependencia es una carga de mantenimiento. Para un CLI
pequeño, el costo de una dependencia casi siempre supera el beneficio para
problemas solucionables con pocas líneas de código.

### VII. Salida al Terminal

Toda la salida al terminal DEBE ser legible por humanos:

- Usar tablas (columnas alineadas) para listados; evitar volcados no estructurados.
- Usar colores con moderación: solo para estados de tareas y prioridades (ej.
  rojo para vencido/alta prioridad, verde para completado). Nunca colorizar
  texto informativo.
- Escribir mensajes de error en `stderr`; el resto de la salida en `stdout`.
- No agregar spinners de progreso ni animaciones para operaciones que completan
  en menos de un segundo.

**Justificación**: Una salida consistente y predecible hace que la herramienta
sea agradable de usar y su salida segura de parsear cuando se usa en pipes.

### VIII. Almacenamiento SQLite

La aplicación DEBE usar SQLite como único mecanismo de persistencia. El archivo
de base de datos DEBE almacenarse en:

```
~/.task-cli/tasks.db
```

El directorio `~/.task-cli/` DEBE crearse automáticamente en la primera ejecución
si no existe. No se requiere un framework de migraciones; los cambios de esquema
se aplican mediante DDL idempotente (`CREATE TABLE IF NOT EXISTS` y guardas
`ALTER TABLE`) en la capa `db/`.

**Justificación**: Un único archivo local no requiere infraestructura de servidor,
se respalda trivialmente y es apropiado para un gestor de tareas personal.
Almacenarlo en el directorio home del usuario sigue las convenciones CLI y
evita problemas de permisos.

### IX. Idioma de Documentación

Toda la documentación generada por Spec Kit — incluyendo `plan.md`, `research.md`,
`data-model.md`, archivos en `contracts/`, `quickstart.md` y `tasks.md` — DEBE estar
escrita en **español**.

Los nombres de archivos, identificadores de código fuente, mensajes de commit y
convenciones técnicas estándar permanecen en inglés. Solo el contenido en prosa de los
documentos de especificación y diseño es en español.

**Justificación**: El equipo trabaja en español como idioma principal. Mantener la
documentación en español reduce la fricción cognitiva y garantiza que todos los
participantes puedan contribuir sin barreras de idioma.

## Gobernanza

- Esta constitución reemplaza todas las demás convenciones de código documentadas
  en el repositorio.
- Las enmiendas requieren: (1) actualizar este archivo con un incremento de
  versión, (2) actualizar el comentario del Informe de Sincronización al inicio,
  (3) revisar todas las plantillas afectadas listadas en el informe.
- La política de versiones sigue versionado semántico:
  - MAYOR: eliminación de principio, redefinición o cambio de gobernanza
    incompatible hacia atrás.
  - MENOR: nuevo principio o guía materialmente expandida.
  - PARCHE: aclaraciones, redacción, corrección de errores tipográficos.
- El cumplimiento se verifica durante la revisión del plan (gate de Verificación
  de Constitución en `plan.md`) antes de comenzar la implementación.

**Versión**: 1.1.0 | **Ratificado**: 2026-05-17 | **Última enmienda**: 2026-05-18

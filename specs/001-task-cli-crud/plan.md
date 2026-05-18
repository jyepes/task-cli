# Plan de Implementación: CLI de Gestión de Tareas

**Rama**: `001-task-cli-crud` | **Fecha**: 2026-05-18 | **Spec**: [spec.md](spec.md)

**Origen**: Especificación de feature en `/specs/001-task-cli-crud/spec.md`

## Resumen

Construir `task-cli`, un gestor de tareas personal en C# / .NET 10 distribuido como `dotnet tool`.
La herramienta persiste tareas en una base de datos SQLite local (`~/.task-cli/tasks.db`) y expone
siete comandos: `add`, `list`, `show`, `update`, `start`, `done`, `delete`. Toda la salida es en
inglés, con renderizado de tablas alineadas y colores limitados a indicadores de estado y prioridad.

## Contexto Técnico

**Lenguaje/Versión**: C# / .NET 10, TFM `net10.0`

**Dependencias principales**:
- `System.CommandLine` (último prerelease) — parseo de argumentos CLI; pre-aprobado por Constitución VI
- `Microsoft.Data.Sqlite` — acceso a SQLite sin ORM; pre-aprobado por Constitución VI
- `xUnit` — framework de pruebas unitarias; pre-aprobado por Constitución VI

**Almacenamiento**: SQLite en `~/.task-cli/tasks.db`; directorio creado automáticamente en el
primer uso; esquema aplicado mediante DDL idempotente (`CREATE TABLE IF NOT EXISTS`)

**Pruebas**: xUnit; `dotnet test`; pruebas de BD usan SQLite en memoria o archivo temporal;
objetivo ≥ 80% de cobertura de líneas (CE-006)

**Plataforma destino**: Windows, Linux, macOS — cross-platform vía `dotnet tool`

**Tipo de proyecto**: Herramienta CLI, distribuida como dotnet tool global (`dotnet tool install -g task-cli`)

**Objetivos de rendimiento**: Agregar tarea < 5 s (CE-001); listar todas las tareas < 1 s (CE-002)

**Restricciones**:
- Sin stack traces al usuario; salida 0 en éxito, 1 en cualquier error (RF-013, RF-014)
- Todos los mensajes de salida en inglés
- Colores solo para valores de estado y prioridad (RF-017)
- Sin spinner/animación para operaciones sub-segundo (Constitución VII)

**Escala/Alcance**: Uso personal, una sola máquina; sin acceso concurrente, sin autenticación

## Verificación de Constitución

*GATE: Debe pasar antes de la investigación de Fase 0. Verificado nuevamente tras el diseño de Fase 1.*

Verificar cumplimiento de la [constitución del proyecto](.specify/memory/constitution.md) (v1.1.0):

- [x] **I. Lenguaje y Runtime** — C# / .NET 10; TFM `net10.0` en todo el proyecto.
- [x] **II. Estructura Plana** — solo `commands/`, `db/`, `utils/`, `tests/`; sin carpetas adicionales de primer nivel.
- [x] **III. Estilo de Código** — PascalCase para tipos/métodos; camelCase para locales/campos privados; nombres de archivo coinciden con el tipo principal; `dotnet format` aplicado.
- [x] **IV. Manejo de Errores** — catch de nivel superior en cada handler de comando; sin stack traces; salida 0 éxito, 1 cualquier error; errores escritos en `stderr`.
- [x] **V. Pruebas Unitarias** — toda la lógica de negocio probada; `dotnet test`; pruebas de BD usan SQLite en memoria/temporal (nunca `~/.task-cli/tasks.db`); objetivo 80% de cobertura de líneas.
- [x] **VI. Sin Dependencias Innecesarias** — solo `Microsoft.Data.Sqlite`, `System.CommandLine`, `xUnit`; todas pre-aprobadas.
- [x] **VII. Salida al Terminal** — listas como tablas alineadas; colores solo para estado/prioridad; errores a `stderr`.
- [x] **VIII. Almacenamiento SQLite** — `~/.task-cli/tasks.db`; creado automáticamente; DDL idempotente.
- [x] **IX. Idioma de Documentación** — todos los documentos de spec y diseño en español.

**Re-verificación post-diseño**: Todos los gates pasan. Sin violaciones introducidas en Fase 1.

## Estructura del Proyecto

### Documentación (este feature)

```text
specs/001-task-cli-crud/
├── plan.md               # Este archivo
├── research.md           # Salida de Fase 0
├── data-model.md         # Salida de Fase 1
├── contracts/
│   └── cli-schema.md     # Salida de Fase 1 — contratos de comandos CLI
├── quickstart.md         # Salida de Fase 1
└── tasks.md              # Salida de Fase 2 (vía /speckit-tasks — NO creado aquí)
```

### Código Fuente (raíz del repositorio)

```text
task-cli/                        ← proyecto .NET principal
├── task-cli.csproj              ← PackAsTool=true; ToolCommandName=task-cli
├── Program.cs                   ← punto de entrada; wiring del comando raíz; catch de nivel superior
├── commands/
│   ├── AddCommand.cs            ← task-cli add
│   ├── ListCommand.cs           ← task-cli list
│   ├── ShowCommand.cs           ← task-cli show
│   ├── UpdateCommand.cs         ← task-cli update
│   ├── StartCommand.cs          ← task-cli start
│   ├── DoneCommand.cs           ← task-cli done
│   └── DeleteCommand.cs         ← task-cli delete (confirmación stdin para in-progress)
├── db/
│   ├── DbInitializer.cs         ← DDL del esquema + factory de SqliteConnection
│   ├── TaskRepository.cs        ← todas las consultas CRUD; retorna TaskRecord
│   └── TaskRecord.cs            ← POCO que mapea fila de BD ↔ dominio
└── utils/
    ├── TableRenderer.cs         ← salida de tabla alineada con PadRight/PadLeft
    ├── ColorOutput.cs           ← helpers de Console.ForegroundColor; reset tras uso
    └── InputValidator.cs        ← validación de título / prioridad / ID; retorna strings de error

tests/                           ← proyecto xUnit
├── task-cli.tests.csproj
├── commands/
│   ├── AddCommandTests.cs
│   ├── ListCommandTests.cs
│   ├── ShowCommandTests.cs
│   ├── UpdateCommandTests.cs
│   ├── StartCommandTests.cs
│   ├── DoneCommandTests.cs
│   └── DeleteCommandTests.cs
├── db/
│   └── TaskRepositoryTests.cs
└── utils/
    ├── TableRendererTests.cs
    └── InputValidatorTests.cs
```

**Decisión de estructura**: Layout plano según Constitución II. Sin capa de servicios, sin patrón
repositorio más allá de `TaskRepository`, sin contenedor DI. Cada archivo de comando gestiona su
propio parseo de argumentos y delega operaciones de BD directamente a `TaskRepository`. El
`DeleteCommand` recibe un parámetro `Func<string, bool> confirmPrompt` (por defecto stdin) para
mantener la lógica de confirmación testeable sin depender de stdin.

## Seguimiento de Complejidad

> No se detectaron violaciones en la Verificación de Constitución. Tabla intencionalmente vacía.

| Violación | Por qué es necesaria | Alternativa más simple rechazada porque |
|-----------|---------------------|-----------------------------------------|
| — | — | — |

## Artefactos por Fase

- **Fase 0 — Investigación**: [research.md](research.md)
- **Fase 1 — Modelo de Datos**: [data-model.md](data-model.md)
- **Fase 1 — Contratos**: [contracts/cli-schema.md](contracts/cli-schema.md)
- **Fase 1 — Quickstart**: [quickstart.md](quickstart.md)

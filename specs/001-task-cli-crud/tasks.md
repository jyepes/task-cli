# Tareas: CLI de Gestión de Tareas

**Input**: Documentos de diseño en `/specs/001-task-cli-crud/`

**Requisitos**: plan.md ✅, spec.md ✅, data-model.md ✅, contracts/cli-schema.md ✅, quickstart.md ✅

**Pruebas**: Incluidas — CE-006 requiere explícitamente ≥80% de cobertura de líneas con `dotnet test`.

**Organización**: Tareas agrupadas por historia de usuario para habilitar implementación y prueba independiente de cada historia.

## Formato: `[ID] [P?] [Historia] Descripción`

- **[P]**: Puede ejecutarse en paralelo (archivos distintos, sin dependencias)
- **[Historia]**: A qué historia de usuario pertenece la tarea (US1–US5)
- Rutas: `task-cli/` = proyecto principal; `tests/` = proyecto de pruebas xUnit

---

## Fase 1: Configuración (Infraestructura Compartida)

**Propósito**: Inicialización de la solución y proyectos con la configuración correcta de .NET 10

- [X] T001 Crear archivo de solución `task-cli.sln` y `task-cli/task-cli.csproj` (TFM `net10.0`, `PackAsTool=true`, `ToolCommandName=task-cli`, dependencias: `System.CommandLine` último prerelease, `Microsoft.Data.Sqlite`)
- [X] T002 Crear `tests/task-cli.tests.csproj` (TFM `net10.0`, dependencias xUnit + coverlet, referencia de proyecto a `task-cli.csproj`) y agregar a la solución

---

## Fase 2: Fundacional (Prerrequisitos Bloqueantes)

**Propósito**: Capa de BD, utilidades e infraestructura base de la que dependen todas las historias de usuario

**⚠️ CRÍTICO**: Ninguna historia de usuario puede comenzar hasta que esta fase esté completa

- [X] T003 Crear `task-cli/db/TaskRecord.cs` — sealed record con campos: `Id (long)`, `Title (string)`, `Status (string)`, `Priority (string)`, `CreatedAt (DateTime)`, `UpdatedAt (DateTime)` según data-model.md
- [X] T004 Implementar `task-cli/db/DbInitializer.cs` — crear automáticamente el directorio `~/.task-cli/`, abrir `tasks.db`, aplicar DDL idempotente (`CREATE TABLE IF NOT EXISTS tasks ...`) con todas las restricciones de data-model.md, exponer factory `GetConnection()`
- [X] T005 Implementar `task-cli/db/TaskRepository.cs` — métodos: `Add(title, priority)→long`, `GetById(id)→TaskRecord?`, `List(status?, priority?)→IEnumerable<TaskRecord>` (ordenado por prioridad desc y luego created_at asc), `UpdateTitlePriority(id, title?, priority?)`, `UpdateStatus(id, status)`, `Delete(id)` — todos usando consultas parametrizadas de data-model.md
- [X] T006 [P] Implementar `task-cli/utils/InputValidator.cs` — métodos estáticos: `ValidateTitle(string?)→string?`, `ValidatePriority(string?)→string?`, `ValidateStatus(string?)→string?`, `ValidateId(string?)→(long id, string? error)`, `ValidateUpdateArgs(string?, string?)→string?` — devuelven mensajes de error según contracts/cli-schema.md
- [X] T007 [P] Implementar `task-cli/utils/ColorOutput.cs` — helpers estáticos `Write(string text, ConsoleColor color)` y `WriteLine`; `ColorForStatus(string status)→ConsoleColor`; `ColorForPriority(string priority)→ConsoleColor`; siempre resetear `Console.ForegroundColor` tras el uso
- [X] T008 [P] Implementar `task-cli/utils/TableRenderer.cs` — `RenderList(IEnumerable<TaskRecord>)` imprime tabla alineada (columnas ID, Title, Status, Priority, Created con PadRight/PadLeft); `RenderDetail(TaskRecord)` imprime pares etiqueta-valor según el formato de salida de contracts/cli-schema.md
- [X] T009 [P] Implementar `tests/db/TaskRepositoryTests.cs` — pruebas xUnit para todos los métodos de TaskRepository usando SQLite en memoria (`DataSource=:memory:`) o archivo temporal; probar que Add devuelve ID incremental, GetById devuelve null para ID inexistente, List filtra correctamente, UpdateTitlePriority persiste cambios, UpdateStatus cambia estado, Delete elimina la fila
- [X] T010 [P] Implementar `tests/utils/InputValidatorTests.cs` — probar cada validador: título vacío rechazado, valores de prioridad válidos/inválidos, valores de estado válidos/inválidos, ID no entero rechazado, entero positivo aceptado, actualización sin argumentos rechazada

**Punto de control**: Fundación lista — toda la infraestructura de utilidades y BD está probada; puede comenzar la implementación de historias de usuario

---

## Fase 3: Historia de Usuario 1 — Agregar Tareas (Prioridad: P1) 🎯 MVP

**Objetivo**: `task-cli add <title> [--priority <level>]` crea una tarea y confirma con el ID asignado

**Prueba independiente**: `task-cli add "Comprar leche"` → salida `Task added with ID 1.`; `task-cli add ""` → código de salida 1 con error en stderr

- [X] T011 [US1] Implementar `task-cli/commands/AddCommand.cs` — `Command("add")` con argumento `<title>` y opción `--priority` (por defecto `medium`); validar con `InputValidator`; insertar con `TaskRepository.Add`; imprimir `Task added with ID {id}.` en stdout; errores a stderr y salida 1
- [X] T012 [US1] Crear `task-cli/Program.cs` — `RootCommand` raíz, agregar `try/catch` de nivel superior que escribe el mensaje de excepción en stderr y retorna 1; registrar `AddCommand`; invocar `rootCommand.InvokeAsync(args)` y retornar código de salida
- [X] T013 [P] [US1] Implementar `tests/commands/AddCommandTests.cs` — probar: agregar con prioridad por defecto tiene éxito e imprime ID, agregar con `--priority high` tiene éxito, título vacío retorna salida 1 + mensaje en stderr, prioridad inválida `--priority urgente` retorna salida 1 + mensaje en stderr

**Punto de control**: US1 completamente funcional — `task-cli add` funciona de extremo a extremo con validación y persistencia

---

## Fase 4: Historia de Usuario 2 — Listar y Filtrar Tareas (Prioridad: P2)

**Objetivo**: `task-cli list [--status <s>] [--priority <p>]` muestra una tabla ordenada y alineada de tareas con filtros opcionales

**Prueba independiente**: Con ≥1 tarea, `task-cli list` muestra tabla ordenada high→medium→low; `task-cli list --status done` muestra solo tareas completadas; resultado vacío imprime `No tasks found.`

- [X] T014 [US2] Implementar `task-cli/commands/ListCommand.cs` — `Command("list")` con opciones `--status` y `--priority`; validar ambas opciones con `InputValidator`; llamar `TaskRepository.List`; renderizar con `TableRenderer.RenderList`; imprimir `No tasks found.` cuando el resultado está vacío; errores a stderr, salida 1
- [X] T015 [US2] Registrar `ListCommand` en `task-cli/Program.cs`
- [X] T016 [P] [US2] Implementar `tests/commands/ListCommandTests.cs` — probar: listar todas las tareas retorna tabla, `--status pending` filtra correctamente, `--priority high` filtra correctamente, filtros combinados, sin tareas imprime "No tasks found.", `--status` inválido retorna salida 1
- [X] T017 [P] [US2] Implementar `tests/utils/TableRendererTests.cs` — probar alineación de columnas en `RenderList` (todas las filas con el mismo patrón de ancho), línea separadora presente, `RenderDetail` incluye las 6 etiquetas de campos

**Punto de control**: US2 completamente funcional — listado y filtrado funciona independientemente de otras historias

---

## Fase 5: Historia de Usuario 3 — Ver Detalle y Actualizar Tareas (Prioridad: P3)

**Objetivo**: `task-cli show <id>` muestra todos los campos de la tarea; `task-cli update <id> [--title] [--priority]` modifica una tarea

**Prueba independiente**: Con tarea ID 1, `task-cli show 1` imprime bloque de detalle con 6 campos; `task-cli update 1 --title "Nuevo"` imprime `Task 1 updated.` y persiste el cambio

- [X] T018 [US3] Implementar `task-cli/commands/ShowCommand.cs` — `Command("show")` con argumento `<id>`; validar ID con `InputValidator`; obtener con `TaskRepository.GetById`; si no existe imprimir `Task {id} not found.` en stderr (salida 1); renderizar con `TableRenderer.RenderDetail`
- [X] T019 [US3] Implementar `task-cli/commands/UpdateCommand.cs` — `Command("update")` con `<id>`, `--title`, `--priority`; validar que se proporcione al menos una opción; validar ID, título (si se proporciona), prioridad (si se proporciona); llamar `TaskRepository.UpdateTitlePriority`; imprimir `Task {id} updated.`; casos de error a stderr, salida 1
- [X] T020 [US3] Registrar `ShowCommand` y `UpdateCommand` en `task-cli/Program.cs`
- [X] T021 [P] [US3] Implementar `tests/commands/ShowCommandTests.cs` — probar: ID existente muestra todos los campos, ID inexistente retorna salida 1, ID no entero retorna salida 1
- [X] T022 [P] [US3] Implementar `tests/commands/UpdateCommandTests.cs` — probar: actualizar solo título, actualizar solo prioridad, actualizar ambos, sin opciones retorna salida 1, título vacío retorna salida 1, prioridad inválida retorna salida 1, ID inexistente retorna salida 1, updated_at se refresca

**Punto de control**: US3 completamente funcional — show y update funcionan de forma independiente

---

## Fase 6: Historia de Usuario 4 — Iniciar Tareas (Prioridad: P4)

**Objetivo**: `task-cli start <id>` transiciona una tarea de `pending` (o `in-progress`) a `in-progress`; rechaza tareas `done`

**Prueba independiente**: Con tarea pendiente ID 1, `task-cli start 1` → `Task 1 is now in-progress.`; llamada repetida → `Task 1 is already in-progress.`; sobre tarea done → salida 1

- [X] T023 [US4] Implementar `task-cli/commands/StartCommand.cs` — `Command("start")` con `<id>`; validar ID; obtener tarea (no encontrada→salida 1); si está `done` escribir `Cannot start a completed task.` en stderr, salida 1; si ya está `in-progress` imprimir `Task {id} is already in-progress.`, salida 0 (idempotente); si no, llamar `TaskRepository.UpdateStatus(id, "in-progress")` e imprimir `Task {id} is now in-progress.`
- [X] T024 [US4] Registrar `StartCommand` en `task-cli/Program.cs`
- [X] T025 [P] [US4] Implementar `tests/commands/StartCommandTests.cs` — probar: pending→in-progress tiene éxito, idempotente in-progress→in-progress, done→error salida 1, ID inexistente salida 1, updated_at se refresca tras la transición

**Punto de control**: US4 completamente funcional — transición `pending→in-progress` funciona de extremo a extremo

---

## Fase 7: Historia de Usuario 5 — Completar y Eliminar Tareas (Prioridad: P5)

**Objetivo**: `task-cli done <id>` marca una tarea como completada; `task-cli delete <id>` la elimina con guardia de confirmación para tareas `in-progress`

**Prueba independiente**: `task-cli done 1` → `Task 1 marked as done.`; `task-cli delete 2` (pending/done) → `Task 2 deleted.`; `task-cli delete 3` (in-progress) → solicita `[y/N]`

- [X] T026 [US5] Implementar `task-cli/commands/DoneCommand.cs` — `Command("done")` con `<id>`; validar ID; obtener tarea (no encontrada→salida 1); si ya está `done` imprimir `Task {id} is already done.`, salida 0 (idempotente); si no, llamar `TaskRepository.UpdateStatus(id, "done")` e imprimir `Task {id} marked as done.`
- [X] T027 [US5] Implementar `task-cli/commands/DeleteCommand.cs` — `Command("delete")` con `<id>`; constructor acepta `Func<string, bool> confirmPrompt` (por defecto lee desde stdin); validar ID; obtener tarea (no encontrada→salida 1); si está `in-progress` llamar `confirmPrompt` con el mensaje `Task "{title}" is in-progress. Delete? [y/N]: `; si no confirma imprimir `Delete cancelled.`, salida 0; si no, llamar `TaskRepository.Delete` e imprimir `Task {id} deleted.`
- [X] T028 [US5] Registrar `DoneCommand` y `DeleteCommand` en `task-cli/Program.cs`
- [X] T029 [P] [US5] Implementar `tests/commands/DoneCommandTests.cs` — probar: pending→done, in-progress→done, idempotente done→done (salida 0), ID inexistente salida 1, updated_at se refresca
- [X] T030 [P] [US5] Implementar `tests/commands/DeleteCommandTests.cs` — probar: eliminar tarea pending (sin prompt), eliminar tarea done (sin prompt), eliminar in-progress con `confirmPrompt` retornando true (eliminada), eliminar in-progress con `confirmPrompt` retornando false (`Delete cancelled.` salida 0), ID inexistente salida 1

**Punto de control**: US5 completa — ciclo de vida completo cerrado; los 7 comandos son funcionales

---

## Fase 8: Pulido y Aspectos Transversales

**Propósito**: Calidad, cumplimiento y validación de extremo a extremo

- [X] T031 [P] Ejecutar `dotnet format task-cli/task-cli.csproj --verify-no-changes` y `dotnet format tests/task-cli.tests.csproj --verify-no-changes`; corregir cualquier problema de formato
- [X] T032 Ejecutar `dotnet test --collect:"XPlat Code Coverage"` y verificar ≥80% de cobertura de líneas según CE-006; si no se alcanza el umbral, agregar los casos de prueba faltantes
- [X] T033 Validar `quickstart.md` de extremo a extremo: `dotnet build`, `dotnet pack`, `dotnet tool install -g task-cli`, ejecutar los 7 comandos (`add`, `list`, `show`, `update`, `start`, `done`, `delete`) verificando la salida esperada de `contracts/cli-schema.md`

---

## Dependencias y Orden de Ejecución

### Dependencias entre Fases

- **Configuración (Fase 1)**: Sin dependencias — comenzar inmediatamente
- **Fundacional (Fase 2)**: Requiere Fase 1 completa — **bloquea todas las historias de usuario**
- **Historias de usuario (Fases 3–7)**: Todas dependen de la Fase Fundacional (Fase 2)
  - Las historias están ordenadas P1→P5; cada una es comprobable de forma independiente
  - Pueden avanzar en orden de prioridad o en paralelo si hay varios desarrolladores
- **Pulido (Fase 8)**: Requiere que todas las historias de usuario deseadas estén completas

### Dependencias entre Historias de Usuario

| Historia | Depende de | Notas |
|----------|-----------|-------|
| US1 — Agregar (P1) | Fase 2 | Primer incremento MVP; sin dependencias de otras historias |
| US2 — Listar (P2) | Fase 2 | Independiente; necesita ≥1 tarea en BD para pruebas manuales |
| US3 — Ver/Actualizar (P3) | Fase 2 | Independiente; necesita ≥1 tarea en BD para pruebas manuales |
| US4 — Iniciar (P4) | Fase 2 | Habilita ciclo de vida completo; el estado `in-progress` queda alcanzable para pruebas de US5 |
| US5 — Completar/Eliminar (P5) | Fase 2, US4 recomendada | US4 habilita las pruebas automatizadas del escenario eliminar-en-progreso |

### Dentro de Cada Historia de Usuario

1. Implementar el handler del comando (`.cs` en `task-cli/commands/`)
2. Registrar en `Program.cs`
3. Implementar las pruebas del comando (`.cs` en `tests/commands/`)

### Oportunidades de Paralelismo

- T006, T007, T008 (archivos de utilidades) se ejecutan en paralelo — archivos distintos, sin dependencias entre sí
- T009, T010 (pruebas de utilidades/BD) se ejecutan en paralelo — archivos distintos
- Dentro de cada historia: las pruebas de comando con `[P]` pueden ejecutarse una vez terminada la implementación; varios archivos de prueba de historia pueden escribirse en paralelo

---

## Ejemplo Paralelo: Fase 2 — Utilidades

```
# Lanzar todas las implementaciones de utilidades juntas (T006, T007, T008):
Tarea T006: Implementar InputValidator.cs
Tarea T007: Implementar ColorOutput.cs
Tarea T008: Implementar TableRenderer.cs

# Lanzar archivos de prueba correspondientes juntos (T009, T010):
Tarea T009: Implementar TaskRepositoryTests.cs
Tarea T010: Implementar InputValidatorTests.cs
```

## Ejemplo Paralelo: Historia de Usuario 3 (Show + Update)

```
# Después de completar T018 y T019, lanzar pruebas juntas:
Tarea T021: ShowCommandTests.cs
Tarea T022: UpdateCommandTests.cs
```

---

## Estrategia de Implementación

### MVP Primero (Solo Historia de Usuario 1)

1. Completar Fase 1: Configuración
2. Completar Fase 2: Fundacional (CRÍTICO — bloquea todas las historias)
3. Completar Fase 3: Historia de Usuario 1 (comando add)
4. **PARAR Y VALIDAR**: `task-cli add "Tarea de prueba"` retorna `Task added with ID 1.`
5. `dotnet test` pasa para T009, T010, T013

### Entrega Incremental

1. Configuración + Fundacional → `dotnet build` y `dotnet test` pasan (T001–T010)
2. Agregar US1 → `task-cli add` funciona → MVP listo para demo
3. Agregar US2 → `task-cli list` funciona → flujo de visualización principal listo
4. Agregar US3 → `task-cli show` / `update` funcionan → capacidad de edición completa
5. Agregar US4 → `task-cli start` funciona → transiciones de ciclo de vida habilitadas
6. Agregar US5 → `task-cli done` / `delete` funcionan → ciclo de vida completo
7. Pulido → cobertura ≥80%, formato limpio, quickstart validado

### Estrategia de Desarrollador Único

Seguir el orden de prioridad: P1 → P2 → P3 → P4 → P5 → Pulido.
Cada fase termina con un punto de control donde todos los comandos implementados pueden probarse de extremo a extremo.

---

## Notas

- Las tareas con `[P]` = archivos de salida distintos sin dependencias de escritura compartidas
- La etiqueta `[USn]` vincula cada tarea a una historia de usuario específica para trazabilidad
- `DeleteCommand` usa inyección de `Func<string, bool> confirmPrompt` para mantener la lógica de stdin comprobable (ver plan.md)
- SQLite en memoria (`DataSource=:memory:`) debe usarse para todas las pruebas de BD — nunca `~/.task-cli/tasks.db`
- Todos los mensajes de salida del CLI deben estar en inglés (stdout para éxito, stderr para errores)
- Colores solo para valores de estado y prioridad — nunca para texto informativo general (RF-017)
- Código de salida 0 = éxito; código de salida 1 = cualquier error; sin stack traces al usuario (RF-013, RF-014)

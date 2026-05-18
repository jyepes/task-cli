# Contratos de Comandos CLI: task-cli

**Rama**: `001-task-cli-crud` | **Fecha**: 2026-05-18

Todos los comandos escriben la salida normal en `stdout` y los errores en `stderr`.
Código de salida `0` = éxito; código de salida `1` = cualquier error.

---

## `task-cli add`

Agrega una nueva tarea.

```
task-cli add <title> [--priority <level>]
```

| Argumento/Opción | Tipo | Requerido | Por defecto | Valores válidos |
|------------------|------|-----------|-------------|-----------------|
| `<title>` | string | Sí | — | String no vacío |
| `--priority` | string | No | `medium` | `low`, `medium`, `high` |

**Salida en éxito** (stdout):
```
Task added with ID 3.
```

**Casos de error**:
| Condición | Salida | Mensaje (stderr) |
|-----------|--------|-----------------|
| Título vacío | 1 | `Title cannot be empty.` |
| Prioridad inválida | 1 | `Invalid priority 'X'. Valid values: low, medium, high.` |

---

## `task-cli list`

Lista tareas con filtros opcionales.

```
task-cli list [--status <status>] [--priority <level>]
```

| Opción | Tipo | Requerido | Por defecto | Valores válidos |
|--------|------|-----------|-------------|-----------------|
| `--status` | string | No | (todas) | `pending`, `in-progress`, `done` |
| `--priority` | string | No | (todas) | `low`, `medium`, `high` |

**Salida en éxito** (stdout) — tabla alineada, ordenada high → medium → low y luego por fecha de creación:
```
ID  Title              Status       Priority  Created
──  ─────────────────  ───────────  ────────  ───────────────────
1   Buy groceries      pending      high      2026-05-18 10:00
2   Write report       in-progress  medium    2026-05-18 11:30
3   Call dentist       done         low       2026-05-18 12:00
```

**Sin resultados**:
```
No tasks found.
```
Código de salida 0.

**Casos de error**:
| Condición | Salida | Mensaje (stderr) |
|-----------|--------|-----------------|
| Estado inválido | 1 | `Invalid status 'X'. Valid values: pending, in-progress, done.` |
| Prioridad inválida | 1 | `Invalid priority 'X'. Valid values: low, medium, high.` |

---

## `task-cli show`

Muestra el detalle completo de una tarea.

```
task-cli show <id>
```

| Argumento | Tipo | Requerido |
|-----------|------|-----------|
| `<id>` | entero | Sí |

**Salida en éxito** (stdout):
```
ID:        1
Title:     Buy groceries
Status:    pending
Priority:  high
Created:   2026-05-18 10:00:00 UTC
Updated:   2026-05-18 10:00:00 UTC
```

**Casos de error**:
| Condición | Salida | Mensaje (stderr) |
|-----------|--------|-----------------|
| ID no es entero positivo | 1 | `ID must be a positive integer.` |
| Tarea no encontrada | 1 | `Task 999 not found.` |

---

## `task-cli update`

Actualiza el título y/o la prioridad de una tarea.

```
task-cli update <id> [--title <title>] [--priority <level>]
```

| Argumento/Opción | Tipo | Requerido | Restricción |
|------------------|------|-----------|-------------|
| `<id>` | entero | Sí | Entero positivo |
| `--title` | string | No* | No vacío si se proporciona |
| `--priority` | string | No* | `low`, `medium`, `high` |

*Se debe proporcionar al menos `--title` o `--priority`.

**Salida en éxito** (stdout):
```
Task 1 updated.
```

**Casos de error**:
| Condición | Salida | Mensaje (stderr) |
|-----------|--------|-----------------|
| ID no es entero positivo | 1 | `ID must be a positive integer.` |
| Ninguna opción proporcionada | 1 | `Specify at least --title or --priority to update.` |
| Título vacío | 1 | `Title cannot be empty.` |
| Prioridad inválida | 1 | `Invalid priority 'X'. Valid values: low, medium, high.` |
| Tarea no encontrada | 1 | `Task 999 not found.` |

---

## `task-cli start`

Marca una tarea como `in-progress`.

```
task-cli start <id>
```

| Argumento | Tipo | Requerido |
|-----------|------|-----------|
| `<id>` | entero | Sí |

**Salida en éxito** (stdout):
```
Task 1 is now in-progress.
```

**Caso idempotente** (ya está en in-progress):
```
Task 1 is already in-progress.
```
Código de salida 0.

**Casos de error**:
| Condición | Salida | Mensaje (stderr) |
|-----------|--------|-----------------|
| ID no es entero positivo | 1 | `ID must be a positive integer.` |
| Tarea no encontrada | 1 | `Task 999 not found.` |
| Tarea ya completada | 1 | `Cannot start a completed task.` |

---

## `task-cli done`

Marca una tarea como `done`.

```
task-cli done <id>
```

| Argumento | Tipo | Requerido |
|-----------|------|-----------|
| `<id>` | entero | Sí |

**Salida en éxito** (stdout):
```
Task 1 marked as done.
```

**Caso idempotente** (ya está done):
```
Task 1 is already done.
```
Código de salida 0.

**Casos de error**:
| Condición | Salida | Mensaje (stderr) |
|-----------|--------|-----------------|
| ID no es entero positivo | 1 | `ID must be a positive integer.` |
| Tarea no encontrada | 1 | `Task 999 not found.` |

---

## `task-cli delete`

Elimina una tarea. Requiere confirmación explícita si la tarea está en `in-progress`.

```
task-cli delete <id>
```

| Argumento | Tipo | Requerido |
|-----------|------|-----------|
| `<id>` | entero | Sí |

**Flujo para tareas `pending` o `done`** — elimina inmediatamente:
```
Task 1 deleted.
```

**Flujo para tareas `in-progress`** — solicita confirmación:
```
Task "Write report" is in-progress. Delete? [y/N]: 
```
- El usuario escribe `y` o `Y`: tarea eliminada, muestra `Task 2 deleted.`
- Cualquier otra entrada: muestra `Delete cancelled.`, código de salida 0.

**Casos de error**:
| Condición | Salida | Mensaje (stderr) |
|-----------|--------|-----------------|
| ID no es entero positivo | 1 | `ID must be a positive integer.` |
| Tarea no encontrada | 1 | `Task 999 not found.` |

---

## Comportamiento Global

| Escenario | Salida | Notas |
|-----------|--------|-------|
| Comando desconocido | 2 | Gestionado por `System.CommandLine` |
| Flag `--help` | 0 | Gestionado por `System.CommandLine` |
| Flag `--version` | 0 | Gestionado por `System.CommandLine` |
| Excepción no controlada | 1 | Catch de nivel superior en `Program.cs`; mensaje a stderr; sin stack trace |
| Archivo BD faltante en primer uso | 0 | `DbInitializer` crea directorio y archivo automáticamente (RF-015) |

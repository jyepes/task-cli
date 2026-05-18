# Modelo de Datos: CLI de Gestión de Tareas

**Rama**: `001-task-cli-crud` | **Fecha**: 2026-05-18

---

## Entidad: Task (Tarea)

Entidad única; sin relaciones.

| Campo | Tipo C# | Tipo SQLite | Restricciones |
|-------|---------|-------------|---------------|
| `Id` | `long` | `INTEGER` | PRIMARY KEY AUTOINCREMENT |
| `Title` | `string` | `TEXT` | NOT NULL; CHECK(`Title != ''`) |
| `Status` | `string` | `TEXT` | NOT NULL; DEFAULT `'pending'`; CHECK IN (`'pending'`, `'in-progress'`, `'done'`) |
| `Priority` | `string` | `TEXT` | NOT NULL; DEFAULT `'medium'`; CHECK IN (`'low'`, `'medium'`, `'high'`) |
| `CreatedAt` | `DateTime` | `TEXT` | NOT NULL; ISO 8601 UTC (`yyyy-MM-ddTHH:mm:ssZ`) |
| `UpdatedAt` | `DateTime` | `TEXT` | NOT NULL; ISO 8601 UTC; actualizado en cada escritura |

### POCO en C# (`TaskRecord.cs`)

```csharp
public sealed record TaskRecord(
    long Id,
    string Title,
    string Status,
    string Priority,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
```

---

## DDL del Esquema

Aplicado una vez por `DbInitializer` usando `CREATE TABLE IF NOT EXISTS` (idempotente).

```sql
CREATE TABLE IF NOT EXISTS tasks (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,
    title       TEXT    NOT NULL CHECK(title != ''),
    status      TEXT    NOT NULL DEFAULT 'pending'
                        CHECK(status IN ('pending', 'in-progress', 'done')),
    priority    TEXT    NOT NULL DEFAULT 'medium'
                        CHECK(priority IN ('low', 'medium', 'high')),
    created_at  TEXT    NOT NULL,
    updated_at  TEXT    NOT NULL
);
```

---

## Máquina de Estados

```
          start              done
pending ──────► in-progress ──────► done
   │                                  ▲
   └──────────────────────────────────┘
               done (atajo: pending → done permitido)

done → cualquier estado:  NO PERMITIDO (RF-011)
```

| Desde \ Hacia | pending | in-progress | done |
|---------------|---------|-------------|------|
| `pending` | — | ✅ `start` | ✅ `done` |
| `in-progress` | ✗ | — | ✅ `done` |
| `done` | ✗ | ✗ | — |

---

## Patrones de Consulta

### Listar (con filtros opcionales)

```sql
SELECT * FROM tasks
WHERE
  (@status IS NULL OR status = @status)
  AND (@priority IS NULL OR priority = @priority)
ORDER BY
  CASE priority WHEN 'high' THEN 1 WHEN 'medium' THEN 2 WHEN 'low' THEN 3 END ASC,
  created_at ASC;
```

### Obtener por ID

```sql
SELECT * FROM tasks WHERE id = @id;
```

### Insertar

```sql
INSERT INTO tasks (title, status, priority, created_at, updated_at)
VALUES (@title, 'pending', @priority, @now, @now);
SELECT last_insert_rowid();
```

### Actualizar título/prioridad

```sql
UPDATE tasks
SET title = @title, priority = @priority, updated_at = @now
WHERE id = @id;
```

### Actualizar solo estado (start / done)

```sql
UPDATE tasks SET status = @status, updated_at = @now WHERE id = @id;
```

### Eliminar

```sql
DELETE FROM tasks WHERE id = @id;
```

---

## Reglas de Validación (aplicadas en `InputValidator.cs`)

| Campo | Regla | Mensaje de error |
|-------|-------|-----------------|
| `title` | No nulo ni solo espacios | `Title cannot be empty.` |
| `priority` | Uno de `low`, `medium`, `high` | `Invalid priority '{value}'. Valid values: low, medium, high.` |
| `id` | Parseable como entero positivo | `ID must be a positive integer.` |
| Args de `update` | Al menos `--title` o `--priority` proporcionado | `Specify at least --title or --priority to update.` |
| Transición `start` | Estado actual no debe ser `done` | `Cannot start a completed task.` |
| Transición `done` | Sin restricción (idempotente si ya está done) | — |

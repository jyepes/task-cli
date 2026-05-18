# Investigación: CLI de Gestión de Tareas

**Rama**: `001-task-cli-crud` | **Fecha**: 2026-05-18

Todos los ítems pendientes del Contexto Técnico han sido resueltos a continuación.

---

## Decisión 1: Parseo de Argumentos CLI

**Decisión**: Usar `System.CommandLine` (último prerelease disponible en NuGet)

**Justificación**: Pre-aprobado por Constitución VI. Provee enrutamiento estructurado de
subcomandos, generación automática de `--help`, coerción de tipos para opciones/argumentos,
y termina con código 2 en errores de parseo (distinto al código 1 de la aplicación). La API
beta ha sido estable en la práctica desde la versión 2.0.0-beta4; no se esperan cambios
incompatibles para la superficie de comandos requerida.

**Alternativas consideradas**:
- **Switch manual sobre `args[0]`**: Sin dependencias, pero requiere reimplementar texto de
  ayuda, validación y mensajes de error — no justifica el esfuerzo para 7 comandos.
- **Cocona / CliFx**: Más ergonómicos, pero no pre-aprobados y agregan una dependencia no
  justificada cuando `System.CommandLine` es suficiente.

---

## Decisión 2: Gestión de Conexión SQLite

**Decisión**: Abrir y cerrar un `SqliteConnection` por invocación de comando; sin pool de conexiones.

**Justificación**: Una herramienta CLI ejecuta un comando por proceso. El pool de conexiones
no aporta beneficio y complica la gestión del ciclo de vida. `DbInitializer.CreateConnection(string dbPath)`
retorna un nuevo `SqliteConnection` por llamada; los callers lo abren/disponen mediante `using`.

**Alternativas consideradas**:
- **Conexión singleton**: Innecesaria para el modelo de un comando por proceso.
- **Dapper / EF Core**: Sobrecarga de ORM no justificada para 6 consultas simples; Constitución VI
  prohíbe dependencias salvo que la BCL sea insuficiente.

---

## Decisión 3: Empaquetado como dotnet Tool

**Decisión**: Configurar `<PackAsTool>true</PackAsTool>` y `<ToolCommandName>task-cli</ToolCommandName>`
en el `.csproj`. Publicar en un feed NuGet local o en NuGet.org para distribución.

**Justificación**: Mecanismo estándar de .NET para herramientas CLI globales. Los usuarios instalan
con `dotnet tool install -g task-cli`. Cross-platform sin compilaciones separadas por sistema operativo.

**Propiedades relevantes del .csproj**:
```xml
<PackAsTool>true</PackAsTool>
<ToolCommandName>task-cli</ToolCommandName>
<PackageId>task-cli</PackageId>
<Version>1.0.0</Version>
```

**Alternativas consideradas**:
- **Binario self-contained / NativeAOT**: Mejor tiempo de arranque; requiere compilaciones por
  plataforma y matriz de CI. Aceptable para v2 si el tiempo de arranque se convierte en un problema.

---

## Decisión 4: Renderizado de Tablas

**Decisión**: Usar `string.PadRight()` / `string.PadLeft()` con un pase previo sobre los datos
para calcular anchos de columna, luego renderizar con `Console.Write`.

**Justificación**: Sin dependencia adicional. Un cálculo de ancho en un pase (máximo entre longitud
del encabezado y el valor más largo por columna) seguido de filas formateadas es ~30 líneas de código.
`TableRenderer.Render(IEnumerable<string[]> rows, string[] headers)` encapsula esto.

**Alternativas consideradas**:
- **Spectre.Console**: Renderizado de tablas de primera clase, pero agrega una dependencia no
  aprobada. Rechazado por Constitución VI.

---

## Decisión 5: Salida de Color

**Decisión**: Usar `Console.ForegroundColor = ConsoleColor.X` + `Console.ResetColor()`, envuelto
en helpers estáticos en `ColorOutput.cs`.

**Justificación**: Integrado en la BCL de .NET; cross-platform (Consola Windows y terminales ANSI
en Linux/macOS). Sin dependencia adicional.

**Mapeo de colores**:
| Valor | Color |
|-------|-------|
| Estado: `pending` | Por defecto (sin color) |
| Estado: `in-progress` | Amarillo |
| Estado: `done` | Verde |
| Prioridad: `low` | Por defecto (sin color) |
| Prioridad: `medium` | Cian |
| Prioridad: `high` | Rojo |

---

## Decisión 6: Confirmación por stdin en Delete

**Decisión**: Extraer el prompt de confirmación a un parámetro `Func<string, bool> confirmPrompt`
en `DeleteCommand`, con valor por defecto a una lambda que escribe en `stdout` y lee de `Console.ReadLine()`.

**Justificación**: Mantiene la lógica de confirmación testeable en pruebas unitarias inyectando un
`Func` que retorna `true`/`false` sin tocar stdin. No se necesita abstracción de interfaz completa
(un `Func` es suficiente según el principio de estructura plana de Constitución II).

---

## Decisión 7: Orden de Prioridad en SQL

**Decisión**: Usar una expresión `CASE` en la cláusula `ORDER BY` para el orden de prioridad.

```sql
ORDER BY
  CASE priority WHEN 'high' THEN 1 WHEN 'medium' THEN 2 WHEN 'low' THEN 3 END ASC,
  created_at ASC
```

**Justificación**: SQLite no tiene ordenamiento nativo de enums. Una expresión `CASE` es idiomática
y no requiere cambios de esquema. Ordenado high → medium → low y luego por fecha de creación
ascendente, según RF-005.

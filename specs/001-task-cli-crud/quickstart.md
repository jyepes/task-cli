# Guía de Inicio Rápido: task-cli

**Rama**: `001-task-cli-crud` | **Fecha**: 2026-05-18

---

## Requisitos Previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download) instalado
- `dotnet` disponible en el PATH

---

## Compilar

```bash
# Desde la raíz del repositorio
dotnet build task-cli/task-cli.csproj
```

---

## Ejecutar Pruebas

```bash
# Desde la raíz del repositorio — ejecuta todas las pruebas xUnit
dotnet test

# Con reporte de cobertura (requiere coverlet)
dotnet test --collect:"XPlat Code Coverage"
```

Las pruebas usan SQLite en memoria o archivo temporal; nunca tocan `~/.task-cli/tasks.db`.

---

## Instalar Localmente (para desarrollo)

```bash
# Empaquetar e instalar desde fuente local
dotnet pack task-cli/task-cli.csproj -o ./nupkg
dotnet tool install -g task-cli --add-source ./nupkg

# Reinstalar tras cambios
dotnet tool uninstall -g task-cli
dotnet pack task-cli/task-cli.csproj -o ./nupkg
dotnet tool install -g task-cli --add-source ./nupkg
```

---

## Uso

```bash
# Agregar una tarea (prioridad por defecto: 'medium')
task-cli add "Comprar víveres"
task-cli add "Corregir bug en producción" --priority high

# Listar todas las tareas
task-cli list

# Filtrar por estado o prioridad
task-cli list --status pending
task-cli list --priority high
task-cli list --status pending --priority high

# Ver detalle de una tarea
task-cli show 1

# Actualizar título y/o prioridad
task-cli update 1 --title "Comprar víveres orgánicos"
task-cli update 1 --priority low
task-cli update 1 --title "Nuevo título" --priority high

# Marcar como en progreso
task-cli start 1

# Marcar como completada
task-cli done 1

# Eliminar una tarea (pide confirmación si está en progreso)
task-cli delete 1
```

---

## Almacenamiento de Datos

Las tareas se guardan en `~/.task-cli/tasks.db` (SQLite).
El directorio y el archivo se crean automáticamente en el primer uso.

Para reiniciar todos los datos:

```bash
rm ~/.task-cli/tasks.db           # Linux/macOS
Remove-Item ~\.task-cli\tasks.db  # Windows PowerShell
```

---

## Estructura del Proyecto

```
task-cli/          ← proyecto principal (C# / .NET 10)
tests/             ← pruebas unitarias xUnit
specs/             ← especificaciones y planes de feature
```

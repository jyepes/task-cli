# Especificación de Feature: CLI de Gestión de Tareas

**Feature Branch**: `001-task-cli-crud`

**Creado**: 2026-05-17

**Estado**: Borrador

**Input**: CLI de gestión de tareas llamado task-cli con operaciones CRUD completas desde la terminal.

---

## Escenarios de Usuario y Pruebas *(obligatorio)*

### Historia de Usuario 1 - Agregar Tareas (Prioridad: P1)

El usuario necesita registrar nuevas tareas desde la terminal especificando el título y,
opcionalmente, una prioridad. Esta es la operación más fundamental: sin ella, el resto
de las funcionalidades no tienen utilidad.

**Por qué esta prioridad**: Es el punto de entrada de toda la funcionalidad. Una herramienta
de gestión de tareas no entrega valor sin la capacidad de crear tareas.

**Prueba Independiente**: Se puede probar ejecutando `task-cli add "Título"` y verificando
que la tarea aparece en la lista. Entrega valor inmediato: el usuario puede empezar a
registrar tareas.

**Escenarios de Aceptación**:

1. **Dado** que no hay tareas registradas, **cuando** el usuario ejecuta
   `task-cli add "Comprar leche"`, **entonces** se crea una tarea con título "Comprar leche",
   estado `pending`, prioridad `medium` y se muestra un mensaje de confirmación con el ID asignado.

2. **Dado** que el usuario quiere una tarea de alta prioridad, **cuando** ejecuta
   `task-cli add "Reunión urgente" --priority high`, **entonces** se crea la tarea con
   prioridad `high` y se confirma su creación con el ID.

3. **Dado** que el usuario intenta crear una tarea con título vacío, **cuando** ejecuta
   `task-cli add ""`, **entonces** el sistema muestra un error claro indicando que el
   título es obligatorio y termina con código de salida 1.

4. **Dado** que el usuario ingresa una prioridad inválida, **cuando** ejecuta
   `task-cli add "Tarea" --priority urgente`, **entonces** el sistema muestra un error
   indicando los valores válidos (`low`, `medium`, `high`) y termina con código de salida 1.

---

### Historia de Usuario 2 - Listar y Filtrar Tareas (Prioridad: P2)

El usuario necesita ver todas sus tareas organizadas de forma clara, con la posibilidad
de filtrar por estado o prioridad para encontrar rápidamente lo que busca.

**Por qué esta prioridad**: Una vez que hay tareas, visualizarlas es la acción más
frecuente. Es el panel de control del usuario.

**Prueba Independiente**: Con al menos una tarea existente, ejecutar `task-cli list`
debe mostrar todas las tareas en una tabla ordenada. Los filtros pueden validarse
individualmente.

**Escenarios de Aceptación**:

1. **Dado** que existen tareas con distintas prioridades y estados, **cuando** el usuario
   ejecuta `task-cli list`, **entonces** se muestra una tabla con todas las tareas ordenadas
   por prioridad descendente (high → medium → low) y luego por fecha de creación ascendente.

2. **Dado** que el usuario quiere ver solo tareas pendientes, **cuando** ejecuta
   `task-cli list --status pending`, **entonces** se muestran únicamente las tareas con
   estado `pending`.

3. **Dado** que el usuario quiere ver solo tareas de alta prioridad, **cuando** ejecuta
   `task-cli list --priority high`, **entonces** se muestran únicamente las tareas con
   prioridad `high`.

4. **Dado** que el usuario combina filtros, **cuando** ejecuta
   `task-cli list --status pending --priority high`, **entonces** se muestran solo las
   tareas que cumplen ambas condiciones.

5. **Dado** que no hay tareas registradas, **cuando** el usuario ejecuta `task-cli list`,
   **entonces** se muestra un mensaje indicando que no hay tareas y termina con código 0.

---

### Historia de Usuario 3 - Ver Detalle y Actualizar Tareas (Prioridad: P3)

El usuario necesita consultar todos los datos de una tarea específica y poder modificar
su título o prioridad cuando la situación cambia.

**Por qué esta prioridad**: Complementa la gestión básica. Las tareas evolucionan y el
usuario necesita poder ajustarlas.

**Prueba Independiente**: Con una tarea existente, `task-cli show <id>` debe mostrar
todos sus campos. `task-cli update <id> --title "Nuevo"` debe actualizar el título.

**Escenarios de Aceptación**:

1. **Dado** que existe una tarea con ID 1, **cuando** el usuario ejecuta `task-cli show 1`,
   **entonces** se muestran todos los campos de la tarea: ID, título, estado, prioridad,
   fecha de creación y fecha de última modificación.

2. **Dado** que existe una tarea con ID 1, **cuando** el usuario ejecuta
   `task-cli update 1 --title "Nuevo título"`, **entonces** el título se actualiza y
   la fecha de última modificación refleja el momento del cambio.

3. **Dado** que existe una tarea con ID 1, **cuando** el usuario ejecuta
   `task-cli update 1 --priority low`, **entonces** la prioridad cambia a `low` y
   la fecha de modificación se actualiza.

4. **Dado** que el ID no existe, **cuando** el usuario ejecuta `task-cli show 999`,
   **entonces** se muestra un error claro indicando que la tarea no existe y termina
   con código de salida 1.

5. **Dado** que el usuario intenta actualizar el título con un valor vacío, **cuando**
   ejecuta `task-cli update 1 --title ""`, **entonces** el sistema rechaza la operación
   con un mensaje de error claro.

---

### Historia de Usuario 4 - Iniciar Tareas (Prioridad: P4)

El usuario necesita marcar una tarea como `in-progress` para señalar que está trabajando
activamente en ella. Esto habilita el flujo de trabajo completo y permite que la protección
de eliminación sea comprobable sin manipular la base de datos directamente.

**Por qué esta prioridad**: Necesario para completar el ciclo de vida de la tarea y para
que los escenarios de eliminación con confirmación sean verificables de forma automatizada.

**Prueba Independiente**: Con una tarea pendiente, `task-cli start <id>` debe cambiar su
estado a `in-progress`. Puede verificarse con `task-cli show <id>`.

**Escenarios de Aceptación**:

1. **Dado** que existe una tarea con ID 1 en estado `pending`, **cuando** el usuario ejecuta
   `task-cli start 1`, **entonces** el estado cambia a `in-progress`, la fecha de modificación
   se actualiza y se muestra confirmación.

2. **Dado** que la tarea ya está en estado `in-progress`, **cuando** el usuario ejecuta
   `task-cli start <id>`, **entonces** el sistema informa que la tarea ya está en progreso
   y no realiza cambios (operación idempotente).

3. **Dado** que la tarea está en estado `done`, **cuando** el usuario ejecuta
   `task-cli start <id>`, **entonces** el sistema muestra un error indicando que una tarea
   completada no puede volver a `in-progress`, y termina con código de salida 1.

4. **Dado** que el ID no existe, **cuando** el usuario ejecuta `task-cli start 999`,
   **entonces** el sistema muestra un error claro y termina con código de salida 1.

---

### Historia de Usuario 5 - Completar y Eliminar Tareas (Prioridad: P5)

El usuario necesita marcar tareas como completadas cuando las finaliza, y eliminar
tareas que ya no son relevantes. La eliminación de tareas en progreso requiere
confirmación explícita para evitar pérdidas accidentales.

**Por qué esta prioridad**: Cierra el ciclo de vida de una tarea. Es importante pero
el sistema entrega valor desde antes de tener esta funcionalidad.

**Prueba Independiente**: Con tareas en distintos estados, `task-cli done <id>` y
`task-cli delete <id>` deben funcionar según las restricciones definidas.

**Escenarios de Aceptación**:

1. **Dado** que existe una tarea pendiente con ID 2, **cuando** el usuario ejecuta
   `task-cli done 2`, **entonces** el estado cambia a `done`, la fecha de modificación
   se actualiza y se muestra confirmación.

2. **Dado** que existe una tarea con ID 3 en cualquier estado que no sea `in-progress`,
   **cuando** el usuario ejecuta `task-cli delete 3`, **entonces** la tarea se elimina
   y se muestra confirmación.

3. **Dado** que existe una tarea con ID 4 en estado `in-progress`, **cuando** el usuario
   ejecuta `task-cli delete 4`, **entonces** el sistema solicita confirmación explícita
   mostrando el título de la tarea antes de proceder.

4. **Dado** que la tarea está en `in-progress` y el sistema pide confirmación, **cuando**
   el usuario confirma, **entonces** la tarea se elimina definitivamente.

5. **Dado** que la tarea está en `in-progress` y el sistema pide confirmación, **cuando**
   el usuario cancela o no confirma, **entonces** la tarea no se elimina y se muestra
   un mensaje indicando que la operación fue cancelada.

---

### Casos Límite

- ¿Qué ocurre si se ejecuta `task-cli done` sobre una tarea ya completada?
  El sistema informa que la tarea ya está completada y no realiza cambios (operación idempotente).
- ¿Qué ocurre si el ID proporcionado no es un número entero?
  El sistema muestra un error indicando que el ID debe ser un número entero positivo.
- ¿Qué ocurre si la base de datos no existe al ejecutar el primer comando?
  El sistema la crea automáticamente en `~/.task-cli/tasks.db` antes de procesar el comando.
- ¿Qué ocurre si `task-cli list` se ejecuta sin tareas que coincidan con los filtros?
  Se muestra un mensaje informativo (sin tabla vacía) y termina con código 0.

---

## Requisitos *(obligatorio)*

### Requisitos Funcionales

- **RF-001**: El sistema DEBE permitir crear tareas con un título obligatorio y prioridad
  opcional (por defecto `medium`).
- **RF-002**: El sistema DEBE asignar automáticamente un ID único autoincremental a cada tarea.
- **RF-003**: El sistema DEBE registrar automáticamente la fecha y hora de creación y de
  última modificación de cada tarea.
- **RF-004**: El sistema DEBE rechazar la creación o actualización de tareas con título vacío,
  mostrando un mensaje de error claro.
- **RF-005**: El sistema DEBE listar todas las tareas ordenadas por prioridad descendente
  (high → medium → low) y, dentro de la misma prioridad, por fecha de creación ascendente.
- **RF-006**: El sistema DEBE soportar filtrado de lista por estado (`pending`, `in-progress`,
  `done`) y por prioridad (`low`, `medium`, `high`), de forma independiente o combinada.
- **RF-007**: El sistema DEBE mostrar el detalle completo de una tarea identificada por su ID.
- **RF-008**: El sistema DEBE permitir actualizar el título y/o la prioridad de una tarea
  existente, actualizando también la fecha de modificación.
- **RF-009**: El sistema DEBE permitir marcar una tarea como `in-progress` mediante el comando `start <id>`.
- **RF-010**: El sistema DEBE permitir marcar una tarea como `done` mediante el comando `done <id>`.
- **RF-011**: El ciclo de vida de una tarea es unidireccional y no permite retrocesos: una tarea `done` NO PUEDE volver a `in-progress` ni a `pending`; una tarea `in-progress` NO PUEDE volver a `pending`. El atajo `pending` → `done` (sin pasar por `in-progress`) SÍ está permitido.
- **RF-012**: El sistema DEBE solicitar confirmación explícita antes de eliminar una tarea
  cuyo estado sea `in-progress`.
- **RF-013**: El sistema DEBE terminar con código de salida `0` en operaciones exitosas y
  `1` en cualquier error.
- **RF-014**: El sistema NUNCA DEBE mostrar stack traces al usuario; los errores se presentan
  como mensajes claros y accionables.
- **RF-015**: El sistema DEBE crear automáticamente el directorio `~/.task-cli/` y la base
  de datos en la primera ejecución.
- **RF-016**: Las listas de tareas DEBEN presentarse en formato de tabla con columnas alineadas.
- **RF-017**: Los colores en la salida DEBEN usarse exclusivamente para indicar estados y
  prioridades (no para texto informativo general).

### Entidades Clave

- **Tarea**: Unidad de trabajo que el usuario quiere registrar y gestionar.
  - Identificador único (entero autoincremental)
  - Título (texto, obligatorio, no vacío)
  - Estado: `pending` | `in-progress` | `done`
  - Prioridad: `low` | `medium` | `high`
  - Fecha de creación (asignada automáticamente al crear)
  - Fecha de última modificación (actualizada en cada cambio)

---

## Criterios de Éxito *(obligatorio)*

### Resultados Medibles

- **CE-001**: El usuario puede registrar una nueva tarea en menos de 5 segundos desde la
  terminal, incluyendo la confirmación visible del ID asignado.
- **CE-002**: El usuario puede ver todas sus tareas en una tabla legible en menos de
  1 segundo, independientemente del número de tareas almacenadas.
- **CE-003**: El 100% de los comandos documentados funciona correctamente en la primera
  ejecución sin configuración previa por parte del usuario.
- **CE-004**: Ningún error interno es visible para el usuario; todos los mensajes de error
  son comprensibles y sugieren una acción correctiva.
- **CE-005**: Las tareas en progreso nunca se eliminan accidentalmente; la confirmación
  explícita es siempre requerida.
- **CE-006**: Toda la lógica de negocio está cubierta por pruebas unitarias con un mínimo
  del **80% de cobertura de líneas**, ejecutables con un único comando (`dotnet test`).

---

## Suposiciones

- El CLI está destinado a uso personal en una sola máquina; no se requiere sincronización
  entre dispositivos ni multiusuario.
- El usuario tiene acceso de escritura a su directorio home (`~`).
- La herramienta se ejecuta en entornos Windows, Linux y macOS (cross-platform).
- No se requiere autenticación ni control de acceso; la seguridad del sistema operativo
  es suficiente.
- El comando `task-cli` se registra como ejecutable global tras la instalación; esta
  especificación no cubre el proceso de instalación/distribución.
- El comando `task-cli start <id>` está incluido en esta especificación (ver §Clarificaciones y US4).

### Restricciones Técnicas

- **Lenguaje**: C# con .NET (versión LTS más reciente).
- **Persistencia**: SQLite vía Microsoft.Data.Sqlite o similar, almacenado en `~/.task-cli/tasks.db`.
- **Distribución**: Publicación como `dotnet tool` global (`dotnet tool install -g task-cli`); requiere .NET runtime instalado en la máquina del usuario.
- **Idioma de salida**: Todos los mensajes del CLI (confirmaciones, errores, cabeceras de tabla) se muestran en **inglés**.

## Clarificaciones

### Sesión 2026-05-18

- Q: ¿Qué lenguaje/runtime se usará para implementar `task-cli`? → A: C# / .NET
- Q: ¿En qué idioma deben mostrarse los mensajes de salida del CLI? → A: Inglés
- Q: ¿Cómo se asigna el estado `in-progress` en esta iteración? → A: Agregar comando `task-cli start <id>`
- Q: ¿Cómo debe distribuirse `task-cli`? → A: `dotnet tool install -g task-cli`
- Q: ¿Qué umbral mínimo de cobertura de pruebas unitarias es aceptable? → A: 80% de cobertura de líneas

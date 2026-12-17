# Documentación del Módulo de Eventos — TajaRide

## ¿Qué hace esta parte?
Permite consultar todos los eventos de la comunidad de Tajamar tanto en un calendario mensual interactivo como en una lista filtrable por nombre o localización. Al pulsar sobre un evento se abre un panel lateral con sus detalles (fecha, hora, localización, organizador, capacidad y coste), acceso a **Ver grupos** si el evento admite grupos, opción para **Eliminar evento** y enlace a `/crear-evento`.

---

## 1. Base de datos (SQL Server)
El módulo se apoya en la tabla principal de eventos y sus relaciones con grupos y asistencia:

- **`EVENTOS`**: almacena cada evento con `idEvento` (formato `ev-1`, `ev-2`, etc.), `NombreEvento`, `CapacidadEvento`, `LocalizacionEvento`, `FechaEvento`, `OrganizadorEvento`, `CosteEvento` y `GrupoEvento` (indica si permite grupos).
- **`GRUPOS`**, **`MIEMBROSGRUPO`** y **`ASISTENTES`**: vinculan los eventos con los grupos creados por los alumnos y los registros de asistencia.

---

## 2. Backend (.NET / C#)
La gestión de eventos se expone en **`EventosController.cs`** bajo la ruta base `/api/eventos`:

| Método | Ruta | ¿Qué hace? |
| :--- | :--- | :--- |
| `GET` | `/api/eventos` | Devuelve la lista completa de eventos registrados. |
| `POST` | `/api/eventos` | Calcula el siguiente ID correlativo (`ev-N`), guarda el nuevo evento en la base de datos y devuelve el evento creado. |
| `DELETE` | `/api/eventos/{idEvento}` | Elimina el evento indicado por su ID (devuelve `404` si no existe). |
| `GET` | `/api/eventos/prueba` | Ruta de comprobación rápida para verificar que el controlador responde. |

---

## 3. Frontend (Angular)
La pantalla del calendario y listado de eventos se divide entre la plantilla y el componente `Eventos`:

- **`eventos.html`**: muestra la cabecera con el contador total y el enlace a `/crear-evento`, el calendario mensual con leyenda de eventos normales y grupales, el buscador por nombre o localización, las tarjetas de eventos y el panel lateral de detalles del evento seleccionado.
- **`eventos.ts`**: obtiene los eventos al iniciar, construye los días y huecos del mes (`generarCalendario`), permite navegar entre meses o volver a hoy, filtra los eventos en tiempo real (`eventosFiltrados`), abre o cierra el panel de detalles, navega a `/grupos-evento/:idEvento` cuando el evento es grupal y recarga la lista tras borrar un evento.

---

### Cómo cambian los elementos según el rol o el estado en esta pantalla
- **Eventos grupales vs. individuales**: los eventos con `grupoEvento` activo se destacan visualmente en el calendario y en las etiquetas, y dentro del panel de detalles muestran el botón **Ver grupos** para ir a `/grupos-evento/:idEvento`.
- **Sin resultados o sin eventos**: si la búsqueda no coincide con ningún evento o no hay eventos publicados, se muestra un mensaje vacío adaptado a si hay texto escrito en el buscador o no.
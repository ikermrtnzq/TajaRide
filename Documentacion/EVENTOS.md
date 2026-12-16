# Eventos y calendario

Este documento recoge cómo se muestran y gestionan los eventos en la interfaz (`Eventos` y `CrearEvento`) y cómo se conectan con la API del backend (`EventosController`).

## Pantalla de eventos y calendario (`Eventos` / `app-eventos`)

Muestra los eventos en un calendario mensual de lunes a domingo y permite consultar detalles, saltar a los grupos del evento o borrarlo.

### Flujo y acciones

* **Carga inicial:** Al iniciar el componente, pide la lista de eventos con `ServiceEventos.obtenerEventosAsync()`, toma el mes y el año actuales y construye la cuadrícula del calendario.
* **Navegación por el calendario:** Permite ir al mes anterior (`mesAnterior`), al mes siguiente (`mesSiguiente`) o volver al día de hoy (`volverHoy`). Marca el día actual (`esHoy`) y detecta qué eventos caen en cada día (`esMismoDia`).
* **Detalle y grupos:** Al pulsar un evento (`seleccionarEvento`), abre su panel de detalles (y permite cerrarlo con `cerrarDetalles`). Desde ahí se puede ir a la vista de grupos del evento en `/grupos-evento/:idEvento` (`verGruposEvento`).
* **Borrado:** Elimina el evento llamando a `ServiceEventos.borrarEventoAsync(idEvento)`, refresca la lista desde el servidor y cierra el panel de detalles si correspondía al evento borrado.

## Pantalla de creación (`CrearEvento` / `app-crear-evento`)

Formulario para dar de alta un evento nuevo y volver al listado.

### Campos y envío

* Recoge desde la plantilla los valores de nombre, localización, fecha, capacidad, organizador, coste y si admite grupos (`cajagrupo` marcado).
* Construye un objeto `Evento` (con id vacío inicial, ya que el backend asigna el identificador `ev-N`) y lo envía mediante `ServiceEventos.crearEventoAsync(evento)`.
* Al terminar, redirige a `/eventos`. También permite volver atrás sin crear con `volverEventos`.

## Endpoints relacionados (`EventosController`)

* `GET /api/eventos`: Devuelve todos los eventos registrados.
* `POST /api/eventos`: Crea un evento nuevo asignándole automáticamente el siguiente ID correlativo (`ev-1`, `ev-2`, etc.).
* `DELETE /api/eventos/{idEvento}`: Borra el evento indicado (devuelve `404` si no existe).
* `GET /api/eventos/prueba`: Endpoint de comprobación rápida del controlador.
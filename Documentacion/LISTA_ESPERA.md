# Listas de espera

Este documento recoge cómo se muestran y gestionan las listas de espera en la interfaz de viajes (`Viajes`) y cómo se conectan con la API del backend (`ListaEsperaController` y `SolicitudesController`).

## Lista de espera en el detalle del viaje (`Viajes`)

Muestra las personas apuntadas a la lista de espera de un viaje y permite al usuario salir de ella o al conductor quitar a una persona.

### Flujo y acciones

* **Carga del detalle:** Al consultar un viaje, el componente obtiene también sus pasajeros, solicitudes y lista de espera mediante `ViajesService.getListaEspera(idViaje)`. La lista solo incluye entradas activas y se ordena por fecha de alta.
* **Apuntarse:** Cuando el viaje está completo, el usuario puede apuntarse con `apuntarseListaEspera`. El componente actualiza el detalle y muestra un aviso de confirmación. No se permite apuntarse si el usuario ya tiene una entrada activa, una reserva o una solicitud/invitación activa, ni si es el conductor.
* **Salir:** El usuario que está en la lista puede salir con `salirListaEspera`. La entrada queda cancelada y el detalle se vuelve a cargar.
* **Quitar a una persona:** El conductor puede eliminar a una persona con `sacarListaEspera`. La entrada queda cancelada y la lista se actualiza.
* **Plaza liberada:** Al cancelar una reserva, el backend calcula las plazas libres y selecciona las primeras entradas válidas por orden de llegada. Crea para ellas una solicitud pendiente y cambia su estado a `ASIGNADA`. No se promociona a personas si el viaje ya ha salido.

## Endpoints relacionados (`ListaEsperaController` / `SolicitudesController`)

* `GET /api/ListaEspera/viaje/{idViaje}`: Devuelve las personas que siguen `EN_ESPERA`, ordenadas por fecha de alta e identificador.
* `POST /api/ListaEspera/alta?idViaje={idViaje}&idUsuario={idUsuario}`: Añade al usuario a la lista o reactiva una entrada cancelada. Solo acepta viajes completos que aún no hayan salido.
* `DELETE /api/ListaEspera/viaje/{idViaje}/usuario/{idUsuario}/salir`: Permite al usuario cancelar su propia entrada.
* `DELETE /api/ListaEspera/viaje/{idViaje}/usuario/{idUsuario}?idConductor={idConductor}`: Permite al conductor quitar al usuario de la lista.
* `PUT /api/solicitudes/cancelar/{idViaje}`: Cancela una reserva o solicitud y, si quedan plazas, inicia la promoción de personas de la lista de espera.

## Trayectos recurrentes en la pantalla de viajes (`Viajes`)

La opción **Trayectos recurrentes** muestra viajes futuros y prioriza los publicados por conductores con los que el usuario ya ha compartido viajes anteriores.

### Flujo y acciones

* **Carga de datos:** Al cargar la pantalla, el componente obtiene todos los viajes y las reservas del usuario mediante `ServiceViajes.getViajes()` y `ServiceViajes.getMisReservas(idUsuario)`.
* **Cálculo de conductores habituales:** Cuenta las reservas del usuario cuyos viajes ya han pasado, agrupándolas por conductor.
* **Filtrado y orden:** Al seleccionar **Trayectos recurrentes**, muestra los viajes que todavía no han pasado y los ordena de mayor a menor según el número de viajes anteriores compartidos con cada conductor.
* **Búsqueda:** El filtro se combina con los campos de origen, destino y fecha. Los resultados se muestran paginados, con seis viajes por página.

En la implementación actual no se crean viajes periódicos ni se configuran días u horarios de recurrencia. Esta opción recomienda viajes futuros basándose en el historial compartido con sus conductores.

## Endpoints relacionados con trayectos recurrentes (`ServiceViajes`)

* `GET /api/viajes`: Obtiene los viajes disponibles; el componente usa estos datos para mostrar los trayectos futuros.
* `GET /api/viajes/reservas/{idUsuario}`: Obtiene las reservas del usuario, utilizadas para identificar viajes pasados compartidos y priorizar conductores.

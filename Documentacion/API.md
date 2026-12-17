# Guía de Endpoints de TajaRide

Referencia de los endpoints de la API de TajaRide, agrupados siguiendo el flujo de uso habitual de la aplicación: conexión, usuarios y perfil, eventos, grupos, coches, viajes, solicitudes/reservas, lista de espera, notificaciones y direcciones.

> **Notas generales:**
> * Todas las rutas cuelgan de `/api/...`.
> * Las rutas o controladores marcados con **[Requiere sesión]** exigen token JWT y, en la mayoría de los casos, toman el ID del usuario autenticado directamente de la sesión.

---

## 1. Conexión (`api/conexion`)

Comprobación rápida para saber si el servidor responde y puede conectarse a SQL Server.

* **`GET /api/conexion`**
  * **Qué hace:** Verifica la conexión con la base de datos.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con `"Conexión con SQL DEVELOPER correcta"`, o `500` con el motivo del fallo.

---

## 2. Usuarios y Perfil (`api/usuarios` y `api/perfil`)

Consulta de usuarios del centro y gestión del perfil personal de cada usuario.

### Usuarios (`api/usuarios`)

* **`GET /api/usuarios`**
  * **Qué hace:** Devuelve la lista de usuarios registrados.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con un array de usuarios (`idUsuario`, `nombre`, `apellidos`, `imagen`, etc.).
* **`GET /api/usuarios/prueba`**
  * **Qué hace:** Comprueba que el controlador está activo.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con `"El controlador de usuarios funciona"`.

### Perfil (`api/perfil`) **[Requiere sesión]**

* **`GET /api/perfil`**
  * **Qué hace:** Devuelve el perfil del usuario en sesión junto con el recuento de viajes completados (como total, como conductor y como pasajero).
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con un JSON que incluye `perfil`, `total`, `conductor` y `pasajero`.
* **`GET /api/perfil/{id}`**
  * **Qué hace:** Muestra el perfil público de un usuario respetando sus ajustes de visibilidad (o su perfil completo si `{id}` es el propio usuario en sesión).
  * **Recibe:** `id` en la ruta (`int`).
  * **Devuelve:** `200 OK` con los datos públicos permitidos (`idUsuario`, `nombre`, `apellidos`, `imagen`, `localidad`, `descripcion`, `preferencias`), o `404` si no existe.
* **`PUT /api/perfil`**
  * **Qué hace:** Guarda o actualiza los datos del perfil del usuario en sesión, incluyendo preferencias, avisos, visibilidad y foto de perfil (recortada a 256x256 en JPG base64; admite JPG o PNG de hasta 2 MB).
  * **Recibe:** Formulario (`multipart/form-data`) con:
    * `localidad` (texto opcional, máx. 80 caracteres)
    * `descripcion` (texto opcional, máx. 300 caracteres)
    * `preferencias` (entero obligatorio entre `0` y `63`; no permite activar a la vez conversar y viajar en silencio)
    * `avisos` (entero obligatorio entre `0` y `63`)
    * `visibilidad` (entero obligatorio entre `0` y `15`)
    * `foto` (archivo opcional, JPG/PNG hasta 2 MB)
    * `quitarFoto` (booleano opcional)
  * **Devuelve:** `200 OK` con el perfil actualizado, `400` si los datos o la imagen no son válidos, o `409` si hay conflicto al guardar.

---

## 3. Eventos (`api/eventos`)

Actividades y jornadas del centro sobre las que se organizan grupos o desplazamientos.

* **`GET /api/eventos`**
  * **Qué hace:** Devuelve todos los eventos disponibles.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con el array de eventos (`idEvento`, `nombreEvento`, `capacidadEvento`, `localizacionEvento`, `fechaEvento`, `organizadorEvento`, `costeEvento`, `grupoEvento`).
* **`POST /api/eventos`**
  * **Qué hace:** Crea un evento nuevo y le asigna automáticamente el siguiente ID correlativo (`ev-1`, `ev-2`, etc.).
  * **Recibe:** JSON del evento (`nombreEvento`, `capacidadEvento`, `localizacionEvento`, `fechaEvento`, `organizadorEvento`, `costeEvento`, `grupoEvento`).
  * **Devuelve:** `200 OK` con el evento creado y su `idEvento` asignado.
* **`DELETE /api/eventos/{idEvento}`**
  * **Qué hace:** Elimina un evento por su identificador.
  * **Recibe:** `idEvento` en la ruta (`string`, por ejemplo `ev-1`).
  * **Devuelve:** `200 OK` si se elimina, o `404` si el evento no existe.
* **`GET /api/eventos/prueba`**
  * **Qué hace:** Comprueba que el controlador responde.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con `"El controlador de eventos funciona"`.

---

## 4. Grupos (`api/grupos`)

Creación de grupos en eventos que admiten esta modalidad, solicitudes de unión y gestión de miembros.

* **`GET /api/grupos`**
  * **Qué hace:** Devuelve todos los grupos de todos los eventos con sus datos de evento, creador, integrantes aceptados, plazas libres y solicitudes pendientes.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con el listado de grupos.
* **`GET /api/grupos/evento/{idEvento}`**
  * **Qué hace:** Devuelve los grupos pertenecientes a un evento concreto.
  * **Recibe:** `idEvento` en la ruta (`string`).
  * **Devuelve:** `200 OK` con el array de grupos del evento, o `404` `{ "mensaje": "El evento '...' no existe." }`.
* **`GET /api/grupos/{idGrupo}`**
  * **Qué hace:** Devuelve el detalle de un grupo concreto.
  * **Recibe:** `idGrupo` en la ruta (`int`).
  * **Devuelve:** `200 OK` con el grupo, o `404` `{ "mensaje": "El grupo con id ... no existe." }`.
* **`POST /api/grupos`**
  * **Qué hace:** Crea un grupo (mínimo 2 plazas) en un evento que permita grupos. El usuario creador queda registrado como miembro `ACEPTADO`.
  * **Recibe:** JSON (`idEvento`, `nombreGrupo`, `tamanoGrupo`, `idUsuario`).
  * **Devuelve:** `201 Created` con el grupo creado, o `400` con `{ "mensaje": "..." }` si no se cumplen las validaciones.
* **`POST /api/grupos/{idGrupo}/unirse`**
  * **Qué hace:** Registra una solicitud `PENDIENTE` para entrar en el grupo.
  * **Recibe:** `idGrupo` en la ruta (`int`) y JSON `{ "idUsuario": 123 }`.
  * **Devuelve:** `200 OK` con `{ "mensaje": "Solicitud enviada al creador del grupo." }`, `404` si el grupo no existe, o `400` si ya eres miembro/creador, tienes solicitud pendiente o el grupo está lleno.
* **`PUT /api/grupos/{idGrupo}/solicitudes/{idUsuario}/responder`**
  * **Qué hace:** Permite al creador del grupo aceptar o rechazar la solicitud pendiente de un usuario.
  * **Recibe:** `idGrupo` (`int`) y `idUsuario` (`int`) en la ruta, más JSON `{ "accion": "aceptar" | "rechazar", "idUsuarioCreador": 123 }`.
  * **Devuelve:** `200 OK` con `{ "mensaje": "..." }`, `403` si quien responde no es el creador, `404` si no existe el grupo o `400` si no hay solicitud pendiente, la acción no es válida o el grupo está lleno.
* **`DELETE /api/grupos/{idGrupo}/abandonar/{idUsuario}`**
  * **Qué hace:** Da de baja a un miembro aceptado del grupo. Si quien abandona es el creador, se borran todos los miembros y el grupo completo.
  * **Recibe:** `idGrupo` (`int`) y `idUsuario` (`int`) en la ruta.
  * **Devuelve:** `200 OK` con `{ "mensaje": "..." }`, `404` si el grupo no existe o `400` si el usuario no es miembro aceptado.

---

## 5. Coches (`api/coches`)

Registro y consulta de coches asociados a los usuarios para publicar viajes.

* **`GET /api/coches`**
  * **Qué hace:** Devuelve todos los coches registrados.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con el array de coches (`idCoche`, `idUsuario`, `capacidad`).
* **`GET /api/coches/usuario/{idUsuario}`**
  * **Qué hace:** Devuelve los coches de un usuario concreto.
  * **Recibe:** `idUsuario` en la ruta (`int`).
  * **Devuelve:** `200 OK` con los coches del usuario.
* **`POST /api/coches`**
  * **Qué hace:** Registra un coche con capacidad entre 2 y 4 plazas. Si el usuario ya tiene un coche con esa misma capacidad, devuelve el que ya existía sin duplicarlo.
  * **Recibe:** JSON (`idUsuario`, `capacidad`).
  * **Devuelve:** `200 OK` con el coche existente o recién creado, o `400` si el usuario no existe o la capacidad está fuera del rango 2-4.

---

## 6. Viajes (`api/viajes`)

Búsqueda, consulta, publicación de trayectos y consulta de pasajeros confirmados.

* **`GET /api/viajes`**
  * **Qué hace:** Devuelve todos los viajes ordenados por fecha y hora de salida, con datos del conductor, capacidad, pasajeros confirmados y plazas disponibles.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con el array de viajes.
* **`GET /api/viajes/{id}`**
  * **Qué hace:** Devuelve el detalle de un viaje concreto.
  * **Recibe:** `id` en la ruta (`int`).
  * **Devuelve:** `200 OK` con el viaje, o `404` `"El viaje no existe"`.
* **`GET /api/viajes/buscar`**
  * **Qué hace:** Filtra viajes por origen, destino y/o fecha (todos los parámetros son opcionales).
  * **Recibe:** Query params opcionales: `inicio` (`string`), `destino` (`string`), `fecha` (`DateTime`).
  * **Devuelve:** `200 OK` con los viajes que coinciden con el filtro.
* **`GET /api/viajes/usuario/{idUsuario}`** **[Requiere sesión]**
  * **Qué hace:** Devuelve los viajes publicados por el usuario indicado (solo permitido para el propio usuario).
  * **Recibe:** `idUsuario` en la ruta (`int`).
  * **Devuelve:** `200 OK` con sus viajes, o `403` si no coincide con el usuario autenticado.
* **`GET /api/viajes/reservas/{idUsuario}`** **[Requiere sesión]**
  * **Qué hace:** Devuelve los viajes donde el usuario tiene reserva confirmada (`ACEPTADA`) y, si se indica `incluirPendientes=true`, también aquellos con solicitud, invitación o propuesta alternativa pendiente (`estadoReserva`).
  * **Recibe:** `idUsuario` en la ruta (`int`) y query param opcional `incluirPendientes` (`bool`, por defecto `false`).
  * **Devuelve:** `200 OK` con el listado de viajes y su `estadoReserva`, o `403` si no coincide con la sesión.
* **`POST /api/viajes`** **[Requiere sesión]**
  * **Qué hace:** Crea un viaje nuevo (`IDA` o `VUELTA`) con fecha y hora futuras. Si se pasa `plazas` (entre 2 y 4), busca o crea un coche con esa capacidad para el usuario; si no, comprueba que el `idCoche` indicado exista, pertenezca al usuario y tenga entre 2 y 4 plazas.
  * **Recibe:** Query params `idUsuario` (`int`) y opcional `plazas` (`int?`), más JSON del viaje (`idCoche`, `inicio`, `destino`, `fechaViaje`, `horaSalida`, `tipoViaje`, `observacionesViaje`).
  * **Devuelve:** `200 OK` con el viaje creado, `403` si `idUsuario` no coincide con la sesión, o `400` si algún dato no es válido.
* **`GET /api/viajes/{idViaje}/pasajeros`** **[Requiere sesión]**
  * **Qué hace:** Devuelve los pasajeros confirmados del viaje (el conductor ve todos; un pasajero solo se ve a sí mismo).
  * **Recibe:** `idViaje` en la ruta (`int`).
  * **Devuelve:** `200 OK` con el array de pasajeros (`idPasajero`, `idUsuario`, `idViaje`, `nombre`, `imagen`), o `404` si el viaje no existe.
* **`GET /api/viajes/prueba`**
  * **Qué hace:** Comprueba que el controlador responde.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con `"El controlador de viajes funciona"`.

---

## 7. Solicitudes y Reservas (`api/solicitudes`) **[Requiere sesión]**

Gestión de plazas, puntos de recogida, invitaciones, aprobaciones, cancelaciones y cancelación del viaje.

* **`GET /api/solicitudes/{idSolicitud}/punto`**
  * **Qué hace:** Devuelve el punto de recogida de una solicitud activa si el usuario es el pasajero o el conductor del viaje.
  * **Recibe:** `idSolicitud` en la ruta (`int`).
  * **Devuelve:** `200 OK` con el punto de recogida (`latitud`, `longitud`, `puntoEncuentro`, `horaRecogida`, `observacionesRecogida`, `propuestoPor`), o `404` si no existe o no tienes acceso.
* **`GET /api/solicitudes/viaje/{idViaje}`**
  * **Qué hace:** Lista las solicitudes activas del viaje (el conductor ve todas; cada pasajero ve solo las suyas), indicando si falta indicar recogida (`faltaRecogida`) y la fecha de vencimiento del turno (`venceUtc`).
  * **Recibe:** `idViaje` en la ruta (`int`) y query param opcional `soloConfirmadas` (`bool`, por defecto `false`).
  * **Devuelve:** `200 OK` con el listado de solicitudes, o `404` si no existe el viaje o su coche.
* **`POST /api/solicitudes/solicitar`**
  * **Qué hace:** Envía una solicitud de plaza para el usuario en sesión con su punto de recogida y mensaje, y avisa al conductor.
  * **Recibe:** Query param `idViaje` (`int`) y JSON (`latitud`, `longitud`, `puntoEncuentro`, `horaRecogida`, `observacionesRecogida`, `mensaje`).
  * **Devuelve:** `200 OK` con la solicitud creada, o `400`/`404`/`409` según el estado del viaje o la reserva.
* **`POST /api/solicitudes/invitar`**
  * **Qué hace:** El conductor invita a un usuario al viaje y le envía un aviso.
  * **Recibe:** Query params `idViaje` (`int`) y `idInvitado` (`int`).
  * **Devuelve:** `200 OK` con la invitación creada, o `400`/`403`/`404`/`409` si no procede.
* **`PUT /api/solicitudes/viaje/{idViaje}/recogida/{idSolicitud}`**
  * **Qué hace:** Permite al usuario que entró desde lista de espera indicar su punto de recogida antes de que venza el plazo.
  * **Recibe:** `idViaje` (`int`) y `idSolicitud` (`int`) en la ruta, más JSON (`latitud`, `longitud`, `puntoEncuentro`, `horaRecogida`, `observacionesRecogida`, `mensaje`).
  * **Devuelve:** `204 No Content`, `404` si no existe, o `409` si ya no admite punto de recogida o ha vencido el turno.
* **`PUT /api/solicitudes/{idSolicitud}/alternativa`**
  * **Qué hace:** El conductor propone un punto de recogida alternativo para una solicitud pendiente y notifica al pasajero.
  * **Recibe:** `idSolicitud` en la ruta (`int`) y JSON (`latitud`, `longitud`, `puntoEncuentro`, `horaRecogida`, `observacionesRecogida`).
  * **Devuelve:** `200 OK` con el punto actualizado, `403` si no eres el conductor, `404` si no existe el viaje, o `400`/`409` si no es posible proponer.
* **`PUT /api/solicitudes/aprobar/{idViaje}`**
  * **Qué hace:** El conductor aprueba la solicitud de un pasajero y confirma su plaza.
  * **Recibe:** `idViaje` en la ruta (`int`) y query params `idPasajero` (`int`), `idSolicitud` (`int`).
  * **Devuelve:** `200 OK` con `{ "mensaje": "Reserva confirmada correctamente" }`, o `400`/`403`/`404`/`409` según corresponda.
* **`PUT /api/solicitudes/aceptar/{idViaje}`**
  * **Qué hace:** El usuario invitado acepta una invitación pendiente y confirma su plaza.
  * **Recibe:** `idViaje` en la ruta (`int`) y query param opcional `idSolicitud` (`int?`).
  * **Devuelve:** `200 OK` con `{ "mensaje": "Reserva confirmada correctamente" }`, o `400`/`403`/`404`/`409` según corresponda.
* **`PUT /api/solicitudes/aceptar-alternativa/{idViaje}`**
  * **Qué hace:** El pasajero acepta la propuesta alternativa de recogida hecha por el conductor y confirma su reserva.
  * **Recibe:** `idViaje` en la ruta (`int`) y query param `idSolicitud` (`int`).
  * **Devuelve:** `200 OK` con `{ "mensaje": "Reserva confirmada correctamente" }`, o `400`/`404`/`409` según corresponda.
* **`PUT /api/solicitudes/cancelar/{idViaje}`**
  * **Qué hace:** Cancela una reserva confirmada o retira/rechaza una solicitud o invitación pendiente. Si queda hueco y el viaje no ha pasado, gestiona la oferta o promoción desde la lista de espera.
  * **Recibe:** `idViaje` en la ruta (`int`) y query params `idPasajero` (`int`), opcional `idSolicitud` (`int?`), opcional `soloPendiente` (`bool`, por defecto `false`).
  * **Devuelve:** `200 OK` con `{ "mensaje": "Cancelación realizada correctamente" }`, `403` si no tienes permiso, `404` si no hay reserva/solicitud activa, o `409` si el estado cambió.
* **`POST /api/solicitudes/viaje/{idViaje}/espera`**
  * **Qué hace:** Apunta (o reactiva) al usuario en sesión en la lista de espera de un viaje sin plazas libres.
  * **Recibe:** `idViaje` en la ruta (`int`).
  * **Devuelve:** `204 No Content`, `403` si eres el conductor, `404` si el viaje no existe, o `409` si ya no admite lista de espera.
* **`PUT /api/solicitudes/viaje/{idViaje}/cancelar`**
  * **Qué hace:** El conductor cancela el viaje completo, anula reservas, solicitudes y lista de espera, y avisa a los usuarios implicados.
  * **Recibe:** `idViaje` en la ruta (`int`).
  * **Devuelve:** `204 No Content`, `403` si no eres el conductor, `404` si no existe el viaje, o `409` si el viaje ya está cerrado.

---

## 8. Lista de Espera (`api/listaespera`) **[Requiere sesión]**

Consulta, alta y baja de usuarios en la cola de espera de un viaje.

* **`GET /api/listaespera/viaje/{idViaje}`**
  * **Qué hace:** Devuelve las entradas `EN_ESPERA` del viaje ordenadas por fecha de alta (el conductor ve toda la lista; un alumno solo ve la suya).
  * **Recibe:** `idViaje` en la ruta (`int`).
  * **Devuelve:** `200 OK` con el array (`idListaEspera`, `idUsuario`, `idViaje`, `nombre`, `imagen`, `fechaAlta`, `estado`), o `404` si el viaje no existe.
* **`DELETE /api/listaespera/viaje/{idViaje}/usuario/{idUsuario}`**
  * **Qué hace:** Marca como `CANCELADA` la entrada en espera de un usuario (solo el conductor del viaje).
  * **Recibe:** `idViaje` (`int`) y `idUsuario` (`int`) en la ruta, más query param `idConductor` (`int`).
  * **Devuelve:** `200 OK` con `{ "mensaje": "Usuario eliminado de la lista de espera" }`, `403` si no es el conductor, o `404` si no existe el viaje, el coche o la entrada en espera.
* **`POST /api/listaespera/alta`**
  * **Qué hace:** Apunta al usuario autenticado en la lista de espera de un viaje completo y aún no pasado.
  * **Recibe:** Query params `idViaje` (`int`) y `idUsuario` (`int`).
  * **Devuelve:** `200 OK` con la entrada creada o reactivada (`idListaEspera`, `idViaje`, `idUsuario`, `fechaAlta`, `estado`), `403` si `idUsuario` no coincide con la sesión, `400`/`404` si hay error de datos, o `409` si aún hay plazas o ya tiene reserva/solicitud/espera activa.

---

## 9. Notificaciones (`api/notificaciones`) **[Requiere sesión]**

Avisos internos del usuario y gestión de suscripciones Web Push.

* **`GET /api/notificaciones`**
  * **Qué hace:** Devuelve hasta 100 notificaciones del usuario (excluyendo las de tipo `MENSAJE`), el total de pendientes sin leer y la clave pública VAPID.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con `{ items, pendientes, clave }`.
* **`PUT /api/notificaciones/leidas/{id?}`**
  * **Qué hace:** Marca como leídas las notificaciones no leídas (una concreta si se pasa `id`, o todas las del usuario si se omite).
  * **Recibe:** `id` opcional en la ruta (`int?`).
  * **Devuelve:** `204 No Content`.
* **`DELETE /api/notificaciones/{id}`**
  * **Qué hace:** Elimina una notificación del usuario.
  * **Recibe:** `id` en la ruta (`int`).
  * **Devuelve:** `204 No Content`.
* **`POST /api/notificaciones/push`**
  * **Qué hace:** Registra o reactiva la suscripción Web Push del usuario tras validar el endpoint y las claves `p256dh` y `auth`.
  * **Recibe:** JSON `{ "endpoint": "...", "p256dh": "...", "auth": "..." }`.
  * **Devuelve:** `204 No Content`, `400` si los datos o claves no son válidos, o `409` si existe conflicto con otro usuario o claves distintas.
* **`POST /api/notificaciones/push/baja`**
  * **Qué hace:** Elimina la suscripción Web Push del usuario para ese endpoint y clave `auth`.
  * **Recibe:** JSON `{ "endpoint": "...", "p256dh": "...", "auth": "..." }`.
  * **Devuelve:** `204 No Content`.

---

## 10. Direcciones (`api/direcciones`) **[Requiere sesión]**

Geocodificación inversa para convertir coordenadas en una dirección legible en español (con caché en memoria de 6 horas).

* **`POST /api/direcciones/inversa`**
  * **Qué hace:** Consulta el servicio de mapas configurado (Nominatim por defecto) para obtener una dirección limpia a partir de latitud y longitud.
  * **Recibe:** JSON con `latitud` y `longitud` (`PuntoRecogidaDto`).
  * **Devuelve:** `200 OK` con `{ "direccion": "..." }`, `429` si se satura el turno de espera, o `503` si falla la petición externa.
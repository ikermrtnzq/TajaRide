# Documentación de la API - TajaRide

Esta documentación detalla los **33 endpoints** repartidos en los **8 controladores** del backend de **TajaRide** (`TajaRide.Api`).

---

## Convenciones Generales

* **Prefijo base de rutas:** Todos los controladores utilizan `[ApiController]` y `[Route("api/[controller]")]` (en minúsculas por convención de ASP.NET Core: `api/coches`, `api/conexion`, `api/eventos`, `api/grupos`, `api/listaespera`, `api/solicitudes`, `api/usuarios`, `api/viajes`).
* **Parámetros:** Salvo que se indique explícitamente `[FromQuery]` o `[FromBody]`, los parámetros escalares en acciones ASP.NET Core se reciben por *query string* o ruta según corresponda, y los objetos complejos desde el *body* JSON.

---

## 1. Coches (`api/coches`)

### `GET /api/coches`
Devuelve todos los coches ordenados por `IdCoche` (sin seguimiento de cambios).

* **Parámetros:** Ninguno.
* **Respuestas:**
  * `200 OK`: Lista de objetos `CocheTajamar`.

### `GET /api/coches/usuario/{idUsuario}`
Devuelve todos los coches pertenecientes a un usuario concreto, ordenados por `IdCoche`.

* **Parámetros de ruta:**
  * `idUsuario` (`int`): ID del usuario.
* **Respuestas:**
  * `200 OK`: Lista de objetos `CocheTajamar` del usuario.

### `POST /api/coches`
Crea un coche para un usuario o devuelve uno existente si el usuario ya tiene un coche con esa misma capacidad.

* **Body (`CocheTajamar`):** Objeto coche con `IdUsuario` y `Capacidad`.
* **Validaciones y lógica:**
  * `IdUsuario` debe ser `> 0` y existir en `_context.Usuarios`.
  * `Capacidad` debe ser un entero parseable entre `2` y `4` (se normaliza a string).
  * Abre una transacción `Serializable`. Si ya existe un coche del mismo `IdUsuario` con esa `Capacidad`, hace `Commit` y devuelve ese coche existente.
  * Si no existe, fuerza `IdCoche = 0`, guarda el nuevo coche, hace `Commit` y lo devuelve.
* **Respuestas:**
  * `200 OK`: Objeto `CocheTajamar` (existente o recién creado).
  * `400 Bad Request`: Usuario no válido, usuario inexistente o capacidad fuera del rango `2–4`.

---

## 2. Conexión (`api/conexion`)

### `GET /api/conexion`
Comprueba si la aplicación puede conectarse a la base de datos configurada.

* **Parámetros:** Ninguno.
* **Respuestas:**
  * `200 OK`: `"Conexión con SQL DEVELOPER correcta"`.
  * `500 Internal Server Error`: `"No se ha podido conectar con la base de datos"` o el mensaje de excepción (`ex.Message`).

---

## 3. Eventos (`api/eventos`)

### `GET /api/eventos`
Obtiene la lista completa de eventos.

* **Parámetros:** Ninguno.
* **Respuestas:**
  * `200 OK`: Lista de `EventoTajamar`.

### `POST /api/eventos`
Crea un nuevo evento generando automáticamente un ID correlativo con formato `"ev-<N>"`.

* **Body (`EventoTajamar`):** Datos del evento.
* **Lógica:** Consulta los `IdEvento` existentes, extrae el número a partir del índice `3` (`id.Substring(3)`), toma el máximo (o `0` si está vacío) y asigna `"ev-" + (ultimoId + 1)`.
* **Respuestas:**
  * `200 OK`: Objeto `EventoTajamar` creado con su `IdEvento` asignado.

### `DELETE /api/eventos/{idEvento}`
Elimina un evento por su identificador.

* **Parámetros de ruta:**
  * `idEvento` (`string`): ID del evento (ej. `"ev-1"`).
* **Respuestas:**
  * `200 OK`: Evento eliminado.
  * `404 Not Found`: No existe un evento con ese `IdEvento`.

### `GET /api/eventos/prueba`
Endpoint de prueba para verificar que el controlador responde.

* **Parámetros:** Ninguno.
* **Respuestas:**
  * `200 OK`: `"El controlador de eventos funciona"`.

---

## 4. Grupos (`api/grupos`)

### `GET /api/grupos`
Devuelve todos los grupos de todos los eventos enriquecidos con información del evento, creador, integrantes aceptados, plazas libres y solicitudes pendientes (`GrupoConIntegrantesDto`).

* **Parámetros:** Ninguno.
* **Respuestas:**
  * `200 OK`: Lista de `GrupoConIntegrantesDto`.

### `GET /api/grupos/evento/{idEvento}`
Devuelve todos los grupos asociados a un evento concreto.

* **Parámetros de ruta:**
  * `idEvento` (`string`): ID del evento.
* **Respuestas:**
  * `200 OK`: Lista de `GrupoConIntegrantesDto` del evento.
  * `404 Not Found`: `{ mensaje: "El evento '{idEvento}' no existe." }`.

### `GET /api/grupos/{idGrupo}`
Devuelve el detalle de un grupo concreto.

* **Parámetros de ruta:**
  * `idGrupo` (`int`): ID del grupo.
* **Respuestas:**
  * `200 OK`: Objeto `GrupoConIntegrantesDto`.
  * `404 Not Found`: `{ mensaje: "El grupo con id {idGrupo} no existe." }`.

### `POST /api/grupos`
Crea un nuevo grupo y registra al usuario creador como miembro con estado `"ACEPTADO"`.

* **Body (`CrearGrupoDto`):** `IdEvento`, `NombreGrupo`, `TamanoGrupo`, `IdUsuario`.
* **Validaciones:**
  * El evento debe existir y tener `GrupoEvento == true`.
  * `TamanoGrupo` debe ser al menos `2`.
  * El usuario creador (`IdUsuario`) debe existir.
* **Respuestas:**
  * `201 Created` (`CreatedAtAction` hacia `GetGrupoPorId`): Objeto `GrupoConIntegrantesDto` creado.
  * `400 Bad Request`: Evento inexistente, evento que no admite grupos, tamaño menor a 2 o usuario inexistente.

### `POST /api/grupos/{idGrupo}/unirse`
Registra una solicitud con estado `"PENDIENTE"` para que un usuario se una al grupo.

* **Parámetros de ruta:**
  * `idGrupo` (`int`): ID del grupo.
* **Body (`[FromBody] UnirseGrupoDto`):** `IdUsuario`.
* **Validaciones:**
  * El grupo y el usuario deben existir.
  * El usuario no puede ser ya el creador del grupo.
  * No puede tener ya una solicitud `"PENDIENTE"` ni ser ya miembro `"ACEPTADO"` en ese grupo.
  * El número de miembros `"ACEPTADO"` debe ser menor que `TamanoGrupo`.
* **Respuestas:**
  * `200 OK`: `{ mensaje: "Solicitud enviada al creador del grupo." }`.
  * `400 Bad Request`: Usuario inexistente, es el creador, ya tiene solicitud pendiente, ya es miembro o el grupo está lleno.
  * `404 Not Found`: El grupo no existe.

### `PUT /api/grupos/{idGrupo}/solicitudes/{idUsuario}/responder`
Permite al creador del grupo aceptar o rechazar una solicitud pendiente de un usuario.

* **Parámetros de ruta:**
  * `idGrupo` (`int`): ID del grupo.
  * `idUsuario` (`int`): ID del usuario solicitante.
* **Body (`[FromBody] ResponderSolicitudDto`):** `Accion` (`"aceptar"` o `"rechazar"`) e `IdUsuarioCreador`.
* **Lógica:**
  * Verifica que exista el grupo y que `grupo.IdUsuario == dto.IdUsuarioCreador`.
  * Busca la solicitud en estado `"PENDIENTE"` para ese grupo y usuario.
  * Si `Accion == "aceptar"`: comprueba que haya plazas (`aceptados < TamanoGrupo`) y cambia el estado a `"ACEPTADO"`.
  * Si `Accion == "rechazar"`: elimina la solicitud de `_context.MiembrosGrupo`.
* **Respuestas:**
  * `200 OK`: Mensaje confirmando aceptación o rechazo.
  * `400 Bad Request`: No hay solicitud pendiente, el grupo está lleno al aceptar o acción inválida.
  * `403 Forbidden`: El `IdUsuarioCreador` no coincide con el creador del grupo.
  * `404 Not Found`: El grupo no existe.

### `DELETE /api/grupos/{idGrupo}/abandonar/{idUsuario}`
Permite a un miembro `"ACEPTADO"` abandonar el grupo. Si quien abandona es el creador, se eliminan todos los miembros del grupo y el propio grupo.

* **Parámetros de ruta:**
  * `idGrupo` (`int`): ID del grupo.
  * `idUsuario` (`int`): ID del usuario que abandona.
* **Respuestas:**
  * `200 OK`: Mensaje indicando si abandonó el grupo o si, al ser el creador, se eliminó el grupo junto con sus miembros.
  * `400 Bad Request`: El usuario no es miembro o su estado no es `"ACEPTADO"`.
  * `404 Not Found`: El grupo no existe.

---

## 5. Lista de Espera (`api/listaespera`)

### `GET /api/listaespera/viaje/{idViaje}`
Devuelve los usuarios actualmente `"EN_ESPERA"` en un viaje, ordenados por `FechaAlta` y `IdListaEspera`.

* **Parámetros de ruta:**
  * `idViaje` (`int`): ID del viaje.
* **Respuestas:**
  * `200 OK`: Lista de objetos con `IdListaEspera`, `IdUsuario`, `IdViaje`, `Nombre` (nombre + apellidos), `Imagen`, `FechaAlta` y `Estado`.
  * `404 Not Found`: `"El viaje no existe"`.

### `DELETE /api/listaespera/viaje/{idViaje}/usuario/{idUsuario}`
Marca como `"CANCELADA"` la entrada `"EN_ESPERA"` de un usuario en un viaje.

* **Parámetros de ruta:**
  * `idViaje` (`int`): ID del viaje.
  * `idUsuario` (`int`): ID del usuario a quitar de la lista de espera.
* **Otros parámetros:**
  * `idConductor` (`int`): ID del conductor/dueño del viaje.
* **Lógica:** Inicia transacción, bloquea el viaje (`UPDLOCK, HOLDLOCK`), valida que exista viaje y coche y que `coche.IdUsuario == idConductor`, pasa la entrada `"EN_ESPERA"` a `"CANCELADA"` y hace `Commit`.
* **Respuestas:**
  * `200 OK`: `{ mensaje: "Usuario eliminado de la lista de espera" }`.
  * `403 Forbidden`: `"Solo el dueño del viaje puede modificar la lista de espera"`.
  * `404 Not Found`: Viaje, coche o entrada en lista de espera no encontrados.

### `POST /api/listaespera/alta`
Da de alta a un usuario en la lista de espera de un viaje cuando este no tiene plazas disponibles.

* **Parámetros:**
  * `idViaje` (`int`): ID del viaje.
  * `idUsuario` (`int`): ID del usuario que solicita entrar en lista de espera.
* **Validaciones y lógica:**
  * Bloquea el viaje (`UPDLOCK, HOLDLOCK`) dentro de una transacción.
  * Comprueba que el viaje exista, no haya salido (`ViajePasado`), el coche exista, `idUsuario` no sea el conductor y el usuario exista.
  * Valida capacidad del coche (`2` a `5`) y calcula `plazasLibres = Math.Max(0, capacidad - 1 - pasajeros)`. Si `plazasLibres > 0`, devuelve `409 Conflict`.
  * Comprueba que el usuario no sea ya pasajero, no tenga solicitud/invitación activa (`EstadoSolicitud != "CANCELADA"`) y no tenga ya una entrada previa en lista de espera.
  * Crea `ListaEsperaTajamar`, guarda y confirma la transacción.
* **Respuestas:**
  * `200 OK`: Objeto `ListaEsperaTajamar` creado.
  * `400 Bad Request`: Viaje ya salido, el usuario es el conductor, usuario inexistente o capacidad del coche no válida.
  * `404 Not Found`: Viaje o coche inexistentes.
  * `409 Conflict`: Quedan plazas libres, ya tiene reserva, ya existe solicitud/invitación activa o ya estuvo en lista de espera.

---

## 6. Solicitudes (`api/solicitudes`)

### `GET /api/solicitudes/viaje/{idViaje}`
Lista las solicitudes de un viaje. Si `idUsuario` es el conductor del coche del viaje, ve todas las solicitudes del viaje; si no, solo las suyas.

* **Parámetros de ruta:**
  * `idViaje` (`int`): ID del viaje.
* **Otros parámetros:**
  * `idUsuario` (`int`): ID del usuario que consulta.
* **Respuestas:**
  * `200 OK`: Lista de solicitudes con `IdSolicitud`, `IdUsuario`, `IdViaje`, `Nombre`, `Imagen`, `EstadoSolicitud`, `TipoSolicitud` y `MensajeSolicitud`.
  * `404 Not Found`: Viaje o coche inexistentes.

### `POST /api/solicitudes/solicitar`
Crea una solicitud de plaza (`TipoSolicitud = "SOLICITUD"`, `EstadoSolicitud = "PENDIENTE"`) iniciada por un pasajero.

* **Parámetros:**
  * `idViaje` (`int`)
  * `idUsuario` (`int`)
  * `mensaje` (`string?`, opcional, máx. 255 caracteres).
* **Validaciones:** Bloquea el viaje, comprueba que no haya salido, que exista coche y usuario, que el usuario no sea el conductor, que queden plazas libres (`PlazasLibres(viaje) > 0`), que no sea ya pasajero y que no tenga solicitud/invitación activa (`!= "CANCELADA"`).
* **Respuestas:**
  * `200 OK`: Objeto `SolicitudTajamar` creado.
  * `400 / 404 / 409`: Según la validación que falle.

### `POST /api/solicitudes/invitar`
Crea una invitación de plaza (`TipoSolicitud = "INVITACION"`, `EstadoSolicitud = "PENDIENTE"`) enviada por el conductor a un usuario.

* **Parámetros:**
  * `idViaje` (`int`)
  * `idConductor` (`int`)
  * `idInvitado` (`int`)
* **Validaciones:** Mismas reglas base que `solicitar`, exigiendo además que `coche.IdUsuario == idConductor` (si no, `403 Forbidden`).
* **Respuestas:**
  * `200 OK`: Objeto `SolicitudTajamar` creado.
  * `400 / 403 / 404 / 409`: Según corresponda.

### `PUT /api/solicitudes/aprobar/{idViaje}`
El conductor aprueba una solicitud `"PENDIENTE"` de tipo `"SOLICITUD"`, creando el registro en `_context.Pasajeros` y marcando la solicitud como `"ACEPTADA"`.

* **Parámetros de ruta:**
  * `idViaje` (`int`)
* **Otros parámetros:**
  * `idConductor` (`int`)
  * `idPasajero` (`int`)
* **Respuestas:**
  * `200 OK`: `{ mensaje: "Reserva confirmada correctamente" }`.
  * `400 / 403 / 404 / 409`: Según validaciones de conductor, existencia de solicitud pendiente, reserva previa o plazas libres.

### `PUT /api/solicitudes/aceptar/{idViaje}`
El usuario invitado acepta una invitación `"PENDIENTE"` de tipo `"INVITACION"`, creando el registro en `_context.Pasajeros` y marcando la solicitud como `"ACEPTADA"`.

* **Parámetros de ruta:**
  * `idViaje` (`int`)
* **Otros parámetros:**
  * `idUsuario` (`int`)
* **Respuestas:**
  * `200 OK`: `{ mensaje: "Reserva confirmada correctamente" }`.
  * `400 / 403 / 404 / 409`: Según corresponda.

### `PUT /api/solicitudes/cancelar/{idViaje}`
Cancela reservas o solicitudes/invitaciones activas (`EstadoSolicitud != "CANCELADA"`) de un pasajero en un viaje y, si el viaje no ha pasado y quedan plazas disponibles descontando solicitudes pendientes, promueve automáticamente a usuarios `"EN_ESPERA"` (creándoles una solicitud `"PENDIENTE"` y pasando su lista de espera a `"ASIGNADA"`).

* **Parámetros de ruta:**
  * `idViaje` (`int`)
* **Otros parámetros:**
  * `idUsuario` (`int`): Quien solicita la cancelación (debe ser el propio `idPasajero` o el conductor del coche).
  * `idPasajero` (`int`): Usuario cuya reserva/solicitud se cancela.
* **Respuestas:**
  * `200 OK`: `{ mensaje: "Cancelación realizada correctamente" }`.
  * `403 Forbidden`: `"No puedes cancelar esta reserva"`.
  * `404 Not Found`: Viaje o coche inexistentes, o no existe reserva/solicitud activa.

---

## 7. Usuarios (`api/usuarios`)

### `GET /api/usuarios`
Devuelve todos los usuarios registrados.

* **Parámetros:** Ninguno.
* **Respuestas:**
  * `200 OK`: Lista de `UsuarioTajamar`.

### `GET /api/usuarios/prueba`
Endpoint de prueba del controlador de usuarios.

* **Parámetros:** Ninguno.
* **Respuestas:**
  * `200 OK`: `"El controlador de usuarios funciona"`.

---

## 8. Viajes (`api/viajes`)

### `GET /api/viajes`
Devuelve todos los viajes transformados a `ViajeDetalle` (incluyendo datos de conductor, capacidad, pasajeros confirmados y plazas disponibles), ordenados por `FechaViaje` y `HoraSalida`.

* **Parámetros:** Ninguno.
* **Respuestas:**
  * `200 OK`: Lista de `ViajeDetalle`.

### `GET /api/viajes/{id:int}`
Devuelve el detalle (`ViajeDetalle`) de un viaje por su ID.

* **Parámetros de ruta:**
  * `id` (`int`): ID del viaje.
* **Respuestas:**
  * `200 OK`: Objeto `ViajeDetalle`.
  * `404 Not Found`: `"El viaje no existe"`.

### `GET /api/viajes/buscar`
Busca viajes filtrando opcionalmente por origen, destino y/o fecha.

* **Parámetros (query):**
  * `inicio` (`string?`): Coincidencia parcial (`Contains`) en `Inicio`.
  * `destino` (`string?`): Coincidencia parcial (`Contains`) en `Destino`.
  * `fecha` (`DateTime?`): Filtra por día (`FechaViaje.Value.Date == fecha.Value.Date`).
* **Respuestas:**
  * `200 OK`: Lista de `ViajeDetalle` que cumplen los filtros.

### `GET /api/viajes/usuario/{idUsuario}`
Devuelve los viajes en los que el usuario figura como dueño del coche (`coche.IdUsuario == idUsuario`).

* **Parámetros de ruta:**
  * `idUsuario` (`int`): ID del usuario/conductor.
* **Respuestas:**
  * `200 OK`: Lista de `ViajeDetalle`.

### `GET /api/viajes/reservas/{idUsuario}`
Devuelve los viajes en los que el usuario figura registrado en `_context.Pasajeros`.

* **Parámetros de ruta:**
  * `idUsuario` (`int`): ID del usuario/pasajero.
* **Respuestas:**
  * `200 OK`: Lista de `ViajeDetalle`.

### `POST /api/viajes`
Crea un nuevo viaje validando usuario, rutas, fecha/hora futura, tipo de viaje y coche/plazas.

* **Body (`ViajeTajamar`):** Datos del viaje (`Inicio`, `Destino`, `FechaViaje`, `HoraSalida`, `TipoViaje`, `IdCoche`, `ObservacionesViaje`, etc.).
* **Parámetros de query:**
  * `[FromQuery] int idUsuario` (obligatorio, `> 0` y existente).
  * `[FromQuery] int? plazas` (opcional, entre `2` y `4`).
* **Lógica:**
  * Valida que `Inicio` y `Destino` no estén vacíos y sean distintos; que `FechaViaje` y `HoraSalida` existan, `HoraSalida` esté en `[00:00, 24:00)` y la fecha/hora de salida sea futura (`> DateTime.Now`); que `TipoViaje` sea `"IDA"` o `"VUELTA"`.
  * En transacción `Serializable`:
    * Si se indica `plazas` (`2–4`): busca un coche del `idUsuario` con esa `Capacidad`; si no existe, lo crea y asigna su `IdCoche` al viaje.
    * Si no se indica `plazas`: verifica que `viaje.IdCoche` exista, pertenezca a `idUsuario` y tenga capacidad válida (`2–4`).
  * Normaliza `IdViaje = 0`, `FechaViaje = FechaViaje.Value.Date` y recorta `ObservacionesViaje`, guarda y confirma.
* **Respuestas:**
  * `200 OK`: Objeto `ViajeTajamar` creado.
  * `400 Bad Request`: Cualquiera de las validaciones de usuario, origen/destino, fecha/hora, tipo de viaje, plazas o coche.

### `GET /api/viajes/{idViaje:int}/pasajeros`
Devuelve la lista de pasajeros confirmados de un viaje junto con su nombre completo e imagen.

* **Parámetros de ruta:**
  * `idViaje` (`int`): ID del viaje.
* **Respuestas:**
  * `200 OK`: Lista de objetos con `IdPasajero`, `IdUsuario`, `IdViaje`, `Nombre` e `Imagen`.
  * `404 Not Found`: `"El viaje no existe"`.

### `GET /api/viajes/prueba`
Endpoint de prueba del controlador de viajes.

* **Parámetros:** Ninguno.
* **Respuestas:**
  * `200 OK`: `"El controlador de viajes funciona"`.
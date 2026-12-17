# Guía de Endpoints de TajaRide

Referencia completa de los **50 endpoints** de la API de **TajaRide**, organizados siguiendo el flujo lógico de funcionamiento de la aplicación, incluyendo lo que **recibe** y lo que **devuelve** cada ruta según el esquema SQL y los controladores.

> **Notas generales:**
>
> * Todas las rutas empiezan por `/api/...`.
> * Los módulos o rutas marcados como **[Requiere sesión]** exigen que el usuario esté autenticado (token JWT). En la mayoría de ellos, el servidor obtiene directamente el ID del usuario a partir de su sesión.

---

## 1. Conexión (`api/conexion`)

Comprobación inicial del estado del servidor y de la base de datos antes de operar con la API.

* **`GET /api/conexion`**
  * **Qué hace:** Comprueba si el backend conecta correctamente con la base de datos.
  * **Devuelve:** `200 OK` con el texto `"Conexión con SQL DEVELOPER correcta"`, o `500` con el mensaje de error si falla.

---

## 2. Eventos (`api/eventos`)

Base sobre la que se organizan los desplazamientos y grupos de los alumnos del centro.

* **`GET /api/eventos`**
  * **Qué hace:** Devuelve todos los eventos disponibles.
  * **Devuelve (JSON Array):**
    ```json
    [
      {
        "idEvento": "ev-1",
        "nombreEvento": "Hackathon Tajamar Invierno",
        "capacidadEvento": "120",
        "localizacionEvento": "Aula Magna Tajamar",
        "fechaEvento": "2026-12-04T09:30:00",
        "organizadorEvento": "Tajamar Tech",
        "costeEvento": "Gratis",
        "grupoEvento": true
      }
    ]
    ```

* **`POST /api/eventos`**
  * **Qué hace:** Crea un evento nuevo y le asigna automáticamente un código correlativo tipo `ev-1`, `ev-2`, etc.
  * **Recibe (JSON):**
    ```json
    {
      "idEvento": "",
      "nombreEvento": "Hackathon Tajamar Invierno",
      "capacidadEvento": "120",
      "localizacionEvento": "Aula Magna Tajamar",
      "fechaEvento": "2026-12-04T09:30:00",
      "organizadorEvento": "Tajamar Tech",
      "costeEvento": "Gratis",
      "grupoEvento": true
    }
    ```
  * **Devuelve (JSON):** El mismo objeto creado con su `idEvento` asignado (`ev-N`).

* **`DELETE /api/eventos/{idEvento}`**
  * **Qué hace:** Elimina un evento por su ID (por ejemplo, `ev-1`).
  * **Devuelve:** `200 OK` vacío si se borra, o `404 Not Found` si no existe.

* **`GET /api/eventos/prueba`**
  * **Qué hace:** Ruta rápida de diagnóstico.
  * **Devuelve:** `200 OK` con `"El controlador de eventos funciona"`.

---

## 3. Grupos (`api/grupos`)

Organización de grupos entre alumnos dentro de los eventos que admiten esta modalidad (`grupoEvento: true`).

* **`GET /api/grupos`**
  * **Qué hace:** Lista todos los grupos de todos los eventos, incluyendo sus integrantes, plazas libres y solicitudes pendientes.
  * **Devuelve (JSON Array):** Lista de objetos `GrupoConIntegrantesDto`:
    ```json
    [
      {
        "idGrupo": 1,
        "idEvento": "ev-1",
        "nombreGrupo": "Los FullStack del Master",
        "tamanoGrupo": 4,
        "nombreEvento": "Hackathon Tajamar Invierno",
        "fechaEvento": "2026-12-04T09:30:00",
        "localizacionEvento": "Aula Magna Tajamar",
        "creador": {
          "idUsuario": 209,
          "nombre": "Alejandro",
          "apellidos": "Morena Rodríguez",
          "imagen": "https://..."
        },
        "integrantes": [
          {
            "idUsuario": 209,
            "nombre": "Alejandro",
            "apellidos": "Morena Rodríguez",
            "imagen": "https://..."
          }
        ],
        "plazasLibres": 3,
        "solicitudesPendientes": []
      }
    ]
    ```

* **`GET /api/grupos/evento/{idEvento}`**
  * **Qué hace:** Filtra y devuelve solo los grupos creados para un evento concreto.
  * **Devuelve:** `200 OK` con el mismo formato de array de grupos que `GET /api/grupos`, o `404` `{ "mensaje": "El evento '...' no existe." }`.

* **`GET /api/grupos/{idGrupo}`**
  * **Qué hace:** Muestra toda la información de un grupo específico.
  * **Devuelve:** `200 OK` con un único objeto `GrupoConIntegrantesDto`, o `404` `{ "mensaje": "El grupo con id X no existe." }`.

* **`POST /api/grupos`**
  * **Qué hace:** Crea un grupo nuevo para un evento que admita grupos (mínimo 2 plazas). El creador entra automáticamente como miembro `ACEPTADO`.
  * **Recibe (JSON - `CrearGrupoDto`):**
    ```json
    {
      "idEvento": "ev-1",
      "nombreGrupo": "Team Cafetería",
      "tamanoGrupo": 3,
      "idUsuario": 193
    }
    ```
  * **Devuelve:** `201 Created` con el objeto `GrupoConIntegrantesDto` recién creado.

* **`POST /api/grupos/{idGrupo}/unirse`**
  * **Qué hace:** Envía una solicitud para entrar en un grupo. Queda en estado `PENDIENTE` hasta que el creador la revise.
  * **Recibe (JSON - `UnirseGrupoDto`):**
    ```json
    {
      "idUsuario": 194
    }
    ```
  * **Devuelve:** `200 OK` con `{ "mensaje": "Solicitud enviada al creador del grupo." }`, o `400`/`404` con `{ "mensaje": "..." }`.

* **`PUT /api/grupos/{idGrupo}/solicitudes/{idUsuario}/responder`**
  * **Qué hace:** Permite al creador del grupo `"aceptar"` o `"rechazar"` la petición de un usuario.
  * **Recibe (JSON - `ResponderSolicitudDto`):**
    ```json
    {
      "accion": "aceptar",
      "idUsuarioCreador": 193
    }
    ```
    *(Valores válidos para `accion`: `"aceptar"` o `"rechazar"`.)*
  * **Devuelve:** `200 OK` con `{ "mensaje": "..." }`, `403` si no eres el creador, o `400`/`404` si hay algún error de validación.

* **`DELETE /api/grupos/{idGrupo}/abandonar/{idUsuario}`**
  * **Qué hace:** Saca a un miembro aceptado del grupo. Si quien abandona es el creador, se elimina el grupo entero junto con todos sus miembros.
  * **Devuelve:** `200 OK` con `{ "mensaje": "Has abandonado el grupo." }` (o mensaje indicando que se eliminó el grupo si eras el creador).

---

## 4. Coches (`api/coches`)

Gestión de los vehículos de los conductores.

* **`GET /api/coches`**
  * **Qué hace:** Lista todos los coches registrados en la plataforma.
  * **Devuelve (JSON Array):**
    ```json
    [
      {
        "idCoche": 1,
        "idUsuario": 193,
        "capacidad": "4"
      }
    ]
    ```

* **`GET /api/coches/usuario/{idUsuario}`**
  * **Qué hace:** Muestra los coches que pertenecen a un usuario concreto.
  * **Devuelve:** `200 OK` con el mismo formato de array de coches.

* **`POST /api/coches`**
  * **Qué hace:** Registra un coche nuevo con capacidad entre **2 y 4 plazas**. Si el usuario ya tenía dado de alta un coche con esa misma capacidad, no lo duplica: devuelve el existente.
  * **Recibe (JSON - `CocheTajamar`):**
    ```json
    {
      "idUsuario": 193,
      "capacidad": "4"
    }
    ```
  * **Devuelve:** `200 OK` con el objeto coche creado o existente `{ "idCoche": 1, "idUsuario": 193, "capacidad": "4" }`.

---

## 5. Viajes (`api/viajes`)

Publicación, búsqueda y consulta de los trayectos compartidos.

* **`GET /api/viajes`**
  * **Qué hace:** Devuelve todos los viajes ordenados por fecha y hora, con datos del conductor y plazas.
  * **Devuelve (JSON Array - `ViajeDetalle`):**
    ```json
    [
      {
        "idViaje": 1,
        "idCoche": 1,
        "idConductor": 193,
        "nombreConductor": "Hugo Solis Torrijos",
        "imagenConductor": "https://...",
        "inicio": "Getafe",
        "destino": "Tajamar",
        "fechaViaje": "2026-12-04T00:00:00",
        "horaSalida": "08:00:00",
        "tipoViaje": "IDA",
        "observacionesViaje": "Salida desde la estación de Getafe",
        "capacidad": 4,
        "pasajerosConfirmados": 1,
        "plazasDisponibles": 2,
        "estadoReserva": null
      }
    ]
    ```

* **`GET /api/viajes/{id}`**
  * **Qué hace:** Muestra el detalle completo de un viaje concreto.
  * **Devuelve:** `200 OK` con un objeto `ViajeDetalle`, o `404` `"El viaje no existe"`.

* **`GET /api/viajes/buscar?inicio={texto}&destino={texto}&fecha={fecha}`**
  * **Qué hace:** Filtra viajes por origen, destino y/o día concreto (todos opcionales).
  * **Devuelve:** `200 OK` con un array de `ViajeDetalle`.

* **`GET /api/viajes/usuario/{idUsuario}`** **[Requiere sesión]**
  * **Qué hace:** Lista los viajes publicados por ese usuario como conductor (solo accesible por el propio usuario).
  * **Devuelve:** `200 OK` con un array de `ViajeDetalle`, o `403` si `idUsuario` no coincide con la sesión.

* **`GET /api/viajes/reservas/{idUsuario}?incluirPendientes={bool}`** **[Requiere sesión]**
  * **Qué hace:** Devuelve los viajes donde el usuario tiene plaza confirmada (`estadoReserva: "ACEPTADA"`). Si `incluirPendientes=true`, añade también aquellos con solicitud (`"SOLICITUD"`), invitación (`"INVITACION"`) o propuesta del conductor (`"ALTERNATIVA"`).
  * **Devuelve:** `200 OK` con un array de `ViajeDetalle` con el campo `estadoReserva` relleno.

* **`POST /api/viajes?idUsuario={id}&plazas={2..4}`** **[Requiere sesión]**
  * **Qué hace:** Publica un viaje nuevo de tipo `"IDA"` o `"VUELTA"` con fecha y hora futuras. Si indicas `plazas` (query param entre 2 y 4), busca o crea un coche con esa capacidad; si no, usa el `idCoche` del JSON.
  * **Recibe (JSON - `ViajeTajamar`):**
    ```json
    {
      "idCoche": 1,
      "inicio": "Getafe",
      "destino": "Tajamar",
      "fechaViaje": "2026-12-04",
      "horaSalida": "08:00:00",
      "tipoViaje": "IDA",
      "observacionesViaje": "Salida desde la estación de Getafe"
    }
    ```
  * **Devuelve:** `200 OK` con el objeto `ViajeTajamar` creado (incluyendo su `idViaje` asignado).

* **`GET /api/viajes/{idViaje}/pasajeros`** **[Requiere sesión]**
  * **Qué hace:** Devuelve los pasajeros confirmados del viaje (el conductor los ve todos; un pasajero solo se ve a sí mismo).
  * **Devuelve (JSON Array):**
    ```json
    [
      {
        "idPasajero": 10,
        "idUsuario": 194,
        "idViaje": 1,
        "nombre": "Matheus Ferreira De Carvalho",
        "imagen": "https://..."
      }
    ]
    ```

* **`GET /api/viajes/prueba`**
  * **Qué hace:** Ruta de prueba para comprobar que el controlador responde.
  * **Devuelve:** `200 OK` con `"El controlador de viajes funciona"`.

---

## 6. Solicitudes y Reservas (`api/solicitudes`) **[Requiere sesión]**

Ciclo completo para ocupar plazas en un viaje: pedir sitio, invitar, negociar el punto de recogida, aceptar, cancelar y gestionar turnos desde lista de espera.

* **`GET /api/solicitudes/{idSolicitud}/punto`**
  * **Qué hace:** Consulta el punto de recogida asociado a una solicitud (solo pasajero implicado o conductor).
  * **Devuelve (JSON - `PuntoRecogida`):**
    ```json
    {
      "idSolicitud": 5,
      "latitud": 40.308250,
      "longitud": -3.732390,
      "puntoEncuentro": "Estación de Getafe Central",
      "horaRecogida": "08:05:00",
      "observacionesRecogida": "En la puerta principal",
      "propuestoPor": "PASAJERO"
    }
    ```
    *(Devuelve `404` si no tiene punto o no tienes permiso.)*

* **`GET /api/solicitudes/viaje/{idViaje}?soloConfirmadas={bool}`**
  * **Qué hace:** Lista las solicitudes activas del viaje (el conductor las ve todas; un pasajero solo ve la suya).
  * **Devuelve (JSON Array):**
    ```json
    [
      {
        "idSolicitud": 5,
        "idUsuario": 194,
        "idViaje": 1,
        "nombre": "Matheus Ferreira De Carvalho",
        "imagen": "https://...",
        "estadoSolicitud": "PENDIENTE",
        "tipoSolicitud": "SOLICITUD",
        "punto": {
          "idSolicitud": 5,
          "latitud": 40.308250,
          "longitud": -3.732390,
          "puntoEncuentro": "Estación de Getafe Central",
          "horaRecogida": "08:05:00",
          "observacionesRecogida": "En la puerta principal",
          "propuestoPor": "PASAJERO"
        },
        "mensajeSolicitud": "Llego 5 minutos antes",
        "faltaRecogida": false,
        "venceUtc": null
      }
    ]
    ```

* **`POST /api/solicitudes/solicitar?idViaje={id}`**
  * **Qué hace:** Un pasajero pide plaza en el viaje enviando su mensaje y punto de recogida.
  * **Recibe (JSON - `SolicitarPlazaDto`):**
    ```json
    {
      "latitud": 40.308250,
      "longitud": -3.732390,
      "puntoEncuentro": "Estación de Getafe Central",
      "horaRecogida": "08:05:00",
      "observacionesRecogida": "En la puerta principal",
      "mensaje": "Llego 5 minutos antes"
    }
    ```
  * **Devuelve:** `200 OK` con el objeto `SolicitudTajamar` creado (`idSolicitud`, `idUsuario`, `idViaje`, `estadoSolicitud: "PENDIENTE"`, `tipoSolicitud: "SOLICITUD"`, `mensajeSolicitud`, `punto`).

* **`POST /api/solicitudes/invitar?idViaje={id}&idInvitado={id}`**
  * **Qué hace:** El conductor invita directamente a un usuario a su viaje (sin cuerpo JSON).
  * **Devuelve:** `200 OK` con el objeto `SolicitudTajamar` creado (`tipoSolicitud: "INVITACION"`, `estadoSolicitud: "PENDIENTE"`).

* **`PUT /api/solicitudes/viaje/{idViaje}/recogida/{idSolicitud}`**
  * **Qué hace:** Cuando un usuario entra desde la lista de espera porque se liberó una plaza, indica aquí su punto de recogida antes de que caduque su turno.
  * **Recibe (JSON - `SolicitarPlazaDto`):** Mismo cuerpo que `POST /api/solicitudes/solicitar`.
  * **Devuelve:** `204 No Content`.

* **`PUT /api/solicitudes/{idSolicitud}/alternativa`**
  * **Qué hace:** El conductor propone un punto de recogida alternativo al pasajero.
  * **Recibe (JSON - `PuntoRecogidaDto`):**
    ```json
    {
      "latitud": 40.310000,
      "longitud": -3.730000,
      "puntoEncuentro": "Rotonda del Lidl",
      "horaRecogida": "08:10:00",
      "observacionesRecogida": "Me pilla mejor parar ahí"
    }
    ```
  * **Devuelve:** `200 OK` con el objeto `PuntoRecogida` actualizado (`propuestoPor: "CONDUCTOR"`).

* **`PUT /api/solicitudes/aprobar/{idViaje}?idPasajero={id}&idSolicitud={id}`**
  * **Qué hace:** El conductor aprueba la solicitud de un pasajero y confirma su plaza.
  * **Devuelve:** `200 OK` con `{ "mensaje": "Reserva confirmada correctamente" }`.

* **`PUT /api/solicitudes/aceptar/{idViaje}?idSolicitud={id}`**
  * **Qué hace:** El usuario invitado acepta la invitación del conductor.
  * **Devuelve:** `200 OK` con `{ "mensaje": "Reserva confirmada correctamente" }`.

* **`PUT /api/solicitudes/aceptar-alternativa/{idViaje}?idSolicitud={id}`**
  * **Qué hace:** El pasajero acepta el punto de recogida alternativo propuesto por el conductor.
  * **Devuelve:** `200 OK` con `{ "mensaje": "Reserva confirmada correctamente" }`.

* **`PUT /api/solicitudes/cancelar/{idViaje}?idPasajero={id}&idSolicitud={id}&soloPendiente={bool}`**
  * **Qué hace:** Cancela una reserva confirmada o retira/rechaza una solicitud pendiente. Si queda un hueco libre y el viaje aún no ha salido, ofrece la plaza al siguiente en la lista de espera.
  * **Devuelve:** `200 OK` con `{ "mensaje": "Cancelación realizada correctamente" }`.

* **`POST /api/solicitudes/viaje/{idViaje}/espera`**
  * **Qué hace:** Apunta (o reactiva) al usuario actual en la lista de espera de un viaje completo.
  * **Devuelve:** `204 No Content`.

* **`PUT /api/solicitudes/viaje/{idViaje}/cancelar`**
  * **Qué hace:** Permite al conductor cancelar el viaje completo.
  * **Devuelve:** `204 No Content`.

* **`POST /api/solicitudes/viaje/{idViaje}/mensaje/{destino}`**
  * **Qué hace:** Envía un aviso rápido de texto (máx. 450 caracteres) entre el conductor y un pasajero confirmado.
  * **Recibe (JSON):** Un string plano en el body, por ejemplo `"Ya estoy abajo"`.
  * **Devuelve:** `204 No Content`, o `503` si falla el envío del aviso.

---

## 7. Lista de Espera (`api/listaespera`) **[Requiere sesión]**

Gestión de la cola de usuarios interesados en un viaje completo.

* **`GET /api/listaespera/viaje/{idViaje}`**
  * **Qué hace:** Muestra quién está en espera para ese viaje (el conductor ve toda la cola; un alumno solo ve su entrada).
  * **Devuelve (JSON Array):**
    ```json
    [
      {
        "idListaEspera": 3,
        "idUsuario": 195,
        "idViaje": 1,
        "nombre": "Sara Ulgazi El Yaghmouri",
        "imagen": "https://...",
        "fechaAlta": "2026-12-01T10:15:00",
        "estado": "EN_ESPERA"
      }
    ]
    ```

* **`DELETE /api/listaespera/viaje/{idViaje}/usuario/{idUsuario}?idConductor={id}`**
  * **Qué hace:** Permite al conductor quitar a un usuario de la lista de espera.
  * **Devuelve:** `200 OK` con `{ "mensaje": "Usuario eliminado de la lista de espera" }`.

* **`POST /api/listaespera/alta?idViaje={id}&idUsuario={id}`**
  * **Qué hace:** Apunta al usuario en la lista de espera del viaje (si está lleno y aún no ha salido).
  * **Devuelve:** `200 OK` con la entidad `ListaEsperaTajamar`:
    ```json
    {
      "idListaEspera": 3,
      "idViaje": 1,
      "idUsuario": 195,
      "fechaAlta": "2026-12-01T10:15:00",
      "estado": "EN_ESPERA"
    }
    ```

---

## 8. Chat (`api/chat`) **[Requiere sesión]**

Mensajería privada entre conductor y pasajero (`dbo.CONVERSACIONES` y `dbo.MENSAJES`).

* **`GET /api/chat`**
  * **Qué hace:** Devuelve la lista de conversaciones activas del usuario (proyección `Hilo` del servicio `Conversaciones`, basada en la tabla `CONVERSACIONES`: `idConversacion`, `idViaje`, `idConductor`, `idPasajero`, `viaje`, `fechaCreacion` y datos de resumen de mensajes).
  * **Devuelve:** `200 OK` con un array de hilos de conversación.

* **`GET /api/chat/pendientes`**
  * **Qué hace:** Indica cuántos mensajes sin leer tiene el usuario en total.
  * **Devuelve:** `200 OK` con un número entero (por ejemplo, `3`).

* **`POST /api/chat/abrir`**
  * **Qué hace:** Abre una conversación existente o crea una nueva entre conductor y pasajero.
  * **Recibe (JSON - `Pareja`):** Datos de la pareja/viaje para abrir el hilo (`idViaje`, `idConductor` / `idPasajero` según el record `Pareja`).
  * **Devuelve:** `200 OK` con el entero `idConversacion`, o `403 Forbidden` si no tienes permiso.

* **`GET /api/chat/{id}/participantes`**
  * **Qué hace:** Devuelve quiénes están en esa conversación.
  * **Devuelve (JSON Array):**
    ```json
    [
      {
        "idUsuario": 193,
        "nombre": "Hugo",
        "conductor": true
      },
      {
        "idUsuario": 194,
        "nombre": "Matheus",
        "conductor": false
      }
    ]
    ```

* **`GET /api/chat/{id}/mensajes?antes={idMensaje}`**
  * **Qué hace:** Carga los últimos 40 mensajes de la conversación (o los 40 anteriores a `antes`).
  * **Devuelve (JSON Array - `dbo.MENSAJES`):**
    ```json
    [
      {
        "idMensaje": 12,
        "idConversacion": 1,
        "idEmisor": 193,
        "contenido": "Salgo en 5 minutos",
        "fechaEnvio": "2026-12-04T07:55:00Z",
        "fechaLectura": null
      }
    ]
    ```

* **`POST /api/chat/{id}/mensajes`**
  * **Qué hace:** Envía un nuevo mensaje a la conversación.
  * **Recibe (JSON - `EnviarMensaje`):**
    ```json
    {
      "contenido": "Perfecto, te espero en la entrada"
    }
    ```
  * **Devuelve:** `200 OK` con el objeto mensaje creado (mismo formato que `GET /api/chat/{id}/mensajes`).

* **`PUT /api/chat/{id}/leidos/{hasta}`**
  * **Qué hace:** Marca los mensajes de ese chat como leídos hasta el ID indicado (`hasta`).
  * **Devuelve:** `204 No Content`.

---

## 9. Notificaciones (`api/notificaciones`) **[Requiere sesión]**

Bandeja de avisos internos (`dbo.NOTIFICACIONES`) y suscripciones Web Push (`dbo.SUSCRIPCIONESPUSH`).

* **`GET /api/notificaciones`**
  * **Qué hace:** Devuelve las últimas 100 notificaciones del usuario, cuántas tiene sin leer y la clave pública VAPID.
  * **Devuelve (JSON):**
    ```json
    {
      "items": [
        {
          "idNotificacion": 1,
          "titulo": "Nueva solicitud de plaza",
          "tipo": "SOLICITUD",
          "mensaje": "Un usuario ha solicitado plaza en tu viaje",
          "fechaCreacion": "2026-12-01T12:00:00Z",
          "urlDestino": "/viajes?viaje=1",
          "leida": false
        }
      ],
      "pendientes": 1,
      "clave": "BEl62iUYgUivxIkv69yViEuiBIa-Ib9..."
    }
    ```

* **`PUT /api/notificaciones/leidas/{id?}`**
  * **Qué hace:** Marca como leída la notificación indicada o todas si no se pasa `id`.
  * **Devuelve:** `204 No Content`.

* **`DELETE /api/notificaciones/{id}`**
  * **Qué hace:** Borra una notificación concreta del usuario.
  * **Devuelve:** `204 No Content`.

* **`POST /api/notificaciones/push`**
  * **Qué hace:** Registra el dispositivo o navegador para recibir notificaciones push.
  * **Recibe (JSON - `Registro`):**
    ```json
    {
      "endpoint": "https://fcm.googleapis.com/fcm/send/...",
      "p256dh": "BLc4xRzKlKORKWlbdgFaBrr...",
      "auth": "5I2Jb2o..."
    }
    ```
  * **Devuelve:** `204 No Content`, `400` si el endpoint o las claves no son válidas, o `409` si hay conflicto.

* **`POST /api/notificaciones/push/baja`**
  * **Qué hace:** Da de baja la suscripción push de ese dispositivo.
  * **Recibe (JSON - `Registro`):** Mismo cuerpo que `POST /api/notificaciones/push`.
  * **Devuelve:** `204 No Content`.

---

## 10. Direcciones (`api/direcciones`) **[Requiere sesión]**

Servicio auxiliar de geolocalización para traducir coordenadas a direcciones legibles en español (vía Nominatim).

* **`POST /api/direcciones/inversa`**
  * **Qué hace:** Recibe unas coordenadas y devuelve la dirección más limpia posible en español. Usa caché en memoria durante 6 horas.
  * **Recibe (JSON - `PuntoRecogidaDto`):**
    ```json
    {
      "latitud": 40.308250,
      "longitud": -3.732390
    }
    ```
  * **Devuelve (JSON):**
    ```json
    {
      "direccion": "Calle de Ejemplo, 12, Getafe"
    }
    ```
  * **Errores comunes:** `429` si hay demasiadas peticiones seguidas o `503` si falla la conexión con el mapa.
# Guía de Endpoints de TajaRide

Referencia de los endpoints de la API de TajaRide, del servicio de autenticación externo (`environment.urlTajamar`) y del flujo de login en el frontend, con ejemplos de JSON de entrada/salida derivados del esquema SQL Server (y campos adicionales del contrato ya documentado en la API).

> **Notas generales:**
> * Todas las rutas de TajaRide cuelgan de `/api/...`.
> * Las rutas o controladores marcados con **[Requiere sesión]** exigen token JWT y, en la mayoría de los casos, toman el ID del usuario autenticado directamente de la sesión.
> * El script SQL adjunto está truncado en el `INSERT` final de `USUARIOSTAJAMAR`; los JSON de ejemplo reflejan las columnas reales de las tablas y los campos indicados en la guía previa.

---

## 1. Conexión (`api/conexion`)

Comprobación rápida para saber si el servidor responde y puede conectarse a SQL Server.

* **`GET /api/conexion`**
  * **Qué hace:** Verifica la conexión con la base de datos.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con `"Conexión con SQL DEVELOPER correcta"`, o `500` con el motivo del fallo.

---

## 2. Login y Rutas (Frontend - Angular / AuthService)

Referencia del comportamiento de autenticación, almacenamiento local/sesión, endpoints externos (`environment.urlTajamar`) y redirección de rutas implementado en `AuthService` y en el componente `Login` (`app-login`), antes de acceder al perfil y demás vistas protegidas.

### Endpoints externos (`environment.urlTajamar`)
* **`POST api/Auth/Login`** (timeout 15000 ms)
  * **Recibe:**
    ```json
    {
      "userName": "usuario@tajamar365.com",
      "password": "********"
    }
    ```
  * **Devuelve:** Objeto con `response` (token de sesión) y opcionalmente `role`, `idrole` o `idRole`. Si falta `response`, lanza `Falta el token de sesión`.
* **`GET api/Usuarios/Perfil`** (timeout 15000 ms, con caché en memoria por `token` mientras está en curso)
  * **Cabeceras:** `Authorization: Bearer <token>`
  * **Devuelve:** Objeto con `usuario` (si no viene o falla, el login lanza `Perfil no disponible`).

### Estado y Almacenamiento
* **Dominio corporativo:** `@tajamar365.com` (se añade automáticamente si el usuario solo escribe su identificador).
* **`localStorage` (`tajaride.correo`):** Al inicializar el componente se intenta recuperar el correo guardado para pre-rellenar el campo y marcar la casilla *recordar*. `guardarCorreo(correo)` persiste o elimina esta clave según la preferencia del usuario. Si el navegador bloquea el almacenamiento, el login sigue funcionando y `recordar` pasa a `false`.
* **`sessionStorage` (`viajePendiente`):** Guarda temporalmente el ID de un viaje al que el usuario intentaba acceder antes de iniciar sesión. Se lee y se elimina inmediatamente tras autenticarse.
* **`sessionStorage` (`token`, `role`, `idrole`):** Se persisten tras validar el perfil en `AuthService.iniciarSesionAsync`, y se invoca `ServiceSignal.autenticar(token, perfil.usuario)`.

### Flujo de `iniciarSesion(password)`
1. Evita envíos simultáneos si `cargando()` ya está en `true`.
2. Limpia espacios y quita el sufijo `@tajamar365.com` (insensible a mayúsculas) para obtener el `usuario`.
3. Valida con `/^[^\s@]+$/`. Si no es válido, muestra: *"Escribe tu usuario o un correo que termine en @tajamar365.com."*
4. Llama a `AuthService.iniciarSesionAsync(usuario + '@tajamar365.com', password)` (que ejecuta `POST api/Auth/Login` y luego `GET api/Usuarios/Perfil`).
5. Si `recordar` está activo, guarda el usuario en `localStorage`.

### Redirección de Rutas tras Login
* **Con viaje pendiente (`viaje > 0 && Number.isSafeInteger(viaje)`):** navega a **`/viajes?viaje={idViaje}`** (`this._router.navigate(['/viajes'], { queryParams: { viaje } })`).
* **Sin viaje pendiente:** navega a **`/inicio`** (`this._router.navigate(['/inicio'])`).
* **Fallo al navegar:** si `navigate` devuelve `false`, muestra *"No se pudo abrir la página de inicio."*

### Gestión de Errores
| Condición | Mensaje mostrado al usuario |
| :--- | :--- |
| `Error` con mensaje `'Perfil no disponible'` | *"Tajamar aceptó tus credenciales, pero no se pudo cargar tu perfil."* |
| `HttpErrorResponse` con estado `401` | *"Correo o contraseña incorrectos."* |
| `HttpErrorResponse` con estado `0` | *"No se pudo conectar con Tajamar. Vuelve a intentarlo."* |
| Cualquier otro error | *"No se pudo completar el inicio de sesión. Inténtalo de nuevo."* |

---

## 3. Usuarios y Perfil (`api/usuarios` y `api/perfil`)

Consulta de usuarios del centro y gestión del perfil personal de cada usuario.

### Usuarios (`api/usuarios`)

* **`GET /api/usuarios`**
  * **Qué hace:** Devuelve la lista de usuarios registrados.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con un array de usuarios.
    ```json
    [
      {
        "idUsuario": 193,
        "nombre": "Hugo",
        "apellidos": "Solis Torrijos",
        "email": "hugo.solis@tajamar365.com",
        "estado": true,
        "imagen": "[https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png](https://cdn.pixabay.com/photo/2017/11/10/05/48/user-2935527_640.png)",
        "idRole": 2
      }
    ]
    ```
* **`GET /api/usuarios/prueba`**
  * **Qué hace:** Comprueba que el controlador está activo.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con `"El controlador de usuarios funciona"`.

### Perfil (`api/perfil`) **[Requiere sesión]**

* **`GET /api/perfil`**
  * **Qué hace:** Devuelve el perfil del usuario en sesión junto con el recuento de viajes completados (como total, como conductor y como pasajero).
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK`:
    ```json
    {
      "perfil": {
        "idUsuario": 193,
        "localidad": "Madrid",
        "descripcion": "Alumno del máster",
        "foto": "data:image/jpeg;base64,...",
        "preferencias": 0,
        "avisos": 47,
        "visibilidad": 1
      },
      "total": 12,
      "conductor": 7,
      "pasajero": 5
    }
    ```
* **`GET /api/perfil/{id}`**
  * **Qué hace:** Muestra el perfil público de un usuario respetando sus ajustes de visibilidad (o su perfil completo si `{id}` es el propio usuario en sesión).
  * **Recibe:** `id` en la ruta (`int`).
  * **Devuelve:** `200 OK`:
    ```json
    {
      "idUsuario": 194,
      "nombre": "Matheus",
      "apellidos": "Ferreira De Carvalho",
      "imagen": "[https://apicharlasalumnotajamar.azurewebsites.net/images/users/194_user.jpg](https://apicharlasalumnotajamar.azurewebsites.net/images/users/194_user.jpg)",
      "localidad": "Vallecas",
      "descripcion": "Disponible para ida y vuelta",
      "preferencias": 0
    }
    ```
    o `404` si no existe.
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
  * **Devuelve:** `200 OK` con el perfil actualizado (misma estructura que `perfil` en `GET /api/perfil`), `400` si los datos o la imagen no son válidos, o `409` si hay conflicto al guardar.

---

## 4. Eventos (`api/eventos`)

Actividades y jornadas del centro sobre las que se organizan grupos o desplazamientos.

* **`GET /api/eventos`**
  * **Qué hace:** Devuelve todos los eventos disponibles.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK`:
    ```json
    [
      {
        "idEvento": "ev-1",
        "nombreEvento": "Jornada Técnica",
        "capacidadEvento": "100",
        "localizacionEvento": "Campus Tajamar",
        "fechaEvento": "2026-12-20T09:00:00",
        "organizadorEvento": "Dirección",
        "costeEvento": "0",
        "grupoEvento": true
      }
    ]
    ```
* **`POST /api/eventos`**
  * **Qué hace:** Crea un evento nuevo y le asigna automáticamente el siguiente ID correlativo (`ev-1`, `ev-2`, etc.).
  * **Recibe:**
    ```json
    {
      "nombreEvento": "Jornada Técnica",
      "capacidadEvento": "100",
      "localizacionEvento": "Campus Tajamar",
      "fechaEvento": "2026-12-20T09:00:00",
      "organizadorEvento": "Dirección",
      "costeEvento": "0",
      "grupoEvento": true
    }
    ```
  * **Devuelve:** `200 OK` con el evento creado (incluyendo `idEvento`).
* **`DELETE /api/eventos/{idEvento}`**
  * **Qué hace:** Elimina un evento por su identificador.
  * **Recibe:** `idEvento` en la ruta (`string`, por ejemplo `ev-1`).
  * **Devuelve:** `200 OK` si se elimina, o `404` si el evento no existe.
* **`GET /api/eventos/prueba`**
  * **Qué hace:** Comprueba que el controlador responde.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con `"El controlador de eventos funciona"`.

---

## 5. Grupos (`api/grupos`)

Creación de grupos en eventos que admiten esta modalidad, solicitudes de unión y gestión de miembros.

* **`GET /api/grupos`**
  * **Qué hace:** Devuelve todos los grupos de todos los eventos con sus datos de evento, creador, integrantes aceptados, plazas libres y solicitudes pendientes.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK`:
    ```json
    [
      {
        "idGrupo": 1,
        "idEvento": "ev-1",
        "nombreGrupo": "Grupo Mañana",
        "tamanoGrupo": 4,
        "idUsuario": 193,
        "plazasLibres": 2,
        "evento": { "idEvento": "ev-1", "nombreEvento": "Jornada Técnica" },
        "miembrosAceptados": [{ "idMiembro": 1, "idUsuario": 193, "estado": "ACEPTADO" }],
        "solicitudesPendientes": [{ "idMiembro": 2, "idUsuario": 194, "estado": "PENDIENTE" }]
      }
    ]
    ```
* **`GET /api/grupos/evento/{idEvento}`**
  * **Qué hace:** Devuelve los grupos pertenecientes a un evento concreto.
  * **Recibe:** `idEvento` en la ruta (`string`).
  * **Devuelve:** `200 OK` con el array de grupos del evento, o `404` `{ "mensaje": "El evento '...' no existe." }`.
* **`GET /api/grupos/{idGrupo}`**
  * **Qué hace:** Devuelve el detalle de un grupo concreto.
  * **Recibe:** `idGrupo` en la ruta (`int`).
  * **Devuelve:** `200 OK` con el objeto del grupo, o `404` `{ "mensaje": "El grupo con id ... no existe." }`.
* **`POST /api/grupos`**
  * **Qué hace:** Crea un grupo (mínimo 2 plazas) en un evento que permita grupos. El usuario creador queda registrado como miembro `ACEPTADO`.
  * **Recibe:**
    ```json
    {
      "idEvento": "ev-1",
      "nombreGrupo": "Grupo Mañana",
      "tamanoGrupo": 4,
      "idUsuario": 193
    }
    ```
  * **Devuelve:** `201 Created` con el grupo creado, o `400` `{ "mensaje": "..." }`.
* **`POST /api/grupos/{idGrupo}/unirse`**
  * **Qué hace:** Registra una solicitud `PENDIENTE` para entrar en el grupo.
  * **Recibe:** `idGrupo` en la ruta (`int`) y:
    ```json
    { "idUsuario": 194 }
    ```
  * **Devuelve:** `200 OK` `{ "mensaje": "Solicitud enviada al creador del grupo." }`, `404` si el grupo no existe, o `400` si hay conflicto/límite.
* **`PUT /api/grupos/{idGrupo}/solicitudes/{idUsuario}/responder`**
  * **Qué hace:** Permite al creador del grupo aceptar o rechazar la solicitud pendiente de un usuario.
  * **Recibe:** `idGrupo` (`int`) y `idUsuario` (`int`) en la ruta, más:
    ```json
    {
      "accion": "aceptar",
      "idUsuarioCreador": 193
    }
    ```
  * **Devuelve:** `200 OK` `{ "mensaje": "..." }`, `403`, `404` o `400`.
* **`DELETE /api/grupos/{idGrupo}/abandonar/{idUsuario}`**
  * **Qué hace:** Da de baja a un miembro aceptado del grupo. Si quien abandona es el creador, se borran todos los miembros y el grupo completo.
  * **Recibe:** `idGrupo` (`int`) y `idUsuario` (`int`) en la ruta.
  * **Devuelve:** `200 OK` `{ "mensaje": "..." }`, `404` o `400`.

---

## 6. Coches (`api/coches`)

Registro y consulta de coches asociados a los usuarios para publicar viajes.

* **`GET /api/coches`**
  * **Qué hace:** Devuelve todos los coches registrados.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK`:
    ```json
    [
      { "idCoche": 1, "idUsuario": 193, "capacidad": "4" }
    ]
    ```
* **`GET /api/coches/usuario/{idUsuario}`**
  * **Qué hace:** Devuelve los coches de un usuario concreto.
  * **Recibe:** `idUsuario` en la ruta (`int`).
  * **Devuelve:** `200 OK` con el array de coches del usuario.
* **`POST /api/coches`**
  * **Qué hace:** Registra un coche con capacidad entre 2 y 4 plazas. Si el usuario ya tiene un coche con esa misma capacidad, devuelve el que ya existía sin duplicarlo.
  * **Recibe:**
    ```json
    {
      "idUsuario": 193,
      "capacidad": 4
    }
    ```
  * **Devuelve:** `200 OK` con `{ "idCoche": 1, "idUsuario": 193, "capacidad": "4" }`, o `400`.

---

## 7. Viajes (`api/viajes`)

Búsqueda, consulta, publicación de trayectos y consulta de pasajeros confirmados.

* **`GET /api/viajes`**
  * **Qué hace:** Devuelve todos los viajes ordenados por fecha y hora de salida, con datos del conductor, capacidad, pasajeros confirmados y plazas disponibles.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK`:
    ```json
    [
      {
        "idViaje": 10,
        "idCoche": 1,
        "inicio": "Tajamar",
        "destino": "Chamartín",
        "fechaViaje": "2026-12-20",
        "horaSalida": "14:30:00",
        "tipoViaje": "VUELTA",
        "observacionesViaje": "Maletero libre",
        "capacidad": 4,
        "plazasDisponibles": 2,
        "conductor": { "idUsuario": 193, "nombre": "Hugo", "apellidos": "Solis Torrijos" },
        "pasajerosConfirmados": 2
      }
    ]
    ```
* **`GET /api/viajes/{id}`**
  * **Qué hace:** Devuelve el detalle de un viaje concreto.
  * **Recibe:** `id` en la ruta (`int`).
  * **Devuelve:** `200 OK` con el objeto del viaje, o `404` `"El viaje no existe"`.
* **`GET /api/viajes/buscar`**
  * **Qué hace:** Filtra viajes por origen, destino y/o fecha (todos los parámetros son opcionales).
  * **Recibe:** Query params opcionales: `inicio` (`string`), `destino` (`string`), `fecha` (`DateTime`).
  * **Devuelve:** `200 OK` con el array de viajes filtrados.
* **`GET /api/viajes/usuario/{idUsuario}`** **[Requiere sesión]**
  * **Qué hace:** Devuelve los viajes publicados por el usuario indicado (solo permitido para el propio usuario).
  * **Recibe:** `idUsuario` en la ruta (`int`).
  * **Devuelve:** `200 OK` con sus viajes, o `403`.
* **`GET /api/viajes/reservas/{idUsuario}`** **[Requiere sesión]**
  * **Qué hace:** Devuelve los viajes donde el usuario tiene reserva confirmada (`ACEPTADA`) y, si se indica `incluirPendientes=true`, también aquellos con solicitud, invitación o propuesta alternativa pendiente (`estadoReserva`).
  * **Recibe:** `idUsuario` en la ruta (`int`) y query param opcional `incluirPendientes` (`bool`, por defecto `false`).
  * **Devuelve:** `200 OK` con el array de viajes incluyendo `"estadoReserva": "ACEPTADA"`, o `403`.
* **`POST /api/viajes`** **[Requiere sesión]**
  * **Qué hace:** Crea un viaje nuevo (`IDA` o `VUELTA`) con fecha y hora futuras. Si se pasa `plazas` (entre 2 y 4), busca o crea un coche con esa capacidad para el usuario; si no, comprueba que el `idCoche` indicado exista, pertenezca al usuario y tenga entre 2 y 4 plazas.
  * **Recibe:** Query params `idUsuario` (`int`) y opcional `plazas` (`int?`), más:
    ```json
    {
      "idCoche": 1,
      "inicio": "Tajamar",
      "destino": "Chamartín",
      "fechaViaje": "2026-12-20",
      "horaSalida": "14:30:00",
      "tipoViaje": "VUELTA",
      "observacionesViaje": "Maletero libre"
    }
    ```
  * **Devuelve:** `200 OK` con el viaje creado, `403` o `400`.
* **`GET /api/viajes/{idViaje}/pasajeros`** **[Requiere sesión]**
  * **Qué hace:** Devuelve los pasajeros confirmados del viaje (el conductor ve todos; un pasajero solo se ve a sí mismo).
  * **Recibe:** `idViaje` en la ruta (`int`).
  * **Devuelve:** `200 OK`:
    ```json
    [
      {
        "idPasajero": 1,
        "idUsuario": 194,
        "idViaje": 10,
        "nombre": "Matheus",
        "imagen": "[https://apicharlasalumnotajamar.azurewebsites.net/images/users/194_user.jpg](https://apicharlasalumnotajamar.azurewebsites.net/images/users/194_user.jpg)"
      }
    ]
    ```
    o `404`.
* **`GET /api/viajes/prueba`**
  * **Qué hace:** Comprueba que el controlador responde.
  * **Recibe:** Nada.
  * **Devuelve:** `200 OK` con `"El controlador de viajes funciona"`.

---

## 8. Solicitudes y Reservas (`api/solicitudes`) **[Requiere sesión]**

Gestión de plazas, puntos de recogida, invitaciones, aprobaciones, cancelaciones y cancelación del viaje.

* **`GET /api/solicitudes/{idSolicitud}/punto`**
  * **Qué hace:** Devuelve el punto de recogida de una solicitud activa si el usuario es el pasajero o el conductor del viaje.
  * **Recibe:** `idSolicitud` en la ruta (`int`).
  * **Devuelve:** `200 OK`:
    ```json
    {
      "idSolicitud": 5,
      "latitud": 40.391234,
      "longitud": -3.661234,
      "puntoEncuentro": "Metro Buenos Aires",
      "horaRecogida": "08:15:00",
      "observacionesRecogida": "En la salida principal",
      "propuestoPor": "PASAJERO"
    }
    ```
    o `404`.
* **`GET /api/solicitudes/viaje/{idViaje}`**
  * **Qué hace:** Lista las solicitudes activas del viaje (el conductor ve todas; cada pasajero ve solo las suyas), indicando si falta indicar recogida (`faltaRecogida`) y la fecha de vencimiento del turno (`venceUtc`).
  * **Recibe:** `idViaje` en la ruta (`int`) y query param opcional `soloConfirmadas` (`bool`, por defecto `false`).
  * **Devuelve:** `200 OK`:
    ```json
    [
      {
        "idSolicitud": 5,
        "idUsuario": 194,
        "idViaje": 10,
        "estadoSolicitud": "PENDIENTE",
        "tipoSolicitud": "SOLICITUD",
        "mensajeSolicitud": "¿Me puedes llevar?",
        "faltaRecogida": false,
        "venceUtc": null
      }
    ]
    ```
    o `404`.
* **`POST /api/solicitudes/solicitar`**
  * **Qué hace:** Envía una solicitud de plaza para el usuario en sesión con su punto de recogida y mensaje, y avisa al conductor.
  * **Recibe:** Query param `idViaje` (`int`) y:
    ```json
    {
      "latitud": 40.391234,
      "longitud": -3.661234,
      "puntoEncuentro": "Metro Buenos Aires",
      "horaRecogida": "08:15:00",
      "observacionesRecogida": "En la salida principal",
      "mensaje": "¿Me puedes llevar?"
    }
    ```
  * **Devuelve:** `200 OK` con la solicitud creada, o `400`/`404`/`409`.
* **`POST /api/solicitudes/invitar`**
  * **Qué hace:** El conductor invita a un usuario al viaje y le envía un aviso.
  * **Recibe:** Query params `idViaje` (`int`) y `idInvitado` (`int`).
  * **Devuelve:** `200 OK` con la invitación creada (`idSolicitud`, `idUsuario`, `idViaje`, `estadoSolicitud`, `tipoSolicitud`), o `400`/`403`/`404`/`409`.
* **`PUT /api/solicitudes/viaje/{idViaje}/recogida/{idSolicitud}`**
  * **Qué hace:** Permite al usuario que entró desde lista de espera indicar su punto de recogida antes de que venza el plazo.
  * **Recibe:** `idViaje` (`int`) y `idSolicitud` (`int`) en la ruta, más:
    ```json
    {
      "latitud": 40.391234,
      "longitud": -3.661234,
      "puntoEncuentro": "Metro Buenos Aires",
      "horaRecogida": "08:15:00",
      "observacionesRecogida": "En la salida principal",
      "mensaje": "Confirmo recogida"
    }
    ```
  * **Devuelve:** `204 No Content`, `404` o `409`.
* **`PUT /api/solicitudes/{idSolicitud}/alternativa`**
  * **Qué hace:** El conductor propone un punto de recogida alternativo para una solicitud pendiente y notifica al pasajero.
  * **Recibe:** `idSolicitud` en la ruta (`int`) y:
    ```json
    {
      "latitud": 40.395,
      "longitud": -3.665,
      "puntoEncuentro": "Calle Pío Felipe",
      "horaRecogida": "08:10:00",
      "observacionesRecogida": "Mejor parada"
    }
    ```
  * **Devuelve:** `20

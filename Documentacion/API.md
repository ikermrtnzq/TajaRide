# Guía de Endpoints de TajaRide

Referencia completa de los **50 endpoints** de la API de **TajaRide**, organizados siguiendo el flujo lógico de funcionamiento de la aplicación.

> **Notas generales:**
>
> * Todas las rutas empiezan por `/api/...`.
> * Los módulos o rutas marcados como **[Requiere sesión]** exigen que el usuario esté autenticado (token JWT). En la mayoría de ellos, el servidor obtiene directamente el ID del usuario a partir de su sesión.

---

## 1. Conexión (`api/conexion`)

Comprobación inicial del estado del servidor y de la base de datos antes de operar con la API.

* **`GET /api/conexion`**
  * **Qué hace:** Comprueba si el backend conecta correctamente con la base de datos. Devuelve `200 OK` si todo va bien o `500` con el detalle del error si falla.

---

## 2. Eventos (`api/eventos`)

Base sobre la que se organizan los desplazamientos y grupos de los alumnos del centro (charlas, jornadas, actividades, etc.).

* **`GET /api/eventos`**
  * **Qué hace:** Devuelve todos los eventos disponibles.
* **`POST /api/eventos`**
  * **Qué hace:** Crea un evento nuevo (`EventoTajamar`) y le asigna automáticamente un código correlativo tipo `ev-1`, `ev-2`, etc.
* **`DELETE /api/eventos/{idEvento}`**
  * **Qué hace:** Elimina un evento por su ID (por ejemplo, `ev-1`). Devuelve `404` si no existe.
* **`GET /api/eventos/prueba`**
  * **Qué hace:** Ruta rápida de diagnóstico para verificar que el controlador responde.

---

## 3. Grupos (`api/grupos`)

Organización de grupos entre alumnos dentro de los eventos que admiten esta modalidad.

* **`GET /api/grupos`**
  * **Qué hace:** Lista todos los grupos de todos los eventos, incluyendo sus integrantes, plazas libres y solicitudes pendientes.
* **`GET /api/grupos/evento/{idEvento}`**
  * **Qué hace:** Filtra y devuelve solo los grupos creados para un evento concreto.
* **`GET /api/grupos/{idGrupo}`**
  * **Qué hace:** Muestra toda la información de un grupo específico.
* **`POST /api/grupos`**
  * **Qué hace:** Crea un grupo nuevo (`CrearGrupoDto`) para un evento que admita grupos (mínimo 2 plazas). El creador entra automáticamente como miembro aceptado.
* **`POST /api/grupos/{idGrupo}/unirse`**
  * **Qué hace:** Envía una solicitud (`UnirseGrupoDto`) para entrar en un grupo. Queda en estado `PENDIENTE` hasta que el creador la revise.
  * **Errores comunes:** `400` si el grupo está lleno, ya eres miembro, ya tienes una solicitud pendiente o eres el creador.
* **`PUT /api/grupos/{idGrupo}/solicitudes/{idUsuario}/responder`**
  * **Qué hace:** Permite al creador del grupo `"aceptar"` o `"rechazar"` (`ResponderSolicitudDto`) la petición de un usuario.
  * **Errores comunes:** `403 Forbidden` si quien responde no es el creador, o `400` si al aceptar ya no quedan plazas.
* **`DELETE /api/grupos/{idGrupo}/abandonar/{idUsuario}`**
  * **Qué hace:** Saca a un miembro aceptado del grupo. Si quien abandona es el creador, se elimina el grupo entero junto con todos sus miembros.

---

## 4. Coches (`api/coches`)

Gestión de los vehículos de los conductores, paso previo o paralelo a la publicación de trayectos.

* **`GET /api/coches`**
  * **Qué hace:** Lista todos los coches registrados en la plataforma.
* **`GET /api/coches/usuario/{idUsuario}`**
  * **Qué hace:** Muestra los coches que pertenecen a un usuario concreto.
* **`POST /api/coches`**
  * **Qué hace:** Registra un coche nuevo (`CocheTajamar`) con capacidad entre **2 y 4 plazas**. Si el usuario ya tenía dado de alta un coche con esa misma capacidad, no lo duplica: devuelve el que ya existía.
  * **Errores comunes:** `400 Bad Request` si el usuario no existe o las plazas no están entre 2 y 4.

---

## 5. Viajes (`api/viajes`)

Publicación, búsqueda y consulta de los trayectos compartidos.

* **`GET /api/viajes`**
  * **Qué hace:** Devuelve todos los viajes ordenados por fecha y hora, con datos del conductor, plazas totales y plazas libres.
* **`GET /api/viajes/{id}`**
  * **Qué hace:** Muestra el detalle completo de un viaje concreto.
* **`GET /api/viajes/buscar?inicio={texto}&destino={texto}&fecha={fecha}`**
  * **Qué hace:** Filtra viajes por origen, destino y/o día concreto (todos los filtros son opcionales).
* **`GET /api/viajes/usuario/{idUsuario}`** **[Requiere sesión]**
  * **Qué hace:** Lista los viajes publicados por ese usuario como conductor (solo accesible por el propio usuario).
* **`GET /api/viajes/reservas/{idUsuario}`** **[Requiere sesión]**
  * **Qué hace:** Devuelve los viajes en los que el usuario tiene plaza confirmada. Si añades `?incluirPendientes=true`, incluye también aquellos donde tiene una solicitud, invitación o propuesta pendiente.
* **`POST /api/viajes?idUsuario={id}&plazas={2..4}`** **[Requiere sesión]**
  * **Qué hace:** Publica un viaje nuevo (`ViajeTajamar`) de tipo `"IDA"` o `"VUELTA"` con fecha y hora futuras. Si indicas `plazas` (entre 2 y 4), busca o crea automáticamente un coche con esa capacidad para el conductor; si no, usa el `IdCoche` indicado en el viaje.
* **`GET /api/viajes/{idViaje}/pasajeros`** **[Requiere sesión]**
  * **Qué hace:** Devuelve los pasajeros confirmados del viaje (el conductor los ve todos; un pasajero solo se ve a sí mismo).
* **`GET /api/viajes/prueba`**
  * **Qué hace:** Ruta de prueba para comprobar que el controlador responde.

---

## 6. Solicitudes y Reservas (`api/solicitudes`) **[Requiere sesión]**

Ciclo completo para ocupar plazas en un viaje: pedir sitio, invitar, negociar el punto de recogida, aceptar, cancelar y gestionar turnos cuando se libera un asiento.

* **`GET /api/solicitudes/{idSolicitud}/punto`**
  * **Qué hace:** Consulta el punto de recogida asociado a una solicitud (solo visible para el pasajero implicado o el conductor).
* **`GET /api/solicitudes/viaje/{idViaje}?soloConfirmadas={bool}`**
  * **Qué hace:** Lista las solicitudes activas del viaje (el conductor las ve todas; un pasajero solo ve la suya). Incluye si tiene turno pendiente desde lista de espera y cuándo caduca.
* **`POST /api/solicitudes/solicitar?idViaje={id}`**
  * **Qué hace:** Un pasajero pide plaza en el viaje enviando su mensaje y punto de recogida (`SolicitarPlazaDto`). Avisa al conductor.
* **`POST /api/solicitudes/invitar?idViaje={id}&idInvitado={id}`**
  * **Qué hace:** El conductor invita directamente a un usuario a su viaje. Avisa al invitado.
* **`PUT /api/solicitudes/viaje/{idViaje}/recogida/{idSolicitud}`**
  * **Qué hace:** Cuando un usuario entra desde la lista de espera porque se liberó una plaza, usa esta ruta para indicar su punto de recogida (`SolicitarPlazaDto`) antes de que caduque su turno.
* **`PUT /api/solicitudes/{idSolicitud}/alternativa`**
  * **Qué hace:** El conductor propone un punto de recogida alternativo (`PuntoRecogidaDto`) al pasajero y le envía un aviso.
* **`PUT /api/solicitudes/aprobar/{idViaje}?idPasajero={id}&idSolicitud={id}`**
  * **Qué hace:** El conductor aprueba la solicitud de un pasajero y le confirma su plaza en el viaje.
* **`PUT /api/solicitudes/aceptar/{idViaje}?idSolicitud={id}`**
  * **Qué hace:** El usuario invitado acepta la invitación del conductor y pasa a ser pasajero confirmado.
* **`PUT /api/solicitudes/aceptar-alternativa/{idViaje}?idSolicitud={id}`**
  * **Qué hace:** El pasajero acepta el punto de recogida alternativo que le propuso el conductor y confirma su reserva.
* **`PUT /api/solicitudes/cancelar/{idViaje}?idPasajero={id}&idSolicitud={id}&soloPendiente={bool}`**
  * **Qué hace:** Cancela una reserva confirmada o retira/rechaza una solicitud o invitación pendiente. Si queda un hueco libre y el viaje aún no ha salido, ofrece automáticamente la plaza al siguiente en la lista de espera.
* **`POST /api/solicitudes/viaje/{idViaje}/espera`**
  * **Qué hace:** Apunta (o reactiva) al usuario actual en la lista de espera de un viaje completo.
* **`PUT /api/solicitudes/viaje/{idViaje}/cancelar`**
  * **Qué hace:** Permite al conductor cancelar el viaje completo. Cancela todas las reservas, solicitudes y lista de espera, y notifica a todos los afectados.
* **`POST /api/solicitudes/viaje/{idViaje}/mensaje/{destino}`**
  * **Qué hace:** Envía un aviso rápido de texto (máx. 450 caracteres) entre el conductor y un pasajero confirmado del viaje.

---

## 7. Lista de Espera (`api/listaespera`) **[Requiere sesión]**

Gestión de la cola de usuarios interesados en un viaje cuyas plazas ya están cubiertas.

* **`GET /api/listaespera/viaje/{idViaje}`**
  * **Qué hace:** Muestra quién está en espera para ese viaje. Si consulta el conductor, ve toda la cola; si consulta un alumno, solo ve su propia entrada.
* **`DELETE /api/listaespera/viaje/{idViaje}/usuario/{idUsuario}?idConductor={id}`**
  * **Qué hace:** Permite al conductor quitar a un usuario de la lista de espera (pasa su estado a `CANCELADA`).
* **`POST /api/listaespera/alta?idViaje={id}&idUsuario={id}`**
  * **Qué hace:** Apunta al usuario en la lista de espera del viaje, siempre que el viaje no haya salido todavía, esté lleno y el usuario no tenga ya reserva ni solicitud activa.

---

## 8. Chat (`api/chat`) **[Requiere sesión]**

Mensajería privada entre conductor y pasajero para coordinar los detalles del viaje.

* **`GET /api/chat`**
  * **Qué hace:** Devuelve la lista de conversaciones activas del usuario.
* **`GET /api/chat/pendientes`**
  * **Qué hace:** Indica cuántos mensajes sin leer tiene el usuario en total.
* **`POST /api/chat/abrir`**
  * **Qué hace:** Abre una conversación existente o crea una nueva entre dos usuarios (`Pareja`).
  * **Respuestas:** `200 OK` con el ID de la conversación, o `403 Forbidden` si no tienes permiso para abrir ese chat.
* **`GET /api/chat/{id}/participantes`**
  * **Qué hace:** Devuelve quiénes están en esa conversación (ID, nombre y si cada uno es el conductor).
* **`GET /api/chat/{id}/mensajes?antes={idMensaje}`**
  * **Qué hace:** Carga los últimos 40 mensajes de la conversación. Si pasas el parámetro opcional `antes`, trae los 40 anteriores a ese mensaje (útil para hacer scroll hacia arriba).
* **`POST /api/chat/{id}/mensajes`**
  * **Qué hace:** Envía un nuevo mensaje (`EnviarMensaje`) a la conversación.
* **`PUT /api/chat/{id}/leidos/{hasta}`**
  * **Qué hace:** Marca los mensajes de ese chat como leídos hasta el ID indicado (`hasta`). Devuelve `204 No Content`.

---

## 9. Notificaciones (`api/notificaciones`) **[Requiere sesión]**

Bandeja de avisos internos y suscripciones a notificaciones push del navegador ante cambios en viajes o solicitudes.

* **`GET /api/notificaciones`**
  * **Qué hace:** Devuelve las últimas 100 notificaciones del usuario, cuántas tiene sin leer y la clave pública VAPID para suscribirse al servicio push.
* **`PUT /api/notificaciones/leidas/{id?}`**
  * **Qué hace:** Si pasas un `id`, marca esa notificación como leída; si no pasas ninguno, marca todas como leídas.
* **`DELETE /api/notificaciones/{id}`**
  * **Qué hace:** Borra una notificación concreta del usuario.
* **`POST /api/notificaciones/push`**
  * **Qué hace:** Registra el dispositivo o navegador del usuario para recibir notificaciones push.
* **`POST /api/notificaciones/push/baja`**
  * **Qué hace:** Da de baja la suscripción push de ese dispositivo.

---

## 10. Direcciones (`api/direcciones`) **[Requiere sesión]**

Servicio auxiliar de geolocalización para traducir puntos seleccionados en el mapa a direcciones legibles.

* **`POST /api/direcciones/inversa`**
  * **Qué hace:** Recibe unas coordenadas (`PuntoRecogidaDto`: latitud y longitud) y devuelve una dirección limpia en español (`{ direccion }`). Usa caché en memoria durante 6 horas para no saturar el servicio externo (Nominatim).
  * **Errores comunes:** `429` si hay demasiadas peticiones seguidas o `503` si falla la conexión con el mapa.
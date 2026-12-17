# Documentación del Módulo de Grupos y Comunidad — TajaRide

## ¿Qué hace esta parte?
Permite que los alumnos creen equipos para eventos que admiten grupos (por ejemplo, un Hackathon o un torneo de fútbol), ver los grupos que ya existen, pedir unirse a uno y que el creador acepte o rechace a la gente.

Hay **3 pantallas**:
- **`/grupos`**: muestra todos los grupos de todos los eventos.
- **`/grupos-evento/:idEvento`**: muestra solo los grupos de un evento concreto y tiene el formulario para crear un grupo nuevo.
- **`/detalle-grupo/:idGrupo`**: muestra la ficha completa del grupo (datos del evento, quién lo creó, los miembros, las solicitudes pendientes si eres el creador y los botones para unirte, salir o borrar el grupo).

---

## 1. Base de datos (SQL Server)
Mi módulo usa dos tablas principales:

- **`GRUPOS`**: guarda los datos básicos de cada grupo (el id, a qué evento pertenece, cómo se llama el grupo, cuántas personas caben como máximo y qué usuario lo creó).
- **`MIEMBROSGRUPO`**: guarda quién está metido en cada grupo y en qué estado se encuentra:
  - **`'ACEPTADO'`**: ya forma parte del grupo (el creador entra así automáticamente nada más crearlo).
  - **`'PENDIENTE'`**: ha pedido unirse y está esperando a que el creador le acepte o le rechace.

---

## 2. Backend (.NET / C#)
El backend es la parte que habla con SQL Server y le manda los datos a Angular. En mi parte solo hay 4 archivos clave:

- **`GrupoTajamar.cs`**: es el molde de la tabla `GRUPOS` en C#. Solo tiene las columnas (`IdGrupo`, `IdEvento`, `NombreGrupo`, `TamanoGrupo`, `IdUsuario`).
- **`MiembroGrupo.cs`**: es el molde de la tabla `MIEMBROSGRUPO` (`IdMiembro`, `IdGrupo`, `IdUsuario`, `Estado`).
- **`TajaRideContext.cs`**: es el puente con SQL Server. En `OnModelCreating` dejamos escritas a mano las relaciones (claves foráneas) entre `MIEMBROSGRUPO`, `GRUPOS` y `USUARIOSTAJAMAR` para que Entity Framework sepa en qué orden borrar los datos. Además, usa `Personas` para sacar el nombre, apellidos y foto respetando la privacidad del perfil.
- **`GruposController.cs`**: es el cerebro de mi módulo (ruta base `/api/grupos`). Tiene todas las rutas que llama Angular:

| Método | Ruta | ¿Qué hace? |
| :--- | :--- | :--- |
| `GET` | `/api/grupos` | Saca **todos** los grupos de todos los eventos con sus datos y miembros. |
| `GET` | `/api/grupos/evento/{idEvento}` | Saca solo los grupos de un evento concreto (si no existe el evento, devuelve `404`). |
| `GET` | `/api/grupos/{idGrupo}` | Saca la ficha de un solo grupo por su ID (si no existe, devuelve `404`). |
| `POST` | `/api/grupos` | Crea un grupo nuevo y mete al creador como `'ACEPTADO'`. Antes comprueba que el evento exista, que permita grupos (`GrupoEvento = 1`), que quepan mínimo 2 personas y que el usuario exista. |
| `POST` | `/api/grupos/{idGrupo}/unirse` | Guarda una petición en estado `'PENDIENTE'`. Antes comprueba que no seas el creador, que no estés ya dentro, que no hayas pedido unirte antes y que queden plazas libres. |
| `PUT` | `/api/grupos/{idGrupo}/solicitudes/{idUsuario}/responder` | Solo puede usarlo el creador (`403` si intenta otro). Si manda `"aceptar"`, comprueba si hay sitio y lo pasa a `'ACEPTADO'`. Si manda `"rechazar"`, borra la solicitud. |
| `DELETE` | `/api/grupos/{idGrupo}/abandonar/{idUsuario}` | Si sale un miembro normal, se borra solo su fila. Si sale el creador, primero se borran todos los miembros y luego se borra el grupo entero. |

Además, dentro de `GruposController.cs` hay un método privado de ayuda llamado **`ConstruirDtoGrupo`** que juntan los datos del grupo, el evento, el creador, los miembros aceptados, las solicitudes pendientes y las plazas libres para no repetir ese código en cada ruta.

---

## 3. Frontend (Angular)
Es la parte visual que ve el usuario en el navegador:

- **`grupo.model.ts`**: define cómo llegan los datos de un grupo y sus miembros desde la API.
- **`grupos.service.ts`**: hace las llamadas HTTP al backend (`http://localhost:5163/api/grupos`).
- **`sesion-usuario.service.ts`**: lee el `token` que guarda el login en `sessionStorage` y llama a la API de Tajamar (`GET api/Usuarios/Perfil`) con ese token para saber qué `idUsuario` está conectado.
- **`lista-grupos` (`.ts` y `.html`)**: pinta las tarjetas de los grupos, el contador de plazas libres, el formulario para crear un grupo nuevo y las solicitudes pendientes inline si eres el creador.
- **`detalle-grupo` (`.ts` y `.html`)**: pinta la ficha completa del grupo con los datos del evento, pone una etiqueta a quién es el **Creador** y a quién eres **Tú**, y muestra los botones para aceptar o rechazar solicitudes.

### Cómo cambian los botones según quién seas
- Si **no has iniciado sesión**: te sale un aviso y no te deja crear ni unirte a grupos.
- Si eres el **creador**: ves las solicitudes pendientes con botones para aceptar o rechazar, y tu botón principal es **Eliminar grupo**.
- Si **ya estás dentro** (aceptado): ves el botón **Abandonar grupo**.
- Si **ya pediste unirte**: el botón cambia a **Solicitud pendiente** (amarillo y deshabilitado) para que no puedas volver a pulsarlo por error.
- Si **no estás dentro y hay sitio**: ves el botón **Solicitar unirse**.
# Documentación de Login y Perfil — TajaRide

---

## 1. Módulo de Inicio de Sesión (`Login`)

### ¿Qué hace esta parte?
Permite que los alumnos y usuarios de Tajamar entren en la aplicación usando su cuenta institucional (`@tajamar365.com`), recordando el correo si lo desean y redirigiendo al usuario a `/inicio` o a un viaje pendiente (`/viajes?viaje=...`). También incluye dos diálogos (`<dialog>`) con información sobre cómo funciona TajaRide y cómo recuperar la contraseña.

### Base de datos (SQL Server)
Consulta la información de acceso del usuario en la tabla **`USUARIOSTAJAMAR`** (identificador de usuario, nombre, apellidos, correo electrónico, estado de la cuenta, imagen, contraseña y rol), vinculada con **`ROLESCHARLASTAJAMAR`** y **`CURSOSTAJAMAR`** a través de **`CURSOSUSUARIOSTAJAMAR`**.

### Backend (.NET / C#)
- **`UsuariosController.cs`** (`/api/usuarios`): expone rutas de consulta y prueba (`GET /api/usuarios` y `GET /api/usuarios/prueba`), mientras que los endpoints protegidos (`[Authorize]`) identifican al usuario autenticado mediante el token y los claims de sesión (`ClaimTypes.NameIdentifier`).

### Frontend (Angular)
- **`login.html`**: pinta el formulario de acceso con campo de usuario/correo (mostrando `@tajamar365.com` mientras no haya arroba), campo de contraseña con botón para mostrar/ocultar, casilla **Recordar correo**, botón de envío y los diálogos de ayuda y recuperación de contraseña.
- **`login.ts`**: valida que el identificador sea válido, gestiona los estados de carga y los mensajes de error (credenciales incorrectas, sin conexión o perfil no disponible), guarda el correo en `localStorage` si se activa recordar y redirige tras iniciar sesión.

---

## 2. Módulo de Perfil (`Perfil`)

### ¿Qué hace esta parte?
Muestra la ficha personal del usuario conectado junto con su resumen de actividad en viajes (total realizados, como conductor y como pasajero), su información personal (correo, curso y localidad) y sus preferencias de viaje. Además, permite editar el perfil, cambiar o quitar la foto y ajustar las preferencias de viaje, notificaciones y privacidad desde una ventana modal.

### Base de datos (SQL Server)
- **`USUARIOSTAJAMAR`**, **`ROLESCHARLASTAJAMAR`**, **`CURSOSTAJAMAR`** y **`CURSOSUSUARIOSTAJAMAR`**: aportan los datos base de la cuenta, rol y curso del usuario.
- **`VIAJES`**, **`COCHEUSUARIO`** y **`PASAJEROS`**: permiten calcular los viajes realizados en total, como conductor y como pasajero.
- **Datos de perfil**: almacenan localidad, descripción, preferencias de viaje, categorías de avisos y ajustes de visibilidad.

### Backend (.NET / C#)
La gestión del perfil se expone en **`PerfilController.cs`** bajo la ruta base `/api/perfil` (requiere sesión iniciada):

| Método | Ruta | ¿Qué hace? |
| :--- | :--- | :--- |
| `GET` | `/api/perfil` | Devuelve el perfil del usuario autenticado junto con el contador de viajes (`total`, `conductor` y `pasajero`). |
| `GET` | `/api/perfil/{id}` | Devuelve la ficha pública de otro usuario aplicando su visibilidad configurada (o su propio perfil si coincide el ID). |
| `PUT` | `/api/perfil` | Guarda los cambios del perfil (`Localidad`, `Descripcion`, `Preferencias`, `Avisos`, `Visibilidad`, `Foto` o `QuitarFoto`), impidiendo combinar conversar y viajar en silencio y procesando imágenes JPG/PNG de hasta 2 MB y 12 megapíxeles. |

### Frontend (Angular)
- **`perfil.html`**: muestra la tarjeta personal con avatar, nombre, rol, estado de cuenta, descripción, accesos rápidos a **Notificaciones** y **Privacidad**, las estadísticas de viajes, la información personal, las etiquetas de preferencias y el `<dialog>` de edición con interruptores y selector de foto.
- **`perfil.ts`**: carga los datos del usuario y del perfil al iniciar (`ngOnInit`), abre la ventana modal según la sección (`perfil`, `preferencias`, `avisos` o `visibilidad`), evita marcar a la vez conversar y viajar en silencio, valida imágenes JPG/PNG de hasta 2 MB con vista previa y guarda los cambios.

---

### Cómo cambian los elementos según el rol o el estado en estas pantallas
- **En `Login`**:
  - Si el campo de correo no contiene `@`, se muestra el sufijo `@tajamar365.com` junto al input.
  - Durante el envío se bloquea el botón de acceso y, si ocurre un error, aparece un mensaje de alerta explicando el motivo.
- **En `Perfil`**:
  - Si no hay preferencias configuradas, aparece un mensaje y el botón **Configurar preferencias**; si existen, se muestran las etiquetas activas.
  - Si hay foto propia o se ha elegido una nueva (y no se ha marcado quitarla), se muestra el botón **Quitar foto propia**; si falta la foto o falla su carga, se muestran las iniciales.
  - Mientras se guardan los cambios en la modal, los controles quedan deshabilitados para evitar envíos dobles.
# Inicio de sesión (Login)

Este documento explica cómo funciona el acceso de usuarios en la aplicación desde el lado del cliente (`Login` / `app-login`) y qué ocurre al iniciar sesión.

## Qué hace el componente

La pantalla de inicio de sesión permite entrar en TajaRide usando una cuenta del dominio `@tajamar365.com`. El usuario puede escribir su nombre de usuario solo (por ejemplo, `juan.perez`) o el correo completo; el componente se encarga de normalizarlo y añadir `@tajamar365.com` si hace falta.

### Funciones principales

* **Recordar correo:** Si se activa la opción de recordar, guarda el nombre de usuario en `localStorage` bajo la clave `tajaride.correo` y lo recupera al volver a abrir la pantalla. Si el navegador bloquea el almacenamiento local, no impide iniciar sesión.
* **Validación del correo:** Comprueba que haya un identificador válido antes de enviar nada. Si el formato no encaja, muestra un aviso pidiendo un usuario o un correo terminado en `@tajamar365.com`.
* **Envío de credenciales:** Llama a `AuthService.iniciarSesionAsync(correoCompleto, password)` evitando envíos duplicados mientras haya una petición en curso (`cargando`).
* **Redirección tras entrar:** Revisa si quedó alguna navegación pendiente en `sessionStorage`:
  * Si hay `chatPendiente`, lleva a `/chat` con el parámetro `id`.
  * Si hay `viajePendiente`, lleva a `/viajes` con el parámetro `viaje`.
  * Si no hay nada pendiente, lleva a `/inicio`.
* **Mensajes de error:** Traduce los fallos habituales a mensajes claros para el usuario (credenciales incorrectas en `401`, problemas de red cuando el estado es `0`, perfil no disponible tras autenticar o un error genérico si algo más falla).
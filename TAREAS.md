
# TajaRide — Reparto de tareas

## Organización del equipo

El proyecto TajaRide se desarrollará entre 4 integrantes, dividiendo las funcionalidades principales en módulos independientes para facilitar el desarrollo, la organización y la posterior integración.

Cada integrante será responsable de desarrollar su módulo tanto en **Backend (C#)** como en **Frontend (Angular)**, además de realizar las pruebas correspondientes.

---

## Persona 1 — Eventos y asistencia

Responsable de la gestión de eventos de Tajamar y de la participación de los usuarios.

### Backend (C#)
- Crear endpoints para consultar los eventos.
- Obtener información detallada de un evento.
- Apuntarse a un evento.
- Cancelar la asistencia a un evento.
- Consultar el número de asistentes.
- Gestionar la relación entre usuarios y eventos.

### Frontend (Angular)
- Página de listado de eventos.
- Calendario de próximos eventos.
- Vista de detalle de cada evento.
- Botón para apuntarse o desapuntarse.
- Mostrar el número de asistentes.
- Filtros para buscar eventos.

### Base de datos
- Eventos.
- Usuarios.
- Asistencias a eventos.

### Responsabilidades adicionales
- Colaborar en la integración y pruebas de los endpoints.
- Comprobar el correcto funcionamiento del módulo de eventos.

---

## Persona 2 — Grupos y comunidad

Responsable de la creación y gestión de grupos de alumnos para asistir juntos a eventos.

### Backend (C#)
- Crear grupos asociados a eventos.
- Consultar los grupos disponibles para un evento.
- Unirse a un grupo.
- Abandonar un grupo.
- Consultar los integrantes de un grupo.
- Gestionar el creador del grupo.
- Gestionar el límite de integrantes, si se implementa.

### Frontend (Angular)
- Listado de grupos disponibles para cada evento.
- Formulario para crear grupos.
- Vista de detalle de los grupos.
- Botón para unirse o abandonar un grupo.
- Mostrar los integrantes de cada grupo.
- Mostrar el creador del grupo.

### Base de datos
- Grupos.
- Miembros de grupos.
- Relación entre grupos y eventos.

### Responsabilidades adicionales
- Desarrollar componentes compartidos de frontend.
- Colaborar en el diseño visual y los estilos comunes de la aplicación.
- Comprobar el correcto funcionamiento del módulo de grupos.

---

## Persona 3 — Viajes compartidos y reservas

Responsable de la funcionalidad principal de movilidad compartida.

### Backend (C#)
- Publicar viajes.
- Consultar viajes disponibles.
- Buscar viajes por evento, destino o fecha.
- Reservar plazas en un viaje.
- Cancelar reservas.
- Gestionar el número de plazas disponibles.
- Consultar información del conductor.
- Consultar los pasajeros de un viaje.

### Frontend (Angular)
- Listado de viajes disponibles.
- Formulario para publicar un viaje.
- Vista de detalle del viaje.
- Formulario para reservar plazas.
- Mostrar plazas disponibles.
- Mostrar información del conductor.
- Mostrar pasajeros del viaje.
- Permitir cancelar reservas.

### Base de datos
- Viajes.
- Reservas de viajes.
- Vehículos (si se decide crear una entidad independiente).

### Responsabilidades adicionales
- Realizar pruebas del sistema de reservas.
- Comprobar que no se puedan reservar más plazas de las disponibles.
- Comprobar el correcto funcionamiento del módulo de viajes.

---

## Persona 4 — Lista de espera, trayectos recurrentes e infraestructura

Responsable de las funcionalidades complementarias de movilidad y de la configuración de infraestructura del proyecto.

### Backend (C#)
- Apuntarse a la lista de espera de un viaje completo.
- Salir de la lista de espera.
- Consultar la lista de espera de un viaje.
- Gestionar la incorporación de usuarios cuando se libere una plaza.
- Crear trayectos recurrentes.
- Consultar trayectos recurrentes.
- Gestionar horarios y días de recurrencia.
- Gestionar desplazamientos habituales de ida y vuelta.

### Frontend (Angular)
- Mostrar la lista de espera de un viaje.
- Permitir apuntarse o salir de la lista de espera.
- Mostrar la posición del usuario en la lista.
- Formulario para crear trayectos recurrentes.
- Vista de trayectos habituales.
- Gestión de horarios de ida y vuelta.

### Base de datos
- Lista de espera.
- Trayectos recurrentes.
- Horarios y días de recurrencia.

### Infraestructura y documentación
- Configuración inicial de Docker.
- Configuración de Docker Compose.
- Configuración de variables de entorno.
- Documentación de instalación y ejecución.
- Actualización del README.
- Coordinación de la integración de los módulos.
- Pruebas generales de funcionamiento.

---

## Resumen del reparto

| Integrante | Módulo | Backend | Frontend | Responsabilidades adicionales |
|---|---|---|---|---|
| Persona 1 | Eventos | Eventos y asistencias | Calendario, listado y detalle | Integración y pruebas de endpoints |
| Persona 2 | Grupos | Grupos y miembros | Creación y gestión de grupos | Componentes compartidos y diseño |
| Persona 3 | Viajes | Viajes y reservas | Publicación, búsqueda y reservas | Pruebas de reservas |
| Persona 4 | Movilidad complementaria | Lista de espera y recurrencia | Lista de espera y trayectos recurrentes | Docker, documentación e integración |

---

## Organización del desarrollo

### Trabajo inicial conjunto

Antes de comenzar el desarrollo individual, todos los integrantes deberán acordar:

- Estructura del proyecto Angular.
- Estructura del backend C#.
- Convenciones de nombres.
- Formato de los endpoints.
- Modelos y DTOs comunes.
- Sistema de autenticación y gestión de usuarios.
- Organización del repositorio Git.
- Integración con la base de datos proporcionada y coordinada por Paco.

### Organización de ramas Git

Se utilizará una rama principal `main` y ramas individuales para cada módulo.

```text
main
├── feature/eventos
├── feature/grupos
├── feature/viajes
└── feature/movilidad
```

Cada integrante trabajará en su rama y realizará Pull Requests a `main` para integrar y revisar los cambios.

### Estructura propuesta del frontend

```text
src/app/
├── core/
│   ├── services/
│   ├── models/
│   └── guards/
├── shared/
│   ├── components/
│   └── pipes/
└── features/
    ├── eventos/
    ├── grupos/
    ├── viajes/
    └── movilidad/
```

### Endpoints propuestos

```text
/api/eventos
/api/grupos
/api/viajes
/api/reservas
/api/lista-espera
/api/trayectos-recurrentes
```

Los endpoints definitivos se acordarán entre los integrantes para mantener una estructura coherente y facilitar la integración entre frontend y backend.

---

## Fase final — Integración y pruebas

Una vez terminados los módulos individuales, todos los integrantes participarán en:

- Integración de frontend y backend.
- Pruebas de los endpoints.
- Pruebas de navegación entre módulos.
- Comprobación de funcionalidades completas.
- Corrección de errores.
- Pruebas de despliegue mediante Docker.
- Revisión de documentación.
- Preparación de la entrega final.

---

## Objetivo del reparto

El objetivo de esta división es que cada integrante tenga un módulo funcional e independiente, participando tanto en backend como en frontend, y que las responsabilidades adicionales permitan equilibrar el trabajo y facilitar la integración final del proyecto.

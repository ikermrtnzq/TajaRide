# TajaRide - Documentación de Docker

Este documento describe cómo construir y ejecutar el frontend y el backend de TajaRide con Docker Compose. La base de datos SQL Server se ejecuta fuera de los contenedores.

## Servicios

| Servicio | Tecnología | Puerto local | Función |
|---|---|---:|---|
| `frontend` | Angular servido con Nginx | 4200 | Interfaz web |
| `backend` | API ASP.NET Core | 5163 | API de la aplicación |

El frontend está disponible en `http://localhost:4200` y la API en `http://localhost:5163`. El backend escucha en el puerto `8080` dentro de su contenedor; el frontend sirve la aplicación en el puerto `80`.

## Requisitos

- Docker Desktop instalado y en ejecución.
- SQL Server accesible desde Docker.
- Credenciales de un usuario de SQL Server con acceso a la base de datos de TajaRide.

## Configuración

1. Copia `PROYECTO/.env.example` y crea el archivo `PROYECTO/.env`.
2. Configura los valores de conexión:

   | Variable | Descripción |
   |---|---|
   | `DB_SERVER` | Servidor y puerto de SQL Server. Para SQL Server instalado en el mismo ordenador, usa `host.docker.internal,1433`. |
   | `DB_NAME` | Nombre de la base de datos. El valor de ejemplo es `TajaRide`. |
   | `DB_USER` | Usuario de SQL Server. |
   | `DB_PASSWORD` | Contraseña de ese usuario. |

El archivo `.env` no debe subirse al repositorio, ya que puede contener credenciales. Está excluido mediante `.gitignore`.

## Arranque

Desde una terminal, sitúate en la carpeta `PROYECTO` y ejecuta:

```sh
docker compose up --build
```

Docker Compose construye las imágenes del backend y el frontend y arranca ambos servicios. La opción `--build` vuelve a construir las imágenes para incluir los cambios más recientes.

Para arrancar los servicios en segundo plano:

```sh
docker compose up --build -d
```

## Comprobación y registros

- Abre `http://localhost:4200` para acceder a la aplicación.
- La API está publicada en `http://localhost:5163`.
- Para consultar el estado de los servicios:

  ```sh
  docker compose ps
  ```

- Para seguir los registros de los servicios:

  ```sh
  docker compose logs -f
  ```

  Para consultar un servicio concreto, añade `backend` o `frontend` al comando, por ejemplo `docker compose logs -f backend`.

## Parada

Desde la carpeta `PROYECTO`, ejecuta:

```sh
docker compose down
```

Esto detiene y elimina los contenedores de la aplicación. No elimina ni administra la base de datos SQL Server, que se ejecuta fuera de Docker.

## Construcción de imágenes

- **Backend:** el Dockerfile restaura y publica la API en modo `Release`, y ejecuta la aplicación con la imagen de ASP.NET Core.
- **Frontend:** el Dockerfile instala las dependencias con `npm ci`, genera la aplicación Angular y sirve los archivos compilados con Nginx.


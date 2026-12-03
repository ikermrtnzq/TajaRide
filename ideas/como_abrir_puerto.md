# Configurar SQL Server y el backend de TajaRide en local

Esta guía explica cómo configurar el entorno local para poder ejecutar TajaRide desde cada ordenador.

Cada desarrollador tendrá su propia base de datos SQL Server y ejecutará el backend en su propio equipo.

## 1. Comprobar SQL Server

1. Abrir SQL Server Management Studio (SSMS).
2. Conectarse a la instancia local de SQL Server.
3. Comprobar que existe la base de datos `TajaRide`.
4. Si todavía no existe, ejecutar el script SQL del proyecto para crear la base de datos y sus tablas.

## 2. Habilitar TCP/IP

1. Abrir **SQL Server Configuration Manager**.
2. Entrar en `SQL Server Network Configuration`.
3. Seleccionar `Protocols for DEVELOPER` (o el nombre de la instancia que tenga cada uno).
4. Buscar `TCP/IP`.
5. Si está deshabilitado, hacer clic derecho y seleccionar `Enable`.

## 3. Configurar el puerto 1433

1. Hacer doble clic en `TCP/IP`.
2. Abrir la pestaña `IP Addresses`.
3. Bajar hasta el apartado `IPAll`.
4. Dejar vacío `TCP Dynamic Ports`.
5. Escribir `1433` en `TCP Port`.
6. Pulsar `Apply` y `OK`.

Así configuramos SQL Server para que utilice el puerto TCP 1433.

**Nota:** si el puerto 1433 ya está ocupado por otra instancia, se debe elegir otro puerto libre y utilizar ese mismo en la cadena de conexión.

## 4. Reiniciar SQL Server

1. Entrar en `SQL Server Services`.
2. Buscar `SQL Server (DEVELOPER)` o el nombre de su instancia.
3. Hacer clic derecho.
4. Seleccionar `Restart`.

## 5. Comprobar que el puerto funciona

Abrir PowerShell y ejecutar:

```powershell
netstat -ano | findstr :1433
```

Debería aparecer una línea con el estado `LISTENING`.

Después ejecutar:

```powershell
Test-NetConnection localhost -Port 1433
```

Comprobar que aparece:

```text
TcpTestSucceeded : True
```

Esto indica que SQL Server acepta conexiones TCP en el puerto configurado.

## 6. Configurar la conexión del backend

Una vez descargado el proyecto desde Git, entrar en la carpeta del backend:

```powershell
cd ruta\del\proyecto\tajaride.backend
```

Configurar la cadena de conexión mediante User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:TajaRideDb" "Server=localhost,1433;Database=TajaRide;User ID=sa;Password=TU_CONTRASEÑA;Encrypt=True;TrustServerCertificate=True;"
```

Sustituir `TU_CONTRASEÑA` por la contraseña configurada en el SQL Server local de cada desarrollador.

Esta configuración es individual y no se sube a Git.

## 7. Ejecutar el backend

Desde la carpeta del backend, ejecutar:

```powershell
dotnet restore
dotnet build
dotnet run
```

Cuando arranque correctamente, aparecerá una dirección similar a:

```text
Now listening on: http://localhost:5163
```

Cada desarrollador puede tener un puerto diferente para el backend.

## 8. Comprobar la conexión

Abrir el navegador y entrar en:

```text
http://localhost:5163/api/conexion
```

Si todo está correctamente configurado, aparecerá:

```text
Conexión con SQL DEVELOPER correcta
```

Esto confirma que el backend local puede conectarse a su propia base de datos SQL Server.

## Resumen

Cada desarrollador necesita:

- SQL Server instalado y funcionando.
- La base de datos `TajaRide` creada en su ordenador.
- TCP/IP habilitado.
- Un puerto TCP configurado para SQL Server (1433, si está libre).
- Su propia cadena de conexión mediante User Secrets.
- El backend descargado desde Git y ejecutándose en local.

**Importante:** no hace falta abrir el puerto en el router ni crear una regla de entrada en el firewall para ejecutar el backend y SQL Server en el mismo ordenador. Solo sería necesario revisar el firewall si se quieren permitir conexiones desde otros dispositivos.
# Reto Atlantic - Eventos

Proyecto para dar de alta eventos (conciertos, ferias, etc.) con sus zonas de entradas. Backend en .NET 8 con DDD, Clean Architecture y CQRS; frontend en React. Persistencia en SQL Server, caché en Redis y mensajería con RabbitMQ.

## Qué necesitas

- .NET 8 SDK  
- Node 18+ (solo si vas a correr el front en local)  
- Podman o Docker para la infra

## Cómo lo pongo en marcha

Puedes hacerlo de dos maneras: **todo con Compose** (un solo comando y listo) o **solo la infra en contenedores** y tú arrancas la API, el worker y el front a mano.

---

### Opción A: Todo con Compose

Necesitas Podman Compose (o el plugin `podman compose` si tienes Podman 4+).

**Levantar todo.** Desde la carpeta `podman`:

```powershell
cd podman
.\run-apps.ps1
```

(O `podman compose up -d --build`). Eso levanta SQL, RabbitMQ, Redis, la API, el worker y el frontend. Dale unos segundos a que SQL arranque.

**La primera vez: crear las tablas.** Las migraciones crean Events, Zones y OutboxMessages. Desde la raíz del repo:

```powershell
cd src/services/EventService/EventService.Api
dotnet ef database update --project ..\EventService.Infrastructure\EventService.Infrastructure.csproj
```

Si la API no apunta al SQL del compose, en la connection string usa `Server=localhost,1433` y contraseña `reto2026!`.

**Abrir en el navegador:** frontend en http://localhost:3000, API y Swagger en http://localhost:8080. El token de prueba lo tienes en GET http://localhost:8080/api/demotoken (el front lo pide solo si hace falta). RabbitMQ UI: http://localhost:15672 (guest/guest).

Más detalle en **podman/README-PODMAN.md**.

---

### Opción B: Infra en contenedores, apps en tu PC

Aquí solo levantas SQL, RabbitMQ y Redis. La API, el worker y el front los corres tú.

**Levantar la infra.** En la raíz del repo:

- **Windows:** `.\podman\run-infra.ps1` (o desde `podman` ejecuta `run-infra.cmd`)
- **Linux / macOS:** `chmod +x podman/run-infra.sh` y luego `./podman/run-infra.sh`

Quedan SQL en 1433, RabbitMQ en 5672 (y la UI en http://localhost:15672), Redis en 6379.

**Crear las tablas (solo la primera vez).** En Visual Studio, Consola del Administrador de paquetes NuGet, proyecto predeterminado **EventService.Infrastructure**:

```powershell
Update-Database
```

O por CLI: `cd src/services/EventService/EventService.Api` y después `dotnet ef database update --project ..\EventService.Infrastructure\EventService.Infrastructure.csproj`.

**Arrancar API, worker y frontend.** Tres terminales:

- API: `cd src/services/EventService/EventService.Api` → `dotnet run`  
- Worker: `cd src/services/NotificationService/NotificationService.Worker` → `dotnet run`  
- Frontend: `cd frontend/event-ui` → `npm install` y `npm run dev`

Entras por la API en http://localhost:5000 (o el puerto que salga en consola), Swagger en /swagger, frontend en http://localhost:5173. Para crear eventos hace falta token Admin: GET `/api/demotoken`; el front lo pide solo si no tiene uno en `.env`.

---

## Más información

- [docs/architecture.md](docs/architecture.md) — cómo está montado el backend y los flujos  
- [frontend/event-ui/README.md](frontend/event-ui/README.md) — front y `.env`

# Arquitectura - Reto Atlantic

## Qué hay aquí

Un sistema para dar de alta eventos (conciertos, ferias, etc.) y sus zonas de entradas. Hay una API que crea y lista esos eventos, y un worker que se entera cuando se crea uno y puede enviar notificaciones. Todo apoyado en DDD, Clean Architecture y CQRS, con SQL Server, Redis y RabbitMQ en contenedores.

## Cómo está organizado el código

### EventService (la API)

La API está dividida en capas claras:

- **Api**: Lo que ve el mundo exterior: controllers REST, JWT, Swagger y los modelos de las peticiones. Nada de lógica de negocio.
- **Application**: Aquí vive el CQRS con MediatR. Los comandos (por ejemplo crear un evento) y las queries (listar eventos) se validan con FluentValidation y hablan con el dominio a través de interfaces: repositorio, unidad de trabajo, caché, etc.
- **Domain**: El corazón del negocio. El agregado `Event` con sus `Zone` y las reglas que no queremos que se dispersen por el resto del código.
- **Infrastructure**: Todo lo técnico: base de datos con EF Core, Redis para la caché, MassTransit para hablar con RabbitMQ, y las implementaciones concretas de esos repositorios y servicios.

### NotificationService (el worker)

Es el proceso que escucha la cola y reacciona cuando se crea un evento:

- **Worker**: El host que arranca y conecta MassTransit con RabbitMQ y registra el consumer.
- **Infrastructure**: El consumer que recibe `EventCreated`, una base de datos con la tabla `ProcessedMessages` para no procesar dos veces el mismo mensaje (idempotencia por `MessageId`).

### Building Blocks

Carpetas compartidas entre servicios: contratos del mensaje `EventCreated` y, si hace falta, utilidades comunes.

## Cómo fluye todo

**Cuando alguien crea un evento (POST):** La petición pasa por validación, se construye el agregado Event con sus zonas y se guarda en base de datos. En la misma transacción se escribe una fila en la tabla Outbox; un proceso en segundo plano lee esa tabla cada pocos segundos y publica el mensaje `EventCreated` a RabbitMQ. Así no se pierde el evento aunque RabbitMQ esté caído en ese momento. Luego se invalida la caché del listado y se devuelve el ID del evento.

**Cuando alguien pide la lista (GET):** Primero se mira Redis. Si hay datos cacheados (clave del listado, 60 segundos de vida), se devuelven. Si no, se consulta la base de datos, se guarda en Redis y se responde.

**Cuando el worker recibe un mensaje:** Intenta insertar el `MessageId` en `ProcessedMessages`. Si ya existía (clave duplicada), hace ack y no hace nada más: mensaje ya procesado. Si es nuevo, registra que lo procesó y simula el envío de la notificación.

## Infraestructura

- **SQL Server**: Dos bases, una para EventService (eventos y outbox) y otra para NotificationService (mensajes procesados).
- **Redis**: Solo para cachear la lista de eventos en el GET.
- **RabbitMQ**: Donde se publica `EventCreated` y el worker tiene su cola, con reintentos en caso de fallo.

## Seguridad

Solo quien tenga un JWT con rol `Admin` puede crear eventos (POST). El listado (GET) es público. En desarrollo se puede obtener un token de prueba con el endpoint de demo que se indica en el README.

# Event UI

Frontend en React (Vite, TypeScript y Tailwind) para dar de alta eventos: nombre, fecha, lugar y zonas con precios y capacidad.

## Qué necesitas

- Node 18 o superior  
- La API del EventService tiene que estar en marcha (si no, el front no podrá crear eventos)

## Antes de arrancar

Copia `.env.example` a `.env` y, si hace falta, cambia la URL de la API. Por ejemplo, si la API corre en el puerto 5000, deja `VITE_API_URL=http://localhost:5000`. Si usas Compose y la API va en el 8080, pon `http://localhost:8080`.

Opcionalmente puedes poner en `.env` un token de admin en `VITE_DEMO_ADMIN_TOKEN`; si no lo pones, el propio frontend pedirá uno a la API al cargar (endpoint de demo). En el README principal del repo se explica cómo obtenerlo.

## Cómo ejecutarlo

```bash
npm install
npm run dev
```

Abre en el navegador la URL que te salga en la terminal (suele ser http://localhost:5173).

## Qué hace la pantalla

En **Registrar evento** rellenas nombre, fecha, ubicación y las zonas (puedes añadir y quitar filas). La validación comprueba que no falten datos y que capacidad sea mayor que cero y precio mayor o igual que cero. Al enviar, se hace un POST a la API con el token de admin; si el token ha caducado, el front intenta obtener uno nuevo y repetir el envío.

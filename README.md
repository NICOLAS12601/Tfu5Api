# Truck & Roll 🚚 — Trabajo Final UT5/6

API REST para la gestión de pedidos de un **food truck**, con un frontend simple que la consume.
Trabajo Final de la unidad de **Patrones de Diseño y Arquitectura**, basado en el modelo de clases
de UT3 y el prototipo de UI de UT4.

## Tecnologías

- **Backend:** C# / ASP.NET Core (.NET 10), API REST con Controllers.
- **Persistencia:** repositorios en memoria (sin base de datos).
- **Documentación de API:** Swagger / OpenAPI (Swashbuckle).
- **Frontend:** HTML + CSS + JavaScript puro (sin framework). Ver `frontend/README.md`.

## Estructura del proyecto

```
Tfu5Api/
├── Models/            Entidades del dominio (Producto, Pedido, ItemPedido, Pago, Notificacion) + Enums
├── Dtos/              Objetos que viajan por HTTP (request/response), separados del dominio
├── Repositories/      Interfaces + implementaciones en memoria (Repository Pattern)
├── Services/          Lógica de negocio (Service Layer)
├── Factories/         PedidoFactory (construcción de pedidos)
├── Controllers/       Endpoints REST
├── Middleware/        Manejo centralizado de errores → códigos HTTP
├── Exceptions/        NotFoundException
├── SeedData.cs        Datos iniciales para probar
├── Program.cs         Arranque, inyección de dependencias, CORS y Swagger
├── Tfu5Api.http       Ejemplos para probar todos los endpoints
├── docs/              CASOS_DE_USO.md y COHERENCIA.md
└── frontend/          Aplicación web que consume la API
```

## Requisitos

- **.NET 10 SDK** (para el backend).
- Un navegador y, opcionalmente, Python o Node para servir el frontend.

## Cómo ejecutar el backend

```bash
dotnet restore
dotnet run
```

La API queda en **http://localhost:5083** (perfil `http` de `Properties/launchSettings.json`).

- **Swagger UI:** <http://localhost:5083/swagger>
- Al arrancar, se cargan productos de ejemplo y un pedido de demo (ver `SeedData.cs`).

## Cómo ejecutar el frontend

```bash
cd frontend
python3 -m http.server 8123
```

Abrir <http://localhost:8123>. El frontend ya apunta a `http://localhost:5083/api`. Detalles y modo
mock en `frontend/README.md`.

## Cómo probar la API

Tres formas:

1. **Swagger UI** en <http://localhost:5083/swagger> (probar cada endpoint desde el navegador).
2. **Archivo `Tfu5Api.http`** (VS Code REST Client / Rider): tiene ejemplos reales de todos los endpoints.
3. **El propio frontend**, que ejercita los casos de uso principales.

### Endpoints

| Recurso | Método | Ruta |
|---------|--------|------|
| Productos | GET / POST | `/api/productos` |
| Productos | GET / PUT / DELETE | `/api/productos/{id}` |
| Pedidos | GET / POST | `/api/pedidos` |
| Pedidos | GET | `/api/pedidos/{id}` |
| Pedidos | POST | `/api/pedidos/{id}/confirmar` |
| Pedidos | POST | `/api/pedidos/{id}/preparar` (paso opcional) |
| Pedidos | POST | `/api/pedidos/{id}/marcar-listo` (alias: `/listo`) |
| Pedidos | POST | `/api/pedidos/{id}/entregar` |
| Pedidos | POST | `/api/pedidos/{id}/cancelar` |
| Pagos | GET / POST | `/api/pagos` |
| Pagos | GET | `/api/pagos/{id}` |
| Notificaciones | GET / POST | `/api/notificaciones` |
| Notificaciones | GET | `/api/notificaciones/{id}` |
| Notificaciones | POST | `/api/notificaciones/{id}/marcar-enviada` |

### Códigos HTTP

- `200 OK` consultas y transiciones correctas · `201 Created` creaciones · `204 NoContent` borrados.
- `400 BadRequest` datos inválidos · `404 NotFound` recurso inexistente · `409 Conflict` transición
  de estado inválida · `500` error inesperado.

## Patrones de diseño usados

| Patrón | Dónde | Para qué |
|--------|-------|----------|
| **Repository** | `Repositories/` | Aísla el acceso a datos. Hoy es en memoria; cambiar a una base no afecta a los servicios. |
| **Service Layer** | `Services/` | Concentra la lógica de negocio; los controllers quedan finos. |
| **DTO** | `Dtos/` | Separa las entidades internas de lo que se expone por HTTP. |
| **State simplificado** | `Models/Pedido.cs`, `Pago.cs`, `Notificacion.cs` | Transiciones de estado con `enum` + guard clauses. Es la versión simple (no jerarquía de clases), suficiente para el alcance. |
| **Factory** | `Factories/PedidoFactory.cs` | Encapsula la creación de un `Pedido`: resuelve productos, valida disponibilidad/stock y fija los precios reales. |
| **Middleware de errores** | `Middleware/ExceptionHandlingMiddleware.cs` | Traduce las excepciones del dominio a códigos HTTP (400/404/409/500); los controllers no repiten try/catch. |

> No se forzaron más patrones. La idea fue aplicar pocos, bien justificados. En la planificación se
> evaluaron Strategy, Factory Method y Observer y se **descartaron** por no aportar valor al alcance
> (detalle honesto en `GUIA_DESARROLLO.md` y `docs/DEFENSA_TECNICA.md`).

## Casos de uso cubiertos

Gestionar productos · crear pedido · consultar pedidos · confirmar · enviar a preparar · marcar
listo · entregar · cancelar · registrar pago · consultar notificaciones. Detalle en
`docs/CASOS_DE_USO.md`. Coherencia modelo/frontend/API en `docs/COHERENCIA.md`.

## Decisiones importantes

- **Sin base de datos**: repositorios en memoria para que el proyecto se levante y se pruebe sin
  configuración. La capa de repositorio deja la puerta abierta a una base real.
- **Pago confirma el pedido**: registrar un pago aprobado pasa el pedido a `Confirmado` en un paso.
- **`marcar-listo` flexible**: acepta el pedido desde `Confirmado` o desde `EnPreparacion`, así el
  paso de preparación es opcional y el flujo `confirmar → marcar-listo` también es válido.
- **Enums como string** en el JSON, para que el frontend muestre los estados directamente.
- **Nombres de transición alineados al frontend**, para que la integración funcione sin adaptadores.

## Alcance de la UI vs. la API

El frontend cubre las pantallas de **catálogo de productos** (solo lectura), **nuevo pedido** y
**gestión de pedidos + pago**. El **ABM de productos** (`POST/PUT/DELETE /api/productos`) y las
**notificaciones** existen como API REST completa y se prueban desde **Swagger** o `Tfu5Api.http`,
pero no tienen pantalla propia en el frontend (decisión de alcance, no una falta de la API).

## Documentación adicional

- `docs/CASOS_DE_USO.md` — casos de uso (actor, descripción, endpoint, resultado) y ciclo de vida.
- `docs/COHERENCIA.md` — coherencia entre modelo, prototipo (UI) y API.
- `docs/DEFENSA_TECNICA.md` — explicación profunda del código para defensa oral.
- `docs/CHECKLIST_ENTREGA.md` — checklist final de entrega.
- `GUIA_DESARROLLO.md` — guía y convenciones de desarrollo.

## Limitaciones conocidas

- Los datos se pierden al reiniciar (son en memoria).
- No hay autenticación ni autorización (no estaba en el alcance).
- El stock se descuenta al crear un pedido y se repone al cancelarlo; no se reserva con bloqueo
  (no hay concurrencia real al ser en memoria y un solo proceso).
- No hay tests automáticos.
- El ABM de productos y las notificaciones se operan por API/Swagger, no por la UI (ver arriba).

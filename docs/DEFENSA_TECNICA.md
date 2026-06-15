# Defensa técnica del proyecto UT5/6 — Truck & Roll

Documento de apoyo para defender el código oralmente. Todo lo que dice acá **está en el código**.
Si algo no está implementado, se aclara explícitamente (no se inventan patrones).

---

## 1. Resumen del sistema

**Truck & Roll** es un backend REST para gestionar los pedidos de un *food truck*, con un frontend
simple que lo consume. El sistema permite:

- **Gestión de productos**: catálogo con precio, stock y disponibilidad (`Disponible = Activo && Stock > 0`).
- **Creación de pedidos**: el cliente elige productos y cantidades; el pedido calcula su total y
  descuenta stock.
- **Ciclo de vida de pedidos**: `PendienteDePago → Confirmado → (EnPreparacion) → Listo → Entregado`,
  con `Cancelado` como salida alternativa. Las transiciones inválidas se rechazan.
- **Pagos**: registrar un pago aprobado de un pedido pendiente lo confirma en un solo paso.
- **Notificaciones**: cuando un pedido se marca como listo, se genera una notificación para el cliente.
- **Frontend**: HTML/CSS/JS puro que consume la API REST real (con un modo *mock* opcional para demos).

---

## 2. Arquitectura general (capas)

```
Frontend (HTML/CSS/JS)
        │  HTTP/JSON (fetch)
        ▼
Controllers/     → exponen los endpoints REST, sin lógica de negocio
        ▼
Services/        → lógica de negocio y orquestación (validan, coordinan, mapean a DTO)
        ▼
Repositories/    → acceso a datos (hoy en memoria, detrás de interfaces)
        ▼
Models/          → entidades del dominio con sus reglas y transiciones de estado
```

Componentes transversales:

- **Dtos/** — objetos que viajan por HTTP (request/response), separados del dominio.
- **Factories/** — `PedidoFactory` construye un `Pedido` válido a partir del request.
- **Middleware/** — `ExceptionHandlingMiddleware` traduce excepciones a códigos HTTP.
- **Exceptions/** — `NotFoundException` para el caso "recurso inexistente".
- **Program.cs** — arranque, inyección de dependencias, CORS, Swagger, JSON.

**Por qué se separó así:** cada capa tiene una sola responsabilidad. El controller solo traduce
HTTP ↔ servicio; el servicio concentra reglas y coordina; el repositorio aísla el almacenamiento;
la entidad protege sus invariantes. Esto permite cambiar una pieza (ej: el repositorio en memoria por
una base de datos) sin tocar las demás.

---

## 3. Flujo completo de un pedido (crear pedido)

Cuando el frontend crea un pedido, pasa esto, en orden:

1. **Frontend** (`frontend/js/components/nuevoPedido.js`) arma el payload
   `{ nombreCliente, items: [{ productoId, cantidad }] }` y llama a `crearPedido()` de
   `frontend/js/api.js`, que hace `POST /api/pedidos`.
2. **Controller** (`Controllers/PedidosController.cs` → `Crear`) recibe el `CrearPedidoRequest` y
   delega en el servicio. No tiene lógica de negocio.
3. **Service** (`Services/PedidoService.cs` → `Crear`) coordina la operación.
4. **Factory** (`Factories/PedidoFactory.cs` → `Crear`):
   - Valida que haya al menos un item.
   - Por cada línea, **busca el producto** en el repositorio (`IProductoRepository.ObtenerPorId`).
     Si no existe → `NotFoundException`.
   - Valida que el producto esté **disponible** y que haya **stock suficiente** (si no →
     `ArgumentException`).
   - Crea cada `ItemPedido` con el **precio real del producto** (el cliente no decide el precio).
5. **Model** (`Models/Pedido.cs`): el constructor valida nombre de cliente e items, **calcula el
   `Total`** (`items.Sum(i => i.Subtotal)`), genera `Numero` y `CodigoQR`, y deja el estado en
   `PendienteDePago`.
6. **Persistencia**: `IPedidoRepository.Agregar` guarda el pedido y le asigna `Id`.
7. **Stock**: `PedidoService.AjustarStock(pedido, -1)` descuenta del catálogo lo consumido.
8. **DTO**: el servicio mapea la entidad a `PedidoDto` (con `ItemPedidoDto`, que agrega
   `nombreProducto`) y lo devuelve. El controller responde **201 Created**.

**Archivos concretos del flujo:**
- Controller: `Controllers/PedidosController.cs`
- Service: `Services/PedidoService.cs`
- Factory: `Factories/PedidoFactory.cs`
- Repositories: `Repositories/PedidoRepositoryInMemory.cs`, `ProductoRepositoryInMemory.cs`
- Models: `Models/Pedido.cs`, `Models/ItemPedido.cs`, `Models/Producto.cs`
- DTOs: `Dtos/PedidoDtos.cs`

---

## 4. Ciclo de vida del pedido

Estados (`Models/Enums/EstadoPedido.cs`):
`PendienteDePago`, `Confirmado`, `EnPreparacion`, `Listo`, `Entregado`, `Cancelado`.

```
                              (preparar, opcional)
                          ┌────────────────────────────┐
                          │                            ▼
PendienteDePago ─confirmar/pago→ Confirmado ─marcar-listo→ Listo ─entregar→ Entregado
        │                    │            │
        └──── cancelar ──────┴────────────┘──→ Cancelado
```

**Transiciones válidas** (definidas en `Models/Pedido.cs`):
- `Confirmar()`: solo desde `PendienteDePago`.
- `MarcarEnPreparacion()`: solo desde `Confirmado` (paso opcional).
- `MarcarListo()`: desde `Confirmado` **o** `EnPreparacion` (por eso preparar es opcional).
- `MarcarEntregado()`: solo desde `Listo`.
- `Cancelar()`: desde `PendienteDePago`, `Confirmado` o `EnPreparacion` (no se cancela algo ya
  `Listo`/`Entregado`/`Cancelado`).

**Transiciones inválidas** (ej: entregar un pedido `PendienteDePago`, cancelar uno `Entregado`):
cada método de transición empieza con un *guard clause* que verifica el estado actual; si no es
válido, lanza `InvalidOperationException`.

**Dónde se valida:** en la **propia entidad** (`Models/Pedido.cs`), no en el servicio ni en el
controller. La entidad protege sus invariantes.

**Por qué 409 Conflict:** el `ExceptionHandlingMiddleware` mapea `InvalidOperationException` a
**409 Conflict**, que es el código correcto para "la petición es válida pero choca con el estado
actual del recurso".

---

## 5. Funcionamiento de pagos

Archivos: `Models/Pago.cs`, `Services/PagoService.cs`, `Controllers/PagosController.cs`,
`Dtos/PagoDtos.cs`.

- **Cómo se registra**: `POST /api/pagos` con `{ pedidoId, medioPago }` (`CrearPagoRequest`).
- **Relación con el pedido**: un `Pago` tiene `PedidoId`; el monto **no lo manda el cliente**, se
  toma del `Total` del pedido (evita inconsistencias).
- **Validación del monto**: el constructor de `Pago` exige `monto > 0` (`ArgumentException` si no).
  Como el monto es el total del pedido (siempre > 0 porque los items tienen precio > 0), es válido.
- **Si el pedido no existe**: `PagoService.Crear` lanza `NotFoundException` → **404**.
- **Si el pago es inválido** (ej: el pedido no está `PendienteDePago`): lanza
  `InvalidOperationException` → **409**.
- **El pago confirma el pedido**: en `PagoService.Crear` se crea el `Pago`, se llama a `Aprobar()`
  (estado `Aprobado`) y luego `pedido.Confirmar()`. Así, cobrar deja el pedido `Confirmado` en un
  solo paso. Es lo natural en un food truck y lo que espera el frontend.
- El `Pago` también tiene `Rechazar()` y `Devolver()` en el modelo (transiciones de su propio
  estado), disponibles para extensión aunque el flujo actual use solo `Aprobar()`.

---

## 6. Funcionamiento de notificaciones

Archivos: `Models/Notificacion.cs`, `Services/NotificacionService.cs`,
`Controllers/NotificacionesController.cs`, `Dtos/NotificacionDtos.cs`.

- **Cuándo se crea**: automáticamente cuando un pedido pasa a `Listo`
  (`PedidoService.MarcarListo` llama a `INotificacionService.Crear` con un mensaje). También puede
  crearse manualmente vía `POST /api/notificaciones`.
- **Qué datos guarda**: `Id`, `PedidoId`, `Mensaje`, `FechaEnvio`, `Estado`
  (`Pendiente/Enviada/Fallida`).
- **Cómo se marca enviada**: `POST /api/notificaciones/{id}/marcar-enviada` → `MarcarEnviada()` en
  la entidad (solo válido desde `Pendiente`, si no → 409).

### Honestidad técnica: NO es un patrón Observer

En la planificación se había anotado un Observer (Pedido → Listo → Notificacion), pero **no se
implementó como tal**: no hay sujeto, observadores suscritos ni eventos. Es una **llamada directa**
desde `PedidoService.MarcarListo` al `INotificacionService`. Se eligió así por simplicidad y porque
para este alcance un Observer agregaría complejidad sin valor. Se defiende honestamente como una
colaboración entre servicios, no como Observer.

---

## 7. DTOs y contrato con el frontend

Archivos: `Dtos/ProductoDtos.cs`, `Dtos/PedidoDtos.cs`, `Dtos/PagoDtos.cs`, `Dtos/NotificacionDtos.cs`.

- **Por qué se usan**: para no exponer las entidades del dominio por HTTP. Evitan acoplar el contrato
  de la API a la estructura interna, permiten enviar exactamente lo que el frontend necesita y
  protegen invariantes (ej: el cliente no setea `Id`, `Total` ni `Estado`).
- **Qué problema evitan**: serialización accidental de propiedades internas, ciclos, y que un cambio
  interno rompa el frontend.
- **DTOs principales**:
  - `ProductoDto`, `CrearProductoRequest`, `ActualizarProductoRequest`.
  - `PedidoDto`, `ItemPedidoDto`, `CrearPedidoRequest`, `ItemPedidoRequest`.
  - `PagoDto`, `CrearPagoRequest`.
  - `NotificacionDto`, `CrearNotificacionRequest`.
- **Alineación con el frontend**: `ItemPedidoDto` agrega `nombreProducto` (el frontend lo muestra,
  pero la entidad `ItemPedido` solo guarda `ProductoId`; el servicio lo resuelve al mapear). Los
  campos `subtotal`, `total`, `precio`, `stock`, `estado` coinciden con lo que la UI dibuja.
- **Enums como string**: en `Program.cs` se registra `JsonStringEnumConverter`, así los estados
  viajan como `"PendienteDePago"`, `"Efectivo"`, etc. El frontend los muestra y compara directamente
  (ej: `if (pedido.estado === "PendienteDePago")`). Sin esto viajarían como números y habría que
  mapear.

---

## 8. Patrones de diseño realmente implementados

### Repository Pattern
- **Problema que resuelve**: desacoplar la lógica de negocio del mecanismo de almacenamiento.
- **Dónde**: `Repositories/`. Interfaces `IProductoRepository`, `IPedidoRepository`,
  `IPagoRepository`, `INotificacionRepository`; implementaciones `*RepositoryInMemory`.
- **Por qué en memoria**: el alcance no pide base de datos; en memoria se levanta y prueba sin
  configurar nada. Como los servicios dependen de la **interfaz**, cambiar a EF Core/SQL sería
  reemplazar la implementación sin tocar servicios ni controllers.

### Service Layer
- **Problema**: concentrar la lógica de negocio en un solo lugar y mantener los controllers finos.
- **Dónde**: `Services/` (`ProductoService`, `PedidoService`, `PagoService`, `NotificacionService`)
  con sus interfaces.
- **Por qué los controllers no tienen lógica pesada**: el controller solo recibe el request y llama
  al servicio (ver cualquier acción en `Controllers/`). Toda la regla (validar estado, descontar
  stock, confirmar por pago) vive en el servicio o en la entidad.

### DTO Pattern
- **Problema**: separar el contrato HTTP del modelo de dominio.
- **Dónde**: `Dtos/`.
- **Por qué no se devuelven las entidades**: para no exponer `private set`, métodos de dominio ni
  estructura interna, y para enviar campos calculados/derivados que el frontend necesita.

### State simplificado (enum + guard clauses)
- **Problema**: modelar el ciclo de vida de pedido/pago/notificación con transiciones controladas.
- **Dónde**: `Models/Pedido.cs`, `Models/Pago.cs`, `Models/Notificacion.cs`.
- **Por qué enum + guard clauses y no jerarquía de clases**: la versión "de libro" (una clase por
  estado con polimorfismo) agrega muchas clases para un dominio con pocos estados y transiciones
  lineales. La versión con `enum` + métodos guard-clause cumple el mismo objetivo (impedir
  transiciones inválidas) con mucho menos código.
- **Cómo se defiende**: "El patrón State busca encapsular las transiciones y evitar estados
  inválidos. Lo logramos con métodos en la entidad que validan el estado actual antes de cambiarlo.
  Es la versión pragmática; una jerarquía de clases sería sobreingeniería para este alcance."

### Factory simple
- **Problema**: la creación de un `Pedido` no es trivial (resolver productos, validar
  disponibilidad/stock, fijar precios reales, armar items).
- **Dónde**: `Factories/PedidoFactory.cs`.
- **Qué crea**: un `Pedido` válido y consistente a partir del `CrearPedidoRequest`.
- **Por qué mejora la claridad**: saca esa construcción del servicio, que queda enfocado en
  orquestar (guardar, descontar stock, mapear).

### Middleware de errores
- **Problema**: no repetir try/catch en cada acción y centralizar la traducción excepción → HTTP.
- **Dónde**: `Middleware/ExceptionHandlingMiddleware.cs`, registrado en `Program.cs`.
- **Cómo funciona**: envuelve el pipeline; si una capa lanza una excepción, la captura y según el
  tipo responde 400/404/409/500 con `{ "error": "mensaje" }`.

---

## 9. SOLID aplicado (con evidencia real)

- **SRP (Responsabilidad única)**: cada clase hace una cosa. `PedidosController` traduce HTTP;
  `PedidoService` orquesta; `PedidoRepositoryInMemory` guarda; `Pedido` protege sus invariantes;
  `PedidoFactory` construye.
- **DIP (Inversión de dependencias)**: los servicios y controllers dependen de **interfaces**, no de
  implementaciones. Ej: `PedidoService` recibe `IPedidoRepository`, `IProductoRepository`,
  `IPagoRepository`, `INotificacionService` por constructor; el contenedor (`Program.cs`) inyecta las
  implementaciones concretas.
- **OCP (Abierto/Cerrado)**: se puede cambiar el almacenamiento (in-memory → base de datos)
  agregando una nueva implementación de `IPedidoRepository` sin modificar el servicio. La
  registración está aislada en `Program.cs`.
- **ISP (Segregación de interfaces)**: hay una interfaz por recurso
  (`IProductoRepository`, `IPedidoRepository`, ...) en vez de una interfaz "Dios". Cada consumidor
  depende solo de lo que usa.
- **LSP (Sustitución de Liskov)**: se cumple de forma básica porque cualquier implementación de una
  interfaz de repositorio respeta su contrato y es intercambiable; no es el foco del trabajo, pero
  no se viola.

> No se inventan ejemplos: todos salen del código en `Services/`, `Repositories/`, `Program.cs`.

---

## 10. Endpoints principales

| Caso de uso | Método | Endpoint | Controller | Service | Resultado |
|---|---|---|---|---|---|
| Listar productos | GET | `/api/productos` | `ProductosController` | `ProductoService` | 200 + lista |
| Ver producto | GET | `/api/productos/{id}` | `ProductosController` | `ProductoService` | 200 / 404 |
| Crear producto | POST | `/api/productos` | `ProductosController` | `ProductoService` | 201 |
| Actualizar producto | PUT | `/api/productos/{id}` | `ProductosController` | `ProductoService` | 200 / 404 |
| Eliminar producto | DELETE | `/api/productos/{id}` | `ProductosController` | `ProductoService` | 204 |
| Listar pedidos | GET | `/api/pedidos` | `PedidosController` | `PedidoService` | 200 + lista |
| Ver pedido | GET | `/api/pedidos/{id}` | `PedidosController` | `PedidoService` | 200 / 404 |
| Crear pedido | POST | `/api/pedidos` | `PedidosController` | `PedidoService` | 201 (descuenta stock) |
| Confirmar pedido | POST | `/api/pedidos/{id}/confirmar` | `PedidosController` | `PedidoService` | 200 / 409 |
| Preparar (opcional) | POST | `/api/pedidos/{id}/preparar` | `PedidosController` | `PedidoService` | 200 / 409 |
| Marcar listo | POST | `/api/pedidos/{id}/marcar-listo` (alias `/listo`) | `PedidosController` | `PedidoService` | 200 / 409 (+ notificación) |
| Entregar | POST | `/api/pedidos/{id}/entregar` | `PedidosController` | `PedidoService` | 200 / 409 |
| Cancelar | POST | `/api/pedidos/{id}/cancelar` | `PedidosController` | `PedidoService` | 200 / 409 (repone stock) |
| Listar pagos | GET | `/api/pagos` | `PagosController` | `PagoService` | 200 + lista |
| Ver pago | GET | `/api/pagos/{id}` | `PagosController` | `PagoService` | 200 / 404 |
| Registrar pago | POST | `/api/pagos` | `PagosController` | `PagoService` | 201 (confirma pedido) / 404 / 409 |
| Listar notificaciones | GET | `/api/notificaciones` | `NotificacionesController` | `NotificacionService` | 200 + lista |
| Ver notificación | GET | `/api/notificaciones/{id}` | `NotificacionesController` | `NotificacionService` | 200 / 404 |
| Crear notificación | POST | `/api/notificaciones` | `NotificacionesController` | `NotificacionService` | 201 |
| Marcar enviada | POST | `/api/notificaciones/{id}/marcar-enviada` | `NotificacionesController` | `NotificacionService` | 200 / 409 |

---

## 11. Manejo de errores

Centralizado en `Middleware/ExceptionHandlingMiddleware.cs`. Mapeo:

| Código | Cuándo | Excepción que lo dispara | Ejemplo |
|---|---|---|---|
| **400 BadRequest** | Dato de entrada inválido | `ArgumentException` | precio ≤ 0, nombre vacío, pedido sin items, stock insuficiente |
| **404 NotFound** | El recurso no existe | `NotFoundException` | `GET /api/pedidos/999` |
| **409 Conflict** | La operación choca con el estado actual | `InvalidOperationException` | entregar un pedido `PendienteDePago`; pagar un pedido ya confirmado |
| **500 Internal Server Error** | Error no previsto | cualquier otra `Exception` | bug inesperado |

Todas responden con cuerpo JSON `{ "error": "mensaje" }`, que el frontend lee y muestra como aviso.

---

## 12. Cómo probar el sistema

**Requisito:** .NET 10 SDK.

**Backend:**
```bash
dotnet restore
dotnet run
```
La API queda en `http://localhost:5083`.

**Swagger:** abrir `http://localhost:5083/swagger` — lista y permite ejecutar todos los endpoints.

**Archivo `Tfu5Api.http`:** abrirlo en VS Code (extensión REST Client) o Rider y ejecutar las
peticiones en orden con "Send Request".

**Frontend (opcional):**
```bash
cd frontend
python3 -m http.server 8123
```
Abrir `http://localhost:8123` (el backend debe estar corriendo).

**Flujo recomendado de prueba (demo):**
1. `GET /api/productos` — ver el catálogo (con datos del seed).
2. `POST /api/pedidos` — crear un pedido (descuenta stock).
3. `POST /api/pedidos/{id}/confirmar` — confirmarlo.
4. `POST /api/pedidos/{id}/marcar-listo` — marcarlo listo (genera notificación).
5. `POST /api/pagos` — registrar el pago de **otro** pedido pendiente (lo confirma).
6. `POST /api/pedidos/{id}/entregar` — entregar el pedido listo.
7. `GET /api/notificaciones` — ver la notificación generada.

> Nota: el orden 3→4 funciona porque `marcar-listo` acepta desde `Confirmado`. El paso 5 muestra el
> camino alternativo donde el pago confirma el pedido.

---

## 13. Preguntas difíciles de defensa oral (con respuestas)

**1. ¿Dónde está la API REST?**
En `Controllers/` (4 controllers con `[ApiController]` y rutas `api/...`), levantada en `Program.cs`
con `MapControllers()`. Se ve en Swagger (`/swagger`) y se prueba con `Tfu5Api.http`.

**2. ¿Por qué repositorios en memoria?**
El alcance no pedía base de datos. En memoria el proyecto se levanta sin configurar nada. Como los
servicios dependen de interfaces (`IPedidoRepository`, etc.), pasar a una base sería implementar esas
interfaces con EF Core sin tocar servicios ni controllers. Es justamente la ventaja del patrón
Repository.

**3. ¿Dónde se aplican patrones de diseño?**
Repository (`Repositories/`), Service Layer (`Services/`), DTO (`Dtos/`), State simplificado
(`Models/Pedido.cs`, `Pago.cs`, `Notificacion.cs`), Factory simple (`Factories/PedidoFactory.cs`) y
Middleware de errores (`Middleware/`). Aplicamos pocos y bien justificados; descartamos Strategy,
Factory Method y Observer por no aportar valor al alcance (lo decimos abiertamente).

**4. ¿Por qué State con enum y no con clases?**
Porque el objetivo del patrón State —encapsular transiciones e impedir estados inválidos— se cumple
con métodos guard-clause en la entidad. Una jerarquía de clases de estado, para 6 estados y
transiciones casi lineales, sería sobreingeniería. Es una decisión consciente, no una limitación.

**5. ¿El frontend consume realmente el backend?**
Sí. `frontend/js/api.js` con `USE_MOCK: false` hace `fetch` a `http://localhost:5083/api`. Las
pantallas (`components/`) llaman a esa capa. CORS está habilitado en `Program.cs`. Existe además un
modo mock para demostrar la UI sin backend.

**6. ¿Qué pasa si hago una transición inválida?**
La entidad lanza `InvalidOperationException` (guard clause), y el middleware la traduce a **409
Conflict** con `{ "error": "..." }`. Ej: entregar un pedido que está `PendienteDePago`.

**7. ¿Por qué no usaron base de datos?**
Por alcance y simplicidad de prueba. La arquitectura ya está preparada para una base: solo hay que
implementar las interfaces de repositorio. No se persiste entre reinicios; está documentado como
limitación.

**8. ¿Qué cambiarían si el proyecto creciera?**
Repositorios con EF Core + base real; autenticación/autorización; validación con FluentValidation o
DataAnnotations; tests automáticos; y, si los medios de pago tuvieran lógicas muy distintas, ahí sí
un Strategy de pago tendría sentido. Hoy no lo tiene.

**9. ¿Dónde se ve SOLID?**
SRP en la separación de capas; DIP en los constructores que reciben interfaces + DI en `Program.cs`;
OCP en poder cambiar el repositorio sin tocar servicios; ISP en una interfaz por recurso. (Ver
sección 9.)

**10. ¿Cómo pruebo los endpoints?**
Tres formas: Swagger (`/swagger`), el archivo `Tfu5Api.http`, o el propio frontend. (Ver sección 12.)

**11. (Probable) ¿La notificación es un Observer?**
No. Es una llamada directa desde `PedidoService.MarcarListo` al `INotificacionService`. Lo decimos
con honestidad: para este alcance un Observer no se justificaba.

**12. (Probable) ¿El stock se controla?**
Sí. Al crear un pedido se valida stock suficiente (si no, 400) y se descuenta; al cancelar, se
repone. Está en `PedidoFactory` (validación) y `PedidoService.AjustarStock` (descuento/reposición).

---

## 14. Limitaciones honestas

- **Persistencia en memoria**: los datos se pierden al reiniciar. Es una decisión de alcance; la capa
  Repository deja la migración a base de datos como un cambio localizado.
- **UI parcial**: el frontend cubre catálogo, nuevo pedido y gestión de pedidos + pago. El ABM de
  productos y las notificaciones se prueban por Swagger/`.http` (no tienen pantalla propia).
- **UT3/UT4**: el diagrama de clases (UT3) y el prototipo de UI (UT4) originales no están en el
  repositorio; la coherencia se documenta en `docs/COHERENCIA.md` sobre el modelo final.
- **Sin tests automáticos**: las pruebas son manuales (Swagger/`.http`/frontend).
- **Concurrencia**: al ser en memoria y un proceso, no hay manejo de concurrencia real.

**Por qué igual cumple la consigna:** hay una **API REST real** en C# .NET con todos los endpoints de
dominio; **separación en capas** y **patrones reales** (Repository, Service Layer, DTO, State
simplificado, Factory, Middleware); **coherencia** demostrada con el frontend; **Swagger** y
**`Tfu5Api.http`** para probar; y **documentación** completa (README + casos de uso + coherencia +
esta defensa técnica).

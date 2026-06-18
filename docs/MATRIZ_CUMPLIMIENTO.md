# Matriz de trazabilidad y cumplimiento — UT5/6 Tfu5Api

## ¿Qué es esta matriz?

Es una tabla que **cruza la consigna del trabajo con la implementación real del proyecto**. Para cada
punto que pide la consigna indica: el grado de cumplimiento, **dónde está implementado en el código**,
los endpoints relacionados, la evidencia concreta que se puede mostrar, cómo defenderlo oralmente y
observaciones honestas. El objetivo es poder ver de un vistazo: **consigna → código → evidencia → defensa**.

> Honestidad técnica: esta matriz solo declara como implementado lo que está en el código. No se
> declaran pantallas que no existen, ni patrones (Strategy, Observer, Factory Method) que se
> descartaron en la planificación. Detalle en `GUIA_DESARROLLO.md` y `docs/DEFENSA_TECNICA.md`.

---

## Tabla principal de trazabilidad

| Punto de la consigna | Qué pide exactamente | Cumplimiento | Dónde se cumple en el código | Endpoints relacionados | Evidencia para mostrar | Cómo defenderlo oralmente | Observaciones |
|---|---|---|---|---|---|---|---|
| **1. Backend en C# .NET o Python** | Backend real en una de esas tecnologías | ✅ Cumple | `Tfu5Api.csproj` (`net10.0`, `Swashbuckle.AspNetCore`), `Program.cs` (DI, CORS, Swagger, JSON), estructura en capas (`Controllers/`, `Services/`, `Repositories/`, `Models/`, `Dtos/`) | — | `dotnet build` → *Build succeeded, 0 Errors*; `dotnet run` → *Now listening on http://localhost:5083* | "El centro del trabajo es el backend; lo hicimos en ASP.NET Core (.NET 10) con una estructura en capas." | — |
| **2. API REST que satisface al frontend** | Una API que el frontend pueda consumir | ✅ Cumple | 4 controllers en `Controllers/`; capa de acceso del front en `frontend/js/api.js` (`USE_MOCK:false` → `fetch`); CORS en `Program.cs` | Todos los `/api/...` | `GET /api/productos` y `/api/pedidos` responden JSON; el front dibuja catálogo y pedidos | "El frontend consume la API real a través de una capa separada (`api.js`); con el backend corriendo, las pantallas se llenan con datos del servidor." | Enums viajan como string (`JsonStringEnumConverter`) que es lo que el front espera |
| **3. Identificación de casos de uso** | CU claros, relacionados con UI y reflejados en el sistema | ✅ Cumple | `docs/CASOS_DE_USO.md` (12 CU: actor, descripción, endpoint, resultado) reflejados en `Controllers/` y `Services/` | Productos, pedidos (confirmar/marcar-listo/entregar/cancelar), pagos, notificaciones | El documento + cada endpoint ejecutándose | "Cada caso de uso tiene actor, endpoint y resultado, y se corresponde 1:1 con un endpoint real." | El ABM de productos y notificaciones se operan por Swagger (ver punto 9) |
| **4. Coherencia modelo / UI / implementación** | Que entidades, UI y API hablen de lo mismo | ✅ Cumple | `docs/COHERENCIA.md`; `Models/` ↔ `Dtos/` ↔ `Controllers/` ↔ `frontend/js/components/` | — | `ItemPedidoDto.nombreProducto` resuelto en `PedidoService.MapToDto`; estados string consumidos en `pedidos.js` | "Los DTOs definen el contrato; el front usa exactamente esos campos (`total`, `subtotal`, `nombreProducto`, `estado`)." | La entidad `ItemPedido` no guarda el nombre; lo agrega el servicio al mapear |
| **5. Desarrollo de API REST** | Endpoints reales por recurso | ✅ Cumple | `Controllers/ProductosController.cs`, `PedidosController.cs`, `PagosController.cs`, `NotificacionesController.cs` | Ver tabla de endpoints abajo | `swagger.json` lista 15 rutas `/api/...` (sin `weatherforecast`) | "Cuatro recursos REST con verbos HTTP correctos (GET/POST/PUT/DELETE) y rutas de acción para las transiciones." | `marcar-listo` es la ruta canónica; `/listo` queda como alias del front |
| **6. Principios SOLID** | Separación de responsabilidades, bajo acoplamiento | ✅ Cumple (parcial LSP) | Controllers→Services→Repositories; constructores con interfaces; `Program.cs` (DI) | — | `PedidoService` recibe `IPedidoRepository`, `IProductoRepository`, etc. por constructor | "SRP en las capas, DIP con interfaces + DI, OCP para cambiar el repo, ISP con una interfaz por recurso." | LSP se cumple de forma básica; no es el foco del trabajo |
| **7. Patrones de diseño** | Patrones reales y bien justificados | ✅ Cumple | `Repositories/`, `Services/`, `Dtos/`, `Models/Pedido.cs`+`Pago.cs`+`Notificacion.cs`, `Factories/PedidoFactory.cs`, `Middleware/ExceptionHandlingMiddleware.cs` | — | Código de cada carpeta + `docs/DEFENSA_TECNICA.md` §8 | "Aplicamos pocos patrones bien justificados: Repository, Service Layer, DTO, State simplificado, Factory simple y Middleware de errores." | **No** hay Strategy/Observer/Factory Method: se descartaron por sobreingeniería (se dice abiertamente) |
| **8. Ajustes al modelo de clases** | Modelo adaptado a necesidades reales | ✅ Cumple | `Models/Producto.cs`, `Pedido.cs`, `ItemPedido.cs`, `Pago.cs`, `Notificacion.cs`, `Models/Enums/` | — | Stock que sube/baja; `Pago.Fecha`; estados como enum | "Simplificamos el modelo de UT3 a 5 entidades y ajustamos detalles para el flujo real: stock, estados, pago que confirma, `Fecha` en pago." | — |
| **9. Ajustes al prototipo/UI** | UI coherente; aclarar qué cubre | ✅ Cumple (con aclaración) | `frontend/` (`index.html`, `js/components/{productos,nuevoPedido,pedidos}.js`) | Los que consume `api.js` | La app levantada consumiendo la API | "La UI cubre el flujo de cliente/cajero. El ABM de productos y las notificaciones se prueban por Swagger, que es parte del mecanismo de prueba." | El catálogo es **solo lectura**; ABM de productos y notificaciones **no tienen pantalla** (decisión de alcance) |
| **10. README con instrucciones** | Instalar, ejecutar, configurar, probar | ✅ Cumple | `README.md` | — | Secciones: instalación, ejecución backend/front, Swagger, endpoints, patrones, casos de uso, alcance, limitaciones | "El README permite que otra persona levante el proyecto desde cero." | Complementado por `GUIA_DESARROLLO.md` |
| **11. Mecanismo para probar endpoints** | Postman / REST Client / Swagger / curl | ✅ Cumple | `Tfu5Api.http`, Swagger (`Program.cs`) | `/swagger`, todas las `/api/...` | `swagger/index.html` → HTTP 200; `.http` ejecutable en orden | "Tres formas de probar: Swagger interactivo, el archivo `.http`, y el propio frontend." | Los ejemplos del `.http` coinciden con los endpoints reales |
| **12. Evidencia de ejecución** | Mostrar build/run/Swagger/endpoints | ✅ Verificado en vivo | — | `/api/productos`, `/api/pedidos`, etc. | Ver sección **Evidencia de ejecución** abajo | "Lo corrimos: compila, levanta, Swagger abre y los endpoints responden con datos coherentes." | Falta capturar screenshots para el informe impreso (ver "Evidencia pendiente") |

---

## Tabla de endpoints (referencia rápida)

| Recurso | Método | Ruta | Controller |
|---|---|---|---|
| Productos | GET / POST | `/api/productos` | `ProductosController` |
| Productos | GET / PUT / DELETE | `/api/productos/{id}` | `ProductosController` |
| Pedidos | GET / POST | `/api/pedidos` | `PedidosController` |
| Pedidos | GET | `/api/pedidos/{id}` | `PedidosController` |
| Pedidos | POST | `/api/pedidos/{id}/confirmar` | `PedidosController` |
| Pedidos | POST | `/api/pedidos/{id}/preparar` (opcional) | `PedidosController` |
| Pedidos | POST | `/api/pedidos/{id}/marcar-listo` (alias `/listo`) | `PedidosController` |
| Pedidos | POST | `/api/pedidos/{id}/entregar` | `PedidosController` |
| Pedidos | POST | `/api/pedidos/{id}/cancelar` | `PedidosController` |
| Pagos | GET / POST | `/api/pagos` | `PagosController` |
| Pagos | GET | `/api/pagos/{id}` | `PagosController` |
| Notificaciones | GET / POST | `/api/notificaciones` | `NotificacionesController` |
| Notificaciones | GET | `/api/notificaciones/{id}` | `NotificacionesController` |
| Notificaciones | POST | `/api/notificaciones/{id}/marcar-enviada` | `NotificacionesController` |

---

## Detalle de patrones de diseño (punto 7)

| Patrón | Qué problema resuelve | Dónde está | Cómo se defiende oralmente |
|---|---|---|---|
| **Repository** | Desacoplar la lógica del almacenamiento | `Repositories/I*Repository.cs` + `*RepositoryInMemory.cs` | "Los servicios dependen de interfaces; pasar a una base de datos sería cambiar la implementación sin tocar nada más." |
| **Service Layer** | Concentrar la lógica de negocio y mantener finos los controllers | `Services/` (+ interfaces) | "Los controllers no tienen lógica: reciben el request y delegan en el service." |
| **DTO** | No exponer las entidades del dominio por HTTP | `Dtos/` | "Usamos DTOs para controlar exactamente qué viaja y no filtrar el modelo interno." |
| **State simplificado** | Controlar el ciclo de vida y evitar transiciones inválidas | `Models/Pedido.cs`, `Pago.cs`, `Notificacion.cs` | "Cada transición es un método con guard clause; si el estado no es válido, lanza excepción. Es State pragmático con enum, no una jerarquía de clases." |
| **Factory simple** | Construir un `Pedido` válido (resolver productos, validar disponibilidad/stock, fijar precios) | `Factories/PedidoFactory.cs` | "La construcción del pedido es no trivial, así que la encapsulamos en una factory; el service queda enfocado en orquestar." |
| **Middleware de errores** | Traducir excepciones a códigos HTTP sin repetir try/catch | `Middleware/ExceptionHandlingMiddleware.cs` | "Un único lugar convierte excepciones del dominio en 400/404/409/500." |

**Patrones descartados (no defender como existentes):** Strategy de pago, Factory Method de
estrategias y Observer. Estaban en el plan inicial y se descartaron por no aportar valor al alcance.

---

## Detalle del modelo (punto 8)

**Entidades** (`Models/`): `Producto`, `Pedido` (Aggregate Root), `ItemPedido` (parte del agregado),
`Pago`, `Notificacion`.

**Enums** (`Models/Enums/`): `EstadoPedido` (PendienteDePago, Confirmado, EnPreparacion, Listo,
Entregado, Cancelado), `EstadoPago` (Pendiente, Aprobado, Rechazado, Devuelto), `EstadoNotificacion`
(Pendiente, Enviada, Fallida), `MedioPago` (Efectivo, TarjetaFisica, MercadoPago).

**Ajustes reales sobre el modelo:**
- **Stock**: se descuenta al crear el pedido (con validación de stock insuficiente → 400) y se repone
  al cancelar (`PedidoFactory` + `PedidoService.AjustarStock`).
- **Estados de pedido**: ciclo de vida con guard clauses; `marcar-listo` acepta desde `Confirmado` o
  `EnPreparacion` (paso de preparación opcional).
- **Pago**: tiene `Fecha`; al aprobarse confirma el pedido en un solo paso.
- **Notificaciones**: se generan automáticamente al marcar un pedido como listo (llamada directa
  desde el service, no Observer).
- **DTOs para el frontend**: campos calculados (`subtotal`, `total`, `nombreProducto`, `disponible`)
  y enums como string.

---

## Evidencia de ejecución (punto 12)

El proyecto **se ejecutó de punta a punta** (SDK .NET 10.0.301):

| Verificación | Resultado real |
|---|---|
| `dotnet build` | `Build succeeded. 0 Warning(s), 0 Error(s)` |
| `dotnet run` | `Now listening on: http://localhost:5083` |
| Swagger UI (`/swagger/index.html`) | HTTP **200** |
| `swagger.json` | 15 endpoints `/api/...` reales, sin `weatherforecast` |
| `GET /api/productos` | Devuelve el catálogo del seed (5 productos, enums string) |
| `GET /api/pedidos` | Devuelve el pedido demo con items, total y `pago:null` |
| `POST /api/pedidos` | Crea pedido y **descuenta stock** (Hamburguesa 18 → 16) |
| `POST /api/pagos` | Pago `Aprobado`, monto = total, con `fecha`, y **confirma el pedido** |
| `POST /api/pedidos/{id}/marcar-listo` | Pasa a `Listo` y **genera notificación** |
| `POST /api/pedidos/{id}/entregar` | Pasa a `Entregado` |
| `POST /api/pedidos/{id}/cancelar` | Cancela y **repone stock** (Papas 34 → 35) |
| `GET` + `marcar-enviada` notificaciones | La notificación se crea sola y pasa a `Enviada` |
| Errores | 409 (transición inválida), 404 (inexistente), 400 (precio negativo / stock insuficiente) |

### Evidencia pendiente
- Capturar **screenshots** para el informe impreso: terminal con `dotnet build`/`dotnet run`, Swagger
  abierto y un par de respuestas de endpoints.
- (Opcional) Grabar un GIF/clip corto del flujo en el frontend.

---

## Resumen de cumplimiento

| Área | Estado | Evidencia principal |
|---|---|---|
| Backend / API REST | ✅ Cumple | `Controllers/`, `Program.cs`, build OK, endpoints respondiendo |
| Casos de uso | ✅ Cumple | `docs/CASOS_DE_USO.md` ↔ endpoints |
| Coherencia modelo/UI/API | ✅ Cumple | `docs/COHERENCIA.md`, DTOs ↔ `frontend/js/` |
| SOLID | ✅ Cumple (LSP básico) | DI con interfaces en `Services/`, `Program.cs` |
| Patrones | ✅ Cumple | `Repositories/`, `Services/`, `Dtos/`, `Models/`, `Factories/`, `Middleware/` |
| Documentación | ✅ Cumple | `README.md`, `docs/`, `GUIA_DESARROLLO.md` |
| Pruebas | ✅ Cumple | Swagger + `Tfu5Api.http` (verificados en vivo) |
| GitHub / entrega | ⚠️ Pendiente | El backend está local y **sin commitear/pushear** |

---

## Checklist para defensa

- [ ] Mostrar `dotnet build` (Build succeeded, 0 errores)
- [ ] Mostrar `dotnet run` (Now listening on http://localhost:5083)
- [ ] Abrir Swagger (`http://localhost:5083/swagger`)
- [ ] Ejecutar `GET /api/productos`
- [ ] Crear pedido (`POST /api/pedidos`) y mostrar que baja el stock
- [ ] Confirmar pedido (`POST /api/pedidos/{id}/confirmar`)
- [ ] Marcar pedido listo (`POST /api/pedidos/{id}/marcar-listo`)
- [ ] Registrar pago (`POST /api/pagos`) y mostrar que confirma el pedido
- [ ] Consultar notificaciones (`GET /api/notificaciones`)
- [ ] Mostrar una transición inválida → 409 Conflict
- [ ] Mostrar `README.md`
- [ ] Mostrar `docs/CASOS_DE_USO.md`
- [ ] Mostrar `docs/COHERENCIA.md`
- [ ] Mostrar `docs/DEFENSA_TECNICA.md`
- [ ] Mostrar esta matriz (`docs/MATRIZ_CUMPLIMIENTO.md`)

---

## Frases cortas para defender

- "El centro del trabajo es el backend, y por eso implementamos una API REST en ASP.NET Core."
- "Swagger no es el frontend final, sino el mecanismo interactivo para probar y documentar los endpoints."
- "El frontend consume la API a través de una capa separada en `frontend/js/api.js`."
- "Los controllers no contienen la lógica principal; delegan en services."
- "Los repositories están en memoria porque la consigna pedía backend/API, no base de datos persistente."
- "Usamos DTOs para no exponer directamente el modelo de dominio."
- "El ciclo de vida del pedido está controlado por estados y validaciones, evitando transiciones inválidas."
- "Los errores se traducen a códigos HTTP correctos mediante un middleware."
- "Aplicamos pocos patrones bien justificados; descartamos Strategy y Observer a propósito para no sobreingenierizar, y lo decimos abiertamente."
- "El stock se descuenta al crear el pedido y se repone al cancelar; lo probamos en vivo."

---

## Puntos honestos a aclarar

- **Persistencia en memoria**: los datos se pierden al reiniciar. La capa Repository deja la
  migración a base de datos como un cambio localizado.
- **Algunas operaciones se prueban por Swagger**: el ABM de productos y las notificaciones existen
  como API REST completa pero no tienen pantalla propia en el frontend (decisión de alcance).
- **UT3/UT4**: el diagrama de clases (UT3) y el prototipo de UI (UT4) originales no están en el repo;
  conviene adjuntarlos si el evaluador quiere trazabilidad completa.
- **Entrega en GitHub**: el repositorio **debe estar commiteado y pusheado** para que la entrega sea
  válida. Hoy el backend está como cambios locales sin versionar.

---

## Conclusión

El proyecto **cumple la consigna**: es un backend real en C# / ASP.NET Core con una **API REST
funcional** que el frontend consume, casos de uso identificados y trazados a endpoints, coherencia
documentada entre modelo, UI e implementación, **patrones de diseño reales** (Repository, Service
Layer, DTO, State simplificado, Factory, Middleware), principios SOLID aplicados, documentación
completa y dos mecanismos de prueba (Swagger y `.http`). Se verificó en ejecución: compila sin
errores, levanta, Swagger abre y los endpoints responden con datos coherentes.

El cumplimiento queda plenamente acreditado bajo estas condiciones, todas verificables:
- **que compile** (verificado: `dotnet build` sin errores),
- **que Swagger funcione** (verificado: `/swagger` HTTP 200 con los endpoints reales),
- **que el frontend esté alineado con la API** (verificado: `api.js` + CORS + enums string),
- **que la documentación esté incluida** (README + `docs/`),
- **y que el backend esté commiteado y pusheado a GitHub** (acción pendiente del autor para que la
  entrega remota sea válida).

# Guía de desarrollo - Tfu5Api

Backend en ASP.NET Core (.NET 10) para **Truck & Roll**, un sistema de gestión de pedidos para food trucks. Es el Trabajo Final de UT5/6 ("Patrones de diseño y arquitectura"), basado en el diagrama de clases de UT3 y el prototipo de UI de UT4.

## Filosofía del proyecto

El profesor pidió explícitamente **no sobre-invertir esfuerzo**: no hace falta aplicar todos los principios SOLID ni todos los patrones de diseño, sino unos pocos, bien elegidos y bien justificados. Ante una duda entre "la versión de libro" y "la versión simple", **priorizamos la simple**, siempre que siga cumpliendo el principio que justifica el patrón.

## Cómo correr el proyecto

Requiere .NET 10 SDK.

```bash
dotnet build
dotnet run
```

La API expone OpenAPI/Swagger mediante el paquete `Swashbuckle.AspNetCore` (ver `Tfu5Api.csproj`).

## Modelo de dominio (v1)

Simplificación del modelo de UT3 a 5 entidades:

- **Producto**: `Id`, `Nombre`, `Descripcion`, `Precio`, `Stock`, `Activo`, `Disponible` (calculada = `Activo && Stock > 0`)
- **Pedido** (Aggregate Root): `Id`, `Numero`, `CodigoQR`, `Estado` (`EstadoPedido`), `FechaCreacion`, `Total`, `NombreCliente`, `Items` (colección de `ItemPedido`)
- **ItemPedido** (parte del agregado `Pedido`): `Id`, `ProductoId`, `Cantidad`, `PrecioUnitario`, `Subtotal` (calculada = `Cantidad * PrecioUnitario`)
- **Pago**: `Id`, `PedidoId`, `MedioPago`, `Monto`, `Estado` (`EstadoPago`)
- **Notificacion**: `Id`, `PedidoId`, `Mensaje`, `FechaEnvio`, `Estado` (`EstadoNotificacion`)

**Enums** (en `Models/Enums/`, namespace `Tfu5Api.Models.Enums`):
- `EstadoPedido`: PendienteDePago, Confirmado, EnPreparacion, Listo, Entregado, Cancelado
- `EstadoPago`: Pendiente, Aprobado, Rechazado, Devuelto
- `EstadoNotificacion`: Pendiente, Enviada, Fallida
- `MedioPago`: Efectivo, TarjetaFisica, MercadoPago

## Patrones de diseño realmente implementados

> Esta sección describe lo que **está en el código**, no lo que se planificó. Ver `docs/DEFENSA_TECNICA.md` para la justificación detallada de cada uno.

1. **Repository** (DIP) - abstrae la persistencia. `Repositories/I*Repository.cs` + `*RepositoryInMemory.cs`.
2. **Service Layer** - orquesta la lógica de negocio; los controllers quedan finos. `Services/`.
3. **DTO** - separa las entidades del dominio de lo que viaja por HTTP. `Dtos/`.
4. **State simplificado** - transiciones de `EstadoPedido`/`EstadoPago`/`EstadoNotificacion` como **enum + métodos guard-clause** en la propia entidad (`Models/Pedido.cs`, `Pago.cs`, `Notificacion.cs`). Se descartó deliberadamente la versión "de libro" con jerarquía de clases de estado: agrega complejidad que no se justifica para este alcance.
5. **Factory simple** - `Factories/PedidoFactory.cs` centraliza la creación de un `Pedido`: resuelve cada producto, valida disponibilidad y stock, y fija el precio real.
6. **Middleware de excepciones** - `Middleware/ExceptionHandlingMiddleware.cs` traduce excepciones del dominio a códigos HTTP (400/404/409/500).

### Patrones que se evaluaron en la planificación y NO se implementaron (honestidad técnica)

Para no caer en sobreingeniería (filosofía del proyecto) se **descartaron** estos patrones que figuraban en el plan inicial. No están en el código y no deben defenderse como existentes:

- **Strategy de pago (`IPagoStrategy`)**: no se implementó. El medio de pago es un `enum` (`MedioPago`) y el flujo de aprobación es único; una jerarquía de estrategias no aportaba valor real al alcance.
- **Factory Method de estrategias de pago**: no aplica, al no existir Strategy.
- **Observer (Pedido → Listo → Notificacion)**: no se implementó como patrón Observer (no hay sujeto/observadores ni eventos). La notificación se genera con una **llamada directa** desde `PedidoService.MarcarListo` al `INotificacionService`. Es más simple y suficiente; se defiende como tal.

DDD (parcial): `Pedido` actúa como Aggregate Root y `ItemPedido` es parte de ese agregado (colección encapsulada). La capa de Services (`PedidoService`, `PagoService`, `NotificacionService`, `ProductoService`) orquesta todo.

## Convenciones de código (seguir en todas las entidades)

Estas reglas salieron de revisar `Producto`, `ItemPedido` y `Pedido` - mantenerlas para que el código sea consistente:

- **Namespaces con file-scoped namespace**: `namespace Tfu5Api.Models;` (una sola línea, sin llaves). Las entidades van en `Models/`, los enums en `Models/Enums/` con namespace `Tfu5Api.Models.Enums` - si una entidad usa un enum, necesita `using Tfu5Api.Models.Enums;` arriba (los namespaces no se heredan por estar en una subcarpeta).

- **`Id`**: siempre `public int Id { get; set; }` (con `set` público) porque lo asigna la capa de persistencia, no es responsabilidad del dominio. **No** va como parámetro del constructor.

- **Resto de las propiedades**: `private set`. Solo se modifican a través del constructor o de métodos de la propia clase (evita el anti-patrón "Anemic Domain Model" - el comportamiento vive en la entidad, no afuera).

- **Validaciones en el constructor** (y en métodos que cambian datos): si algo no es válido, se lanza una excepción. Dos casos distintos:
  - `ArgumentException("mensaje", nameof(parametro))` - cuando el dato recibido (argumento) es inválido en sí mismo, sin importar el estado del objeto. Ej: precio `<= 0`, nombre vacío, lista de items vacía.
  - `InvalidOperationException("mensaje")` - cuando la operación no es válida **para el estado actual** del objeto. Ej: intentar `Confirmar()` un pedido que ya está `Entregado`. **Ojo**: `InvalidOperationException` no tiene el overload con `nameof`, solo recibe el mensaje.

- **Propiedades calculadas**: expression-bodied, sin campo de respaldo. Ej: `public bool Disponible => Activo && Stock > 0;`, `public decimal Subtotal => Cantidad * PrecioUnitario;`.

- **Colecciones**: campo privado `private readonly List<T> _items;` + propiedad pública `public IReadOnlyCollection<T> Items => _items;` (no se expone el `List<T>` mutable hacia afuera).

- **State pattern (enum + guard clauses)**: cada transición es un método público en PascalCase (`Confirmar()`, `MarcarEnPreparacion()`, `MarcarListo()`, `MarcarEntregado()`, `Cancelar()`, ...) que:
  1. Verifica que el `Estado` actual sea uno de los válidos para esa transición; si no, `throw new InvalidOperationException($"...{Estado}")`.
  2. Si es válido, actualiza `Estado`.

- **Reglas numéricas de negocio**: precios y montos deben ser `> 0` (no se permiten productos/pagos en $0), cantidades `> 0`, stock no puede quedar negativo.

## Estado actual

Terminado:
- Enums (`EstadoPedido`, `EstadoPago`, `EstadoNotificacion`, `MedioPago`).
- Entidades completas: `Producto`, `ItemPedido`, `Pedido`, `Pago`, `Notificacion` (con sus transiciones de estado).
- Repositorios en memoria + interfaces (`Repositories/`).
- Servicios + interfaces (`Services/`): `Producto`, `Pedido`, `Pago`, `Notificacion`.
- DTOs (`Dtos/`) y `PedidoFactory` (`Factories/`).
- Controllers REST (`Controllers/`) para los 4 recursos.
- Middleware de errores (`Middleware/`), DI/CORS/Swagger en `Program.cs`, datos iniciales (`SeedData.cs`).
- Documentación: `README.md`, `docs/CASOS_DE_USO.md`, `docs/COHERENCIA.md`, `docs/DEFENSA_TECNICA.md`, `docs/CHECKLIST_ENTREGA.md`, `Tfu5Api.http`.
- Descuento de stock al crear pedido y reposición al cancelar (`PedidoFactory` + `PedidoService`).

Limitaciones conocidas (ver README):
- Persistencia en memoria (los datos se pierden al reiniciar).
- La UI cubre catálogo + pedidos + pago; el ABM de productos y las notificaciones se prueban por Swagger/`.http`.
- Sin tests automáticos.

## Forma de trabajo

- Compilar seguido (`dotnet build`) para detectar errores de sintaxis temprano - los típicos son: olvidar `;` después de un `throw` multilínea, namespaces sin el `using` correspondiente, y mayúsculas/minúsculas en nombres (C# es case-sensitive).
- Antes de armar una entidad o método nuevo, mirar cómo está hecho algo similar ya existente y mantener el mismo estilo (ver convenciones arriba).
